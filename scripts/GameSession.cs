namespace SpaceExplore
{
    /// <summary>
    /// Holds player selections across scenes (chosen ship, current planet, etc.).
    /// </summary>
    public static class GameSession
    {
        public static string SelectedShipPath { get; set; } = "res://scenes/assets/models/ships/low-poly_spaceship.glb";
        public static string CurrentPlanetName { get; set; } = "Acheron-IV";
    }
}
