
using System;
using UnityEngine;

namespace PantheonOfPharloom.Game
{
    /// <summary>
    /// Complete definition of an encounter including metadata and lifecycle hooks.
    /// Everything needed to define a boss encounter in one place.
    /// </summary>
    public class EncounterDefinition
    {
        public string Name { get; init; }
        public string Scene { get; init; }
        public string Marker { get; init; }
        public float TransitionDelay { get; init; } = 5.0f;
        public Vector2? CustomSpawnPoint { get; init; } = null;
        
        // Lifecycle hooks that survive scene transitions
        public Action SetupBeforeEnter { get; init; }
        public Action TeardownAfterExit { get; init; }
        
        // Type reference for the in-scene component
        public Type ComponentType { get; init; }
    }
}