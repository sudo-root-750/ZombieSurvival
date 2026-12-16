using System.Collections.Generic;
using UnityEngine;

// Builds the city: ground, roads, buildings, stairs to roofs, cars, crates, lamps.
public static class World
{
    public const float Half = 80f;   // map is 160 x 160

    public static List<Light> Lamps = new List<Light>();
    static List<Rect> blocks = new List<Rect>();   // footprints (x,z) of solid objects

    public static bool IsBlocked(Vector3 p, float margin)
    {
        foreach (Rect r in blocks)
        {
            if (p.x > r.xMin - margin && p.x < r.xMax + margin &&
                p.z > r.yMin - margin && p.z < r.yMax + margin)
                return true;
        }
        return false;
    }

    static void AddBlock(float x, float z, float w, float d)
    {
        blocks.Add(new Rect(x - w / 2f, z - d / 2f, w, d));
    }

    public static void Build()
    {
        blocks.Clear();
        Lamps.Clear();
        Transform root = new GameObject("World").transform;

        // Ground and roads
        Util.Prim(PrimitiveType.Cube, "Ground", root, new Vector3(0, -0.5f, 0),
                  new Vector3(Half * 2f + 20f, 1f, Half * 2f + 20f), new Color(0.22f, 0.25f, 0.2f), true);
        Color road = new Color(0.14f, 0.14f, 0.15f);
        Util.Prim(PrimitiveType.Cube, "RoadX", root, new Vector3(0, 0.01f, 0),
                  new Vector3(Half * 2f, 0.02f, 10f), road, false);
        Util.Prim(PrimitiveType.Cube, "RoadZ", root, new Vector3(0, 0.012f, 0),
                  new Vector3(10f, 0.02f, Half * 2f), road, false);

        // Boundary walls
        Color wall = new Color(0.1f, 0.1f, 0.11f);
        float e = Half + 1f;
        Util.Prim(PrimitiveType.Cube, "WallN", root, new Vector3(0, 2.5f, e), new Vector3(Half * 2f + 4f, 5f, 2f), wall, true);
        Util.Prim(PrimitiveType.Cube, "WallS", root, new Vector3(0, 2.5f, -e), new Vector3(Half * 2f + 4f, 5f, 2f), wall, true);
        Util.Prim(PrimitiveType.Cube, "WallE", root, new Vector3(e, 2.5f, 0), new Vector3(2f, 5f, Half * 2f + 4f), wall, true);
        Util.Prim(PrimitiveType.Cube, "WallW", root, new Vector3(-e, 2.5f, 0), new Vector3(2f, 5f, Half * 2f + 4f), wall, true);

        BuildBuildings(root);
        BuildCars(root);
        BuildCrates(root);
        BuildLamps(root);
    }

    static void BuildBuildings(Transform root)
    {
        int placed = 0;
        int tries = 0;
        while (placed < 22 && tries++ < 600)
        {
            float w = Random.Range(7f, 14f);
            float d = Random.Range(7f, 14f);
            float x = Random.Range(-Half + w / 2f + 3f, Half - w / 2f - 3f);
            float z = Random.Range(-Half + d / 2f + 3f, Half - d / 2f - 3f);

            // keep the roads and the spawn area free
            if (Mathf.Abs(x) < 8f + w / 2f || Mathf.Abs(z) < 8f + d / 2f) continue;

            Rect area = new Rect(x - w / 2f - 6f, z - d / 2f - 6f, w + 12f, d + 12f);
            bool free = true;
            foreach (Rect r in blocks)
            {
                if (area.Overlaps(r)) { free = false; break; }
            }
            if (!free) continue;

            bool climbable = Random.value < 0.3f;
            float h = climbable ? 3f : Random.Range(4f, 11f);
            float g = Random.Range(0.32f, 0.5f);
            Color c = new Color(g, g * 0.97f, g * 0.92f);

            Util.Prim(PrimitiveType.Cube, "Building", root, new Vector3(x, h / 2f, z), new Vector3(w, h, d), c, true);
            AddBlock(x, z, w, d);

            // dark windows on the front and back faces
            if (h > 5f)
            {
                Color glass = new Color(0.04f, 0.05f, 0.07f);
                for (int i = -2; i <= 2; i++)
                {
                    float wx = x + i * (w / 5f);
                    Util.Prim(PrimitiveType.Cube, "Window", root, new Vector3(wx, h * 0.6f, z + d / 2f + 0.02f), new Vector3(1.2f, 1.4f, 0.05f), glass, false);
                    Util.Prim(PrimitiveType.Cube, "Window", root, new Vector3(wx, h * 0.6f, z - d / 2f - 0.02f), new Vector3(1.2f, 1.4f, 0.05f), glass, false);
                }
            }

            // stairs made of blocks so the player can climb a low roof
            if (climbable)
            {
                float side = Random.value < 0.5f ? 1f : -1f;
                for (int k = 0; k < 3; k++)
                {
                    float sh = 3f - k;
                    float cx = x + side * (w / 2f + 0.75f + k * 1.5f);
                    Util.Prim(PrimitiveType.Cube, "Step", root, new Vector3(cx, sh / 2f, z), new Vector3(1.5f, sh, 2.5f), new Color(0.3f, 0.28f, 0.26f), true);
                    AddBlock(cx, z, 1.5f, 2.5f);
                }
            }
            placed++;
        }
    }

