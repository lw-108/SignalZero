using Godot;
using System;

namespace SpaceExplore
{
    /// <summary>
    /// Handles diegetic signal hunting: frequency tuning, ping pulses, and signal strength
    /// degradation based on distance and planetary interference.
    /// </summary>
    public partial class SignalHunter : Node
    {
        [Export] public Node3D? VehicleNode { get; set; }
        [Export] public Node3D? TargetBeaconNode { get; set; }
        [Export] public float MaxSignalRange { get; set; } = 500.0f;
        [Export] public float TargetFrequencyMHz { get; set; } = 142.8f;

        public float CurrentFrequencyMHz { get; set; } = 140.0f;
        public float SignalStrength { get; private set; } = 0.0f; // 0.0 (lost) to 1.0 (clear)

        [Signal]
        public delegate void SignalPingedEventHandler(float strength, float distance, Vector3 direction);

        public override void _Process(double delta)
        {
            UpdateSignalStrength();
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (@event.IsActionPressed("ping_signal"))
            {
                TriggerPing();
            }
        }

        public void TriggerPing()
        {
            if (VehicleNode == null || TargetBeaconNode == null) return;

            Vector3 toTarget = TargetBeaconNode.GlobalPosition - VehicleNode.GlobalPosition;
            float distance = toTarget.Length();
            Vector3 direction = distance > 0.001f ? toTarget / distance : Vector3.Forward;

            EmitSignal(SignalName.SignalPinged, SignalStrength, distance, direction);
        }

        private void UpdateSignalStrength()
        {
            if (VehicleNode == null || TargetBeaconNode == null)
            {
                SignalStrength = 0.0f;
                return;
            }

            float distance = VehicleNode.GlobalPosition.DistanceTo(TargetBeaconNode.GlobalPosition);
            float distanceFactor = Mathf.Clamp(1.0f - (distance / MaxSignalRange), 0.0f, 1.0f);

            // Frequency tuning accuracy (within +/- 5 MHz)
            float freqDiff = Mathf.Abs(CurrentFrequencyMHz - TargetFrequencyMHz);
            float freqFactor = Mathf.Clamp(1.0f - (freqDiff / 5.0f), 0.0f, 1.0f);

            SignalStrength = distanceFactor * freqFactor;
        }
    }
}
