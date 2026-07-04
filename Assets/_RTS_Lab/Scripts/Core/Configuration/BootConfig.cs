#nullable enable
using System;
using System.Collections.Generic;
using UnityEngine;

namespace RTSLab.Core.Configuration
{
    /// <summary>
    /// Author-facing boot data: which global scenes to load additively at startup, and which map to
    /// enter first. Create via Assets → Create → RTS Lab → Boot Config and assign it on the
    /// ProjectLifetimeScope in 00_Bootstrap. No code needed to change the boot set.
    /// </summary>
    [CreateAssetMenu(menuName = "RTS Lab/Boot Config", fileName = "BootConfig")]
    public sealed class BootConfig : ScriptableObject
    {
        [Tooltip("Global scenes loaded additively at boot and never unloaded (UI, lighting, camera).")]
        [SerializeField] private string[] globalScenes = Array.Empty<string>();

        [Tooltip("Map scene entered after the global scenes finish loading.")]
        [SerializeField] private string firstMapScene = string.Empty;

        public IReadOnlyList<string> GlobalScenes => this.globalScenes;
        public string FirstMapScene => this.firstMapScene;
    }
}
