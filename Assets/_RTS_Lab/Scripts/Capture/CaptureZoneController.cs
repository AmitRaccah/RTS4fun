#nullable enable
using System.Collections.Generic;
using RTSLab.Core.Gameplay;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;

namespace RTSLab.Runtime.Capture
{
    /// <summary>
    /// Drives one capture point. Tracks which teams currently occupy its spherical trigger and, when a
    /// single team stands uncontested inside it, advances capture progress toward that team; on reaching
    /// 1 the zone flips owner, recolors its marker and fires <see cref="ZoneCapturedSignal"/>. When the
    /// zone is contested (two or more teams present) or empty, progress decays back toward 0.
    ///
    /// The marker Renderer is tinted to the owner's color via a shared static
    /// <see cref="MaterialPropertyBlock"/> (URP <c>_BaseColor</c>) so no material is ever instantiated.
    /// Injection and OnEnable can arrive in either order (the zone is scene-placed and injected by the
    /// map scope), so registration is guarded to run exactly once — mirroring the Week-1
    /// <c>SelectableComponent</c> ordering.
    /// </summary>
    [RequireComponent(typeof(SphereCollider))]
    public sealed class CaptureZoneController : MonoBehaviour, ICaptureZone
    {
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static MaterialPropertyBlock? sharedBlock;

        /// <summary>Below this delta we treat progress as unchanged and skip firing a progress signal
        /// (avoids a per-frame flood while idle at 0 or full).</summary>
        private const float ProgressEpsilon = 0.0001f;

        [SerializeField] private Renderer? marker;

        private ICaptureZoneRegistry? registry;
        private ITeamService? teams;
        private SignalBus? signalBus;

        private SphereCollider? trigger;
        private CaptureZoneAuthoring? authoring;

        private readonly HashSet<ITeamMember> occupants = new();

        private TeamId owner;
        private TeamId capturingTeam;
        private float progress;
        private float lastReportedProgress;
        private float captureSeconds = 3f;

        private bool registered;
        private bool enabledActive;

        /// <summary>The team that currently owns this zone.</summary>
        public TeamId Owner => this.owner;

        /// <summary>This zone's transform, used by AI targeting and objective tracking.</summary>
        public Transform Transform => this.transform;

        [Inject]
        public void Construct(ICaptureZoneRegistry registry, ITeamService teams, SignalBus signalBus)
        {
            this.registry = registry;
            this.teams = teams;
            this.signalBus = signalBus;

            // Injection may land after Awake; recolor now that team data is available.
            this.RecolorMarker();
            this.TryRegister();
        }

        private void Awake()
        {
            if (this.marker == null)
                this.marker = this.GetComponentInChildren<Renderer>();

            this.authoring = this.GetComponent<CaptureZoneAuthoring>();

            this.trigger = this.GetComponent<SphereCollider>();
            this.trigger.isTrigger = true;

            if (this.authoring != null)
            {
                this.trigger.radius = this.authoring.Radius;
                this.captureSeconds = Mathf.Max(0.0001f, this.authoring.CaptureSeconds);
                this.owner = new TeamId(this.authoring.OwningTeamIndex);
            }

            this.capturingTeam = this.owner;

            // Safe even before injection (guards on teams == null); re-applied from Construct.
            this.RecolorMarker();
        }

        private void OnEnable()
        {
            this.enabledActive = true;
            this.TryRegister();
        }

        private void OnDisable()
        {
            this.enabledActive = false;
            if (this.registered && this.registry != null)
            {
                this.registry.Unregister(this);
                this.registered = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            ITeamMember? member = other.GetComponentInParent<ITeamMember>();
            if (member != null)
                this.occupants.Add(member);
        }

        private void OnTriggerExit(Collider other)
        {
            ITeamMember? member = other.GetComponentInParent<ITeamMember>();
            if (member != null)
                this.occupants.Remove(member);
        }

        private void Update()
        {
            TeamId presentTeam = default;
            int distinctTeamCount = this.CountDistinctOccupantTeams(ref presentTeam);

            if (distinctTeamCount == 1 && presentTeam != this.owner)
            {
                // Exactly one team present, and it is not the current owner: advance toward capture.
                this.capturingTeam = presentTeam;
                this.progress += Time.deltaTime / this.captureSeconds;

                if (this.progress >= 1f)
                {
                    TeamId previousOwner = this.owner;
                    this.owner = this.capturingTeam;
                    this.progress = 0f;
                    this.capturingTeam = this.owner;

                    this.RecolorMarker();
                    this.signalBus?.Fire(new ZoneCapturedSignal(this.transform, this.owner, previousOwner));
                    this.ReportProgress();
                    return;
                }
            }
            else
            {
                // Contested (2+ teams), empty, or already owned by the sole occupant: decay toward 0.
                if (this.progress > 0f)
                    this.progress = Mathf.Max(0f, this.progress - (Time.deltaTime / this.captureSeconds));
            }

            this.ReportProgress();
        }

        /// <summary>
        /// Counts the distinct teams among current occupants, skipping any that were destroyed while
        /// inside the trigger. When exactly one team is present, its id is written to
        /// <paramref name="soleTeam"/>.
        /// </summary>
        private int CountDistinctOccupantTeams(ref TeamId soleTeam)
        {
            this.occupants.RemoveWhere(m => m == null);

            int count = 0;
            TeamId first = default;
            bool haveFirst = false;
            bool multiple = false;

            foreach (ITeamMember member in this.occupants)
            {
                TeamId team = member.Team;
                if (!haveFirst)
                {
                    first = team;
                    haveFirst = true;
                    count = 1;
                }
                else if (team != first)
                {
                    multiple = true;
                    break;
                }
            }

            if (multiple)
                return 2;

            if (haveFirst)
            {
                soleTeam = first;
                return 1;
            }

            return count;
        }

        /// <summary>Fires a progress signal only when progress moved meaningfully since the last report.</summary>
        private void ReportProgress()
        {
            if (Mathf.Abs(this.progress - this.lastReportedProgress) < ProgressEpsilon)
                return;

            this.lastReportedProgress = this.progress;
            this.signalBus?.Fire(new ZoneCaptureProgressSignal(this.transform, this.capturingTeam, this.progress));
        }

        /// <summary>
        /// Tints the marker to the current owner's color via a shared <see cref="MaterialPropertyBlock"/>.
        /// No-op until team data is injected (see <see cref="Construct"/>).
        /// </summary>
        private void RecolorMarker()
        {
            if (this.marker == null || this.teams == null)
                return;

            Color color = this.teams.GetDefinition(this.owner).Color;

            sharedBlock ??= new MaterialPropertyBlock();
            this.marker.GetPropertyBlock(sharedBlock);
            sharedBlock.SetColor(BaseColorId, color);
            this.marker.SetPropertyBlock(sharedBlock);
        }

        private void TryRegister()
        {
            if (this.registered || this.registry == null || !this.enabledActive)
                return;

            this.registry.Register(this);
            this.registered = true;
        }
    }
}
