using Godot;
using System;

namespace SpaceExplore
{
    /// <summary>
    /// 3D Planetary Rover / Drone controller with battery drain and extraction cargo state.
    /// Attach to a CharacterBody3D with your .glb/.fbx rover or drone mesh as a child.
    /// </summary>
    public partial class RoverController : CharacterBody3D
    {
        [Export] public float MoveSpeed { get; set; } = 12.0f;
        [Export] public float TurnSpeed { get; set; } = 2.2f;
        [Export] public float Gravity { get; set; } = 9.8f; // Adjust per planet/moon!
        [Export] public float MaxBattery { get; set; } = 100.0f;
        [Export] public float BatteryDrainPerSecond { get; set; } = 0.8f;

        public float CurrentBattery { get; private set; }
        public bool HasCargo { get; set; } = false;
        public bool IsActive { get; set; } = true;

        public override void _Ready()
        {
            CurrentBattery = MaxBattery;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (!IsActive || CurrentBattery <= 0.0f) return;

            float dt = (float)delta;
            Vector3 velocity = Velocity;

            if (!IsOnFloor())
            {
                velocity.Y -= Gravity * dt;
            }

            float forwardInput = Input.GetActionStrength("move_forward") - Input.GetActionStrength("move_backward");
            float turnInput = Input.GetActionStrength("move_left") - Input.GetActionStrength("move_right");

            RotateY(turnInput * TurnSpeed * dt);

            Vector3 forwardDir = -Transform.Basis.Z;
            Vector3 targetVelocity = forwardDir * forwardInput * MoveSpeed;

            velocity.X = targetVelocity.X;
            velocity.Z = targetVelocity.Z;

            Velocity = velocity;
            MoveAndSlide();

            if (Mathf.Abs(forwardInput) > 0.05f || Mathf.Abs(turnInput) > 0.05f)
            {
                CurrentBattery = Mathf.Max(0.0f, CurrentBattery - BatteryDrainPerSecond * dt);
            }
        }
    }
}
