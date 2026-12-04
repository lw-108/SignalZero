using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Hovering aerial drone controller with battery drain and tilt feedback.
    /// </summary>
    public partial class DroneController : CharacterBody3D
    {
        [Export] public float MoveSpeed { get; set; } = 14.0f;
        [Export] public float VerticalSpeed { get; set; } = 8.0f;
        [Export] public float Acceleration { get; set; } = 6.0f;
        [Export] public float Battery { get; set; } = 100.0f;
        [Export] public float BatteryDrainPerSec { get; set; } = 2.5f;

        public bool IsControlled { get; set; } = false;

        public override void _PhysicsProcess(double delta)
        {
            float dt = (float)delta;

            if (!IsControlled || Battery <= 0.0f)
            {
                Velocity = Velocity.Lerp(Vector3.Zero, dt * 3.0f);
                MoveAndSlide();
                return;
            }

            Vector2 inputDir = Input.GetVector("move_left", "move_right", "move_forward", "move_backward");
            float verticalInput = Input.GetAxis("move_down", "move_up");

            Vector3 forward = -GlobalTransform.Basis.Z;
            Vector3 right = GlobalTransform.Basis.X;
            Vector3 targetVelocity = (forward * -inputDir.Y + right * inputDir.X).Normalized() * MoveSpeed;
            targetVelocity.Y = verticalInput * VerticalSpeed;

            Velocity = Velocity.Lerp(targetVelocity, dt * Acceleration);
            MoveAndSlide();

            if (Velocity.LengthSquared() > 0.1f)
            {
                Battery = Mathf.Max(0.0f, Battery - BatteryDrainPerSec * dt);
            }
        }
    }
}
