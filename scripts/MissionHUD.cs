using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Ties together GameManager, CameraManager, SignalHunter, RoverController,
    /// and the CRT Signal-Loss Shader for a complete playable loop.
    /// </summary>
    public partial class MissionHUD : CanvasLayer
    {
        [Export] public GameManager? GameManager { get; set; }
        [Export] public CameraManager? CameraManager { get; set; }
        [Export] public SignalHunter? SignalHunter { get; set; }
        [Export] public RoverController? Rover { get; set; }
        [Export] public DroneController? Drone { get; set; }
        [Export] public PlayerFPS? PlayerFps { get; set; }
        [Export] public SpaceshipController? Spaceship { get; set; }
        [Export] public PlanetSurfaceGenerator? SurfaceGenerator { get; set; }
        [Export] public VehicleSidebar? Sidebar { get; set; }

        [Export] public Label? StatusLabel { get; set; }
        [Export] public Label? TelemetryLabel { get; set; }
        [Export] public TextureRect? FullscreenFeed { get; set; }

        private ShaderMaterial? _crtMaterial;

        public override void _Ready()
        {
            if (FullscreenFeed?.Material is ShaderMaterial mat)
            {
                _crtMaterial = mat;
            }

            if (CameraManager != null)
            {
                CameraManager.CameraModeChanged += OnCameraModeChanged;
                OnCameraModeChanged((int)CameraManager.CurrentMode);
            }

            if (GameManager != null)
            {
                GameManager.PhaseChanged += OnPhaseChanged;
            }
        }

        public override void _Process(double delta)
        {
            if (SignalHunter != null && _crtMaterial != null)
            {
                _crtMaterial.SetShaderParameter("signal_strength", SignalHunter.SignalStrength);
            }

            UpdateTelemetry();
        }

        private void UpdateTelemetry()
        {
            if (TelemetryLabel == null) return;

            string camName = CameraManager != null ? CameraManager.CurrentMode.ToString() : "Cockpit";
            float battery = Rover != null ? Rover.CurrentBattery : 0f;
            float signal = SignalHunter != null ? SignalHunter.SignalStrength * 100f : 0f;
            bool hasCargo = Rover != null && Rover.HasCargo;

            TelemetryLabel.Text = $"CAM: {camName}  |  BAT: {battery:F0}%  |  SIG: {signal:F0}%  |  CORE: {(hasCargo ? "LOADED" : "NONE")}";
        }

        private void OnCameraModeChanged(int newMode)
        {
            var mode = (CameraManager.CameraMode)newMode;
            if (FullscreenFeed != null)
            {
                FullscreenFeed.Visible = mode != CameraManager.CameraMode.Cockpit;
            }
            if (Rover != null)
            {
                Rover.IsActive = mode != CameraManager.CameraMode.Cockpit;
            }
        }

        private void OnPhaseChanged(int newPhase)
        {
            if (StatusLabel == null) return;
            var phase = (GameManager.MissionPhase)newPhase;
            StatusLabel.Text = phase switch
            {
                GameManager.MissionPhase.OrbitScan => "ORBIT: Locate the Helios distress beacon [P to Ping]",
                GameManager.MissionPhase.SurfaceDeployed => "SURFACE: Drive to the Black-Box Core [1/2/3 to Switch Cam]",
                GameManager.MissionPhase.Extracting => "EXTRACTING: Return core to the Drop Zone!",
                GameManager.MissionPhase.MissionComplete => "MISSION COMPLETE: Core secured in The Magpie.",
                _ => ""
            };
        }

        public void OnCoreCollected(Node3D body)
        {
            if (body == Rover && Rover != null && !Rover.HasCargo)
            {
                Rover.HasCargo = true;
                GameManager?.SetPhase(GameManager.MissionPhase.Extracting);
            }
        }

        public void OnExtractionZoneEntered(Node3D body)
        {
            if (body == Rover && Rover != null && Rover.HasCargo)
            {
                GameManager?.CompleteExtraction();
            }
        }

        public void OnLandRequested(string planetName)
        {
            GameSession.CurrentPlanetName = planetName;
            if (Spaceship != null) Spaceship.IsInSpace = false;
            SurfaceGenerator?.GeneratePlanetSurface(planetName);

            if (Sidebar != null) Sidebar.IsLanded = true;
            if (PlayerFps != null)
            {
                PlayerFps.GlobalPosition = new Vector3(0, 8, 0);
                PlayerFps.IsActive = true;
                PlayerFps.FpsCamera?.MakeCurrent();
            }
            if (StatusLabel != null)
            {
                StatusLabel.Text = $"LANDED ON {planetName}: Walk [Up] | Sprint [Shift+Up] | Vehicles [E]";
            }
        }

        public void OnVehicleSelected(string vehicleType)
        {
            if (PlayerFps != null) PlayerFps.IsActive = false;
            if (Rover != null) Rover.IsActive = false;
            if (Drone != null) Drone.IsControlled = false;

            if (vehicleType == "drone" && Drone != null)
            {
                Drone.GlobalPosition = (PlayerFps?.GlobalPosition ?? Vector3.Zero) + new Vector3(0, 2, 0);
                Drone.IsControlled = true;
                Drone.GetNodeOrNull<Camera3D>("DroneCam")?.MakeCurrent();
            }
            else if (Rover != null)
            {
                Rover.GlobalPosition = (PlayerFps?.GlobalPosition ?? Vector3.Zero) + new Vector3(0, 2, 0);
                Rover.IsActive = true;
                CameraManager?.SetCameraMode(CameraManager.CameraMode.VehicleFPV);
            }
        }
    }
}
