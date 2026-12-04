using Godot;

namespace SpaceExplore
{
    /// <summary>
    /// Generates 3D planetary terrain with mountains, asteroid craters, scattered rocks,
    /// and planet-specific atmosphere/fog when landing on an exoplanet.
    /// </summary>
    public partial class PlanetSurfaceGenerator : Node3D
    {
        [Export] public WorldEnvironment? WorldEnv { get; set; }
        [Export] public int GridSize { get; set; } = 64;
        [Export] public float TerrainScale { get; set; } = 4.0f;

        private StaticBody3D? _terrainBody;
        private Node3D? _rocksContainer;

        public void GeneratePlanetSurface(string planetName)
        {
            _terrainBody?.QueueFree();
            _rocksContainer?.QueueFree();

            Color groundColor = planetName switch
            {
                "Vesper-Prime" => new Color(0.22f, 0.42f, 0.55f),
                "Kalypso-Void" => new Color(0.32f, 0.18f, 0.42f),
                _ => new Color(0.52f, 0.28f, 0.18f) // Acheron-IV
            };

            Color fogColor = planetName switch
            {
                "Vesper-Prime" => new Color(0.15f, 0.35f, 0.50f),
                "Kalypso-Void" => new Color(0.20f, 0.10f, 0.30f),
                _ => new Color(0.35f, 0.18f, 0.12f)
            };

            if (WorldEnv?.Environment != null)
            {
                WorldEnv.Environment.FogEnabled = true;
                WorldEnv.Environment.FogLightColor = fogColor;
                WorldEnv.Environment.FogDensity = 0.018f;
            }

            var st = new SurfaceTool();
            st.Begin(Mesh.PrimitiveType.Triangles);

            float half = GridSize * 0.5f;
            float[,] heights = new float[GridSize + 1, GridSize + 1];

            for (int z = 0; z <= GridSize; z++)
            {
                for (int x = 0; x <= GridSize; x++)
                {
                    float wx = (x - half) * TerrainScale;
                    float wz = (z - half) * TerrainScale;

                    // Mountains & hills
                    float h = Mathf.Sin(wx * 0.05f) * Mathf.Cos(wz * 0.05f) * 6.0f;
                    h += Mathf.Sin(wx * 0.14f + wz * 0.1f) * 2.0f;

                    // Asteroid craters
                    float d1 = new Vector2(wx - 35f, wz + 30f).Length();
                    if (d1 < 18f) h -= (18f - d1) * 0.35f;

                    float d2 = new Vector2(wx + 45f, wz - 40f).Length();
                    if (d2 < 22f) h -= (22f - d2) * 0.3f;

                    heights[x, z] = h;
                }
            }

            for (int z = 0; z < GridSize; z++)
            {
                for (int x = 0; x < GridSize; x++)
                {
                    Vector3 v00 = new((x - half) * TerrainScale, heights[x, z], (z - half) * TerrainScale);
                    Vector3 v10 = new((x + 1 - half) * TerrainScale, heights[x + 1, z], (z - half) * TerrainScale);
                    Vector3 v01 = new((x - half) * TerrainScale, heights[x, z + 1], (z + 1 - half) * TerrainScale);
                    Vector3 v11 = new((x + 1 - half) * TerrainScale, heights[x + 1, z + 1], (z + 1 - half) * TerrainScale);

                    st.AddVertex(v00); st.AddVertex(v10); st.AddVertex(v11);
                    st.AddVertex(v00); st.AddVertex(v11); st.AddVertex(v01);
                }
            }

            st.GenerateNormals();
            ArrayMesh mesh = st.Commit();

            _terrainBody = new StaticBody3D { Name = "PlanetTerrain" };
            var meshInst = new MeshInstance3D
            {
                Mesh = mesh,
                MaterialOverride = new StandardMaterial3D { AlbedoColor = groundColor, Roughness = 0.9f }
            };
            _terrainBody.AddChild(meshInst);
            _terrainBody.AddChild(new CollisionShape3D { Shape = mesh.CreateTrimeshShape() });
            AddChild(_terrainBody);

            // Scatter 3D rocks
            _rocksContainer = new Node3D { Name = "Rocks" };
            var rng = new RandomNumberGenerator();
            rng.Randomize();
            var rockMat = new StandardMaterial3D { AlbedoColor = groundColor * 0.7f, Roughness = 0.95f };

            for (int i = 0; i < 60; i++)
            {
                float rx = rng.RandfRange(-90, 90);
                float rz = rng.RandfRange(-90, 90);
                float r = rng.RandfRange(0.6f, 2.8f);
                var rock = new MeshInstance3D
                {
                    Position = new Vector3(rx, 1.0f, rz),
                    Mesh = new SphereMesh { Radius = r, Height = r * 1.4f, RadialSegments = 6, Rings = 4 },
                    MaterialOverride = rockMat
                };
                _rocksContainer.AddChild(rock);
            }
            AddChild(_rocksContainer);
        }
    }
}
