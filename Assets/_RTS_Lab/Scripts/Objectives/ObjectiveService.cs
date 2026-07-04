#nullable enable
using System;
using System.Collections.Generic;
using RTSLab.Core.Definitions;
using RTSLab.Core.Logging;
using RTSLab.Core.Objectives;
using RTSLab.Core.Services;
using RTSLab.Core.Signals;
using RTSLab.Core.Teams;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace RTSLab.Runtime.Objectives
{
    /// <summary>
    /// Interprets the scenario's <see cref="ObjectiveDefinition"/> list against gameplay signals and decides
    /// the win condition. Holds live per-objective progress, increments it from capture/spawn/death signals
    /// (and elapsed time for survive goals), fires <see cref="ObjectiveProgressSignal"/> on every change, and
    /// fires <see cref="GameEndedSignal"/> once when every objective is complete. All progress is owned here;
    /// the definitions stay immutable design data.
    /// </summary>
    public sealed class ObjectiveService : IObjectiveService, IInitializable, ITickable, IDisposable
    {
        private readonly ObjectivesConfig config;
        private readonly SignalBus signalBus;
        private readonly ILogService log;

        private ObjectiveProgress[] progress = Array.Empty<ObjectiveProgress>();
        private TeamId playerTeam;
        private float survivedSeconds;
        private bool gameEnded;

        [UnityEngine.Scripting.Preserve]
        public ObjectiveService(ObjectivesConfig config, SignalBus signalBus, ILogService log)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
            this.signalBus = signalBus ?? throw new ArgumentNullException(nameof(signalBus));
            this.log = log ?? throw new ArgumentNullException(nameof(log));
        }

        public IReadOnlyList<ObjectiveProgress> Objectives => this.progress;

        public void Initialize()
        {
            this.playerTeam = new TeamId(this.config.PlayerTeamIndex);

            ObjectiveDefinition[] definitions = this.config.Objectives;
            this.progress = new ObjectiveProgress[definitions.Length];
            for (int i = 0; i < definitions.Length; i++)
            {
                ObjectiveDefinition definition = definitions[i];
                int target = TargetFor(definition);
                this.progress[i] = new ObjectiveProgress(definition, 0, target, target <= 0);
            }

            this.signalBus.Subscribe<ZoneCapturedSignal>(this.OnZoneCaptured);
            this.signalBus.Subscribe<UnitDiedSignal>(this.OnUnitDied);
            this.signalBus.Subscribe<UnitSpawnedSignal>(this.OnUnitSpawned);

            // A scenario whose targets are already satisfied (e.g. all zero) should still resolve.
            this.EvaluateGameEnd();
        }

        public void Dispose()
        {
            this.signalBus.TryUnsubscribe<ZoneCapturedSignal>(this.OnZoneCaptured);
            this.signalBus.TryUnsubscribe<UnitDiedSignal>(this.OnUnitDied);
            this.signalBus.TryUnsubscribe<UnitSpawnedSignal>(this.OnUnitSpawned);
        }

        public void Tick()
        {
            if (this.gameEnded)
                return;

            bool tracksSurvival = false;
            for (int i = 0; i < this.progress.Length; i++)
            {
                if (this.progress[i].Definition != null &&
                    this.progress[i].Definition.Type == ObjectiveType.SurviveSeconds)
                {
                    tracksSurvival = true;
                    break;
                }
            }

            if (!tracksSurvival)
                return;

            this.survivedSeconds += Time.deltaTime;
            int elapsed = Mathf.FloorToInt(this.survivedSeconds);

            for (int i = 0; i < this.progress.Length; i++)
            {
                if (this.progress[i].Definition != null &&
                    this.progress[i].Definition.Type == ObjectiveType.SurviveSeconds)
                {
                    this.SetCurrent(i, elapsed);
                }
            }
        }

        private void OnZoneCaptured(ZoneCapturedSignal signal)
        {
            if (signal.NewOwner != this.playerTeam)
                return;

            this.IncrementAll(ObjectiveType.CaptureZones);
        }

        private void OnUnitDied(UnitDiedSignal signal)
        {
            if (signal.Team == this.playerTeam)
                return;

            this.IncrementAll(ObjectiveType.DestroyEnemies);
        }

        private void OnUnitSpawned(UnitSpawnedSignal signal)
        {
            if (signal.Team != this.playerTeam)
                return;

            this.IncrementAll(ObjectiveType.SpawnUnits);
        }

        private void IncrementAll(ObjectiveType type)
        {
            for (int i = 0; i < this.progress.Length; i++)
            {
                ObjectiveProgress current = this.progress[i];
                if (current.Definition != null && current.Definition.Type == type)
                    this.SetCurrent(i, current.Current + 1);
            }
        }

        /// <summary>Applies a new Current value to one objective, clamps it, marks completion, and reports it.</summary>
        private void SetCurrent(int index, int value)
        {
            ObjectiveProgress before = this.progress[index];
            int clamped = Mathf.Clamp(value, 0, before.Target);
            bool completed = clamped >= before.Target;

            if (clamped == before.Current && completed == before.Completed)
                return;

            var updated = new ObjectiveProgress(before.Definition, clamped, before.Target, completed);
            this.progress[index] = updated;

            this.signalBus.Fire(new ObjectiveProgressSignal(updated.Definition, updated.Current, updated.Target, updated.Completed));

            if (completed && !before.Completed)
                this.EvaluateGameEnd();
        }

        private void EvaluateGameEnd()
        {
            if (this.gameEnded || this.progress.Length == 0)
                return;

            for (int i = 0; i < this.progress.Length; i++)
            {
                if (!this.progress[i].Completed)
                    return;
            }

            this.gameEnded = true;
            this.log.Info($"{nameof(ObjectiveService)}: all objectives complete; scenario won.");
            this.signalBus.Fire(new GameEndedSignal(GameResult.Won));
        }

        private static int TargetFor(ObjectiveDefinition definition)
        {
            if (definition == null)
                return 0;

            return definition.Type == ObjectiveType.SurviveSeconds
                ? Mathf.CeilToInt(definition.TargetSeconds)
                : definition.TargetCount;
        }
    }
}
