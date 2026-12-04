using Godot;
using System;

namespace SpaceExplore
{
    /// <summary>
    /// Manages switching between Cockpit, Rover/Drone FPV, and External/Orbital cameras.
    /// </summary>
    public partial class CameraManager : Node
    {
        public enum CameraMode
        {
            Cockpit = 0,
            VehicleFPV = 1,
            ExternalChase = 2
        }

        [Export] public Camera3D? CockpitCamera { get; set; }
        [Export] public Camera3D? VehicleFpvCamera { get; set; }
        [Export] public Camera3D? ExternalChaseCamera { get; set; }

        public CameraMode CurrentMode { get; private set; } = CameraMode.Cockpit;

        [Signal]
        public delegate void CameraModeChangedEventHandler(int newMode);

        public override void _Ready()
        {
            SetCameraMode(CameraMode.Cockpit);
        }

        public override void _UnhandledInput(InputEvent @event)
        {
            if (@event.IsActionPressed("switch_camera"))
            {
                CycleCamera();
            }
            else if (@event is InputEventKey keyEvent && keyEvent.Pressed && !keyEvent.Echo)
            {
                if (keyEvent.Keycode == Key.Key1) SetCameraMode(CameraMode.Cockpit);
                else if (keyEvent.Keycode == Key.Key2) SetCameraMode(CameraMode.VehicleFPV);
                else if (keyEvent.Keycode == Key.Key3) SetCameraMode(CameraMode.ExternalChase);
            }
        }

        public void CycleCamera()
        {
            int next = ((int)CurrentMode + 1) % 3;
            SetCameraMode((CameraMode)next);
        }

        public void SetCameraMode(CameraMode mode)
        {
            CurrentMode = mode;

            if (CockpitCamera != null) CockpitCamera.Current = mode == CameraMode.Cockpit;
            if (VehicleFpvCamera != null) VehicleFpvCamera.Current = mode == CameraMode.VehicleFPV;
            if (ExternalChaseCamera != null) ExternalChaseCamera.Current = mode == CameraMode.ExternalChase;

            EmitSignal(SignalName.CameraModeChanged, (int)mode);
        }
    }
}
