using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// 3D Interstellar Spaceship controller with Light-Speed Warp,
    /// Cockpit / 3rd-Person camera switching, and Planet Landing trigger.
    /// </summary>
    public partial class SpaceshipController : CharacterBody3D
    {
        [Export] public float CruiseSpeed { get; set; } = 35.0f;
        [Export] public float WarpSpeed { get; set; } = 220.0f;
        [Export] public float TurnSpeed { get; set; } = 1.8f;
        [Export] public float PitchSpeed { get; set; } = 1.4f;

        [Export] public Camera3D? ShipCockpitCam { get; set; }
        [Export] public Camera3D? ShipChaseCam { get; set; }

        public bool IsInSpace { get; set; } = true;
        public bool IsWarping { get; private set; } = false;
        public bool IsThirdPerson { get; private set; } = true;
        public string? NearbyPlanetName { get; set; }

        [Signal]
        public delegate void LandRequestedEventHandler(string planetName);

        public override void _Ready()
        {
            if (!string.IsNullOrEmpty(GameSession.SelectedShipPath))
            {
                var existing = GetNodeOrNull("ShipMesh");
                existing?.QueueFree();

                var packed = GD.Load<PackedScene>(GameSession.SelectedShipPath);
                if (packed != null)
                {
                    var shipInstance = packed.Instantiate();
                    shipInstance.Name = "ShipMesh";
                    AddChild(shipInstance);
                }
            }
            UpdateCamera();
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (!IsInSpace) return;

            if (@event.IsActionPressed("switch_camera"))
            {
                IsThirdPerson = !IsThirdPerson;
                UpdateCamera();
            }
            else if (@event is InputEventKey key && key.Pressed && !key.Echo)
            {
                if (key.Keycode == Key.L && !string.IsNullOrEmpty(NearbyPlanetName))
                {
                    EmitSignal(SignalName.LandRequested, NearbyPlanetName);
                }
            }
        }

        public void UpdateCamera()
        {
            if (!IsInSpace) return;
            if (ShipChaseCam != null) ShipChaseCam.Current = IsThirdPerson;
            if (ShipCockpitCam != null) ShipCockpitCam.Current = !IsThirdPerson;
        }

        public override void _PhysicsProcess(double delta)
        {
            if (!IsInSpace) return;

            float dt = (float)delta;
            IsWarping = Input.IsKeyPressed(Key.Shift);
            float targetSpeed = IsWarping ? WarpSpeed : CruiseSpeed;

            float forward = Input.GetActionStrength("move_forward") - Input.GetActionStrength("move_backward");
            float yaw = Input.GetActionStrength("move_left") - Input.GetActionStrength("move_right");
            float pitch = (Input.IsKeyPressed(Key.Q) ? 1.0f : 0.0f) - (Input.IsKeyPressed(Key.E) ? 1.0f : 0.0f);

            RotateObjectLocal(Vector3.Up, yaw * TurnSpeed * dt);
            RotateObjectLocal(Vector3.Right, pitch * PitchSpeed * dt);

            Vector3 forwardDir = -GlobalTransform.Basis.Z;
            Vector3 desiredVel = forwardDir * (IsWarping ? 1.0f : forward) * targetSpeed;
            Velocity = Velocity.Lerp(desiredVel, dt * 4.0f);
            MoveAndSlide();

            // Dynamic FOV for Light-Speed Warp feel
            float targetFov = IsWarping ? 105.0f : 75.0f;
            if (ShipChaseCam != null) ShipChaseCam.Fov = Mathf.Lerp(ShipChaseCam.Fov, targetFov, dt * 5.0f);
            if (ShipCockpitCam != null) ShipCockpitCam.Fov = Mathf.Lerp(ShipCockpitCam.Fov, targetFov, dt * 5.0f);
        }
    }
}