    static void BuildCars(Transform root)
    {
        Color[] colors =
        {
            new Color(0.5f, 0.1f, 0.1f), new Color(0.15f, 0.2f, 0.4f),
            new Color(0.35f, 0.35f, 0.37f), new Color(0.3f, 0.3f, 0.12f)
        };
        int placed = 0;
        int tries = 0;
        while (placed < 14 && tries++ < 300)
        {
            Vector3 p = new Vector3(Random.Range(-Half + 6f, Half - 6f), 0f, Random.Range(-Half + 6f, Half - 6f));
            if (p.magnitude < 8f || IsBlocked(p, 3.5f)) continue;

            Transform car = new GameObject("Car").transform;
            car.SetParent(root, false);
            car.position = p;
            car.rotation = Quaternion.Euler(0, Random.value < 0.5f ? 0f : 90f, 0);
            Color c = colors[Random.Range(0, colors.Length)];
            Util.Prim(PrimitiveType.Cube, "Body", car, new Vector3(0, 0.7f, 0), new Vector3(1.9f, 0.8f, 4.2f), c, true);
            Util.Prim(PrimitiveType.Cube, "Cab", car, new Vector3(0, 1.4f, -0.2f), new Vector3(1.7f, 0.7f, 2.0f), c * 0.8f, true);
            Util.Prim(PrimitiveType.Cube, "Wheels", car, new Vector3(0, 0.3f, 0), new Vector3(2.0f, 0.5f, 3.2f), new Color(0.05f, 0.05f, 0.05f), false);
            AddBlock(p.x, p.z, 4.6f, 4.6f);
            placed++;
        }
    }

    static void BuildCrates(Transform root)
    {
        int placed = 0;
        int tries = 0;
        while (placed < 30 && tries++ < 300)
        {
            Vector3 p = new Vector3(Random.Range(-Half + 4f, Half - 4f), 0f, Random.Range(-Half + 4f, Half - 4f));
            if (p.magnitude < 7f || IsBlocked(p, 1.5f)) continue;

            float h = Random.value < 0.5f ? 1f : 1.5f;
            Util.Prim(PrimitiveType.Cube, "Crate", root, new Vector3(p.x, h / 2f, p.z),
                      new Vector3(1.2f, h, 1.2f), new Color(0.38f, 0.26f, 0.14f), true);
            AddBlock(p.x, p.z, 1.2f, 1.2f);
            placed++;
        }
    }

    static void BuildLamps(Transform root)
    {
        float[] spots = { -60f, -30f, 30f, 60f };
        foreach (float s in spots)
        {
            MakeLamp(root, new Vector3(6.5f, 0f, s));
            MakeLamp(root, new Vector3(s, 0f, -6.5f));
        }
    }

    static void MakeLamp(Transform root, Vector3 p)
    {
        Util.Prim(PrimitiveType.Cylinder, "LampPost", root, new Vector3(p.x, 2.5f, p.z), new Vector3(0.18f, 2.5f, 0.18f), new Color(0.12f, 0.12f, 0.12f), true);
        GameObject bulb = Util.Prim(PrimitiveType.Sphere, "LampBulb", root, new Vector3(p.x, 5.1f, p.z), new Vector3(0.5f, 0.5f, 0.5f), new Color(1f, 0.9f, 0.6f), false);
        Light l = bulb.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = new Color(1f, 0.85f, 0.55f);
        l.range = 16f;
        l.intensity = 0f;
        l.shadows = LightShadows.None;
        Lamps.Add(l);
        AddBlock(p.x, p.z, 0.4f, 0.4f);
    }
}
