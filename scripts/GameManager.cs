using Godot;
using System;

namespace SpaceExplore
{
    /// <summary>
    /// Coordinates the core mission loop: Orbit -> Scan -> Deploy -> Extract -> Decode Logs.
    /// </summary>
    public partial class GameManager : Node
    {
        public enum MissionPhase
        {
            OrbitScan,
            SurfaceDeployed,
            Extracting,
            MissionComplete
        }

        public MissionPhase CurrentPhase { get; private set; } = MissionPhase.OrbitScan;
        public int CoresRecovered { get; private set; } = 0;

        [Signal]
        public delegate void PhaseChangedEventHandler(int newPhase);

        public void SetPhase(MissionPhase phase)
        {
            CurrentPhase = phase;
            EmitSignal(SignalName.PhaseChanged, (int)phase);
        }

        public void CompleteExtraction()
        {
            CoresRecovered++;
            SetPhase(MissionPhase.MissionComplete);
        }
    }
}
