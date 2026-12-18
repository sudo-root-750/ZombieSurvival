using System.Collections.Generic;
using UnityEngine;

public static class Util
{
    // Creates a colored primitive. All models in this game are built from these.
    public static GameObject Prim(PrimitiveType type, string name, Transform parent,
                                  Vector3 localPos, Vector3 scale, Color color, bool collider)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        go.GetComponent<Renderer>().material.color = color;
        if (!collider)
            Object.Destroy(go.GetComponent<Collider>());
        return go;
    }

    // Same, but the surface is a glowing (unlit) color: windows, eyes, bulbs.
    public static GameObject GlowPrim(PrimitiveType type, string name, Transform parent,
                                      Vector3 localPos, Vector3 scale, Color color)
    {
        GameObject go = Prim(type, name, parent, localPos, scale, color, false);
        Shader sh = Shader.Find("Unlit/Color");
        if (sh != null)
        {
            Material m = new Material(sh);
            m.color = color;
            go.GetComponent<Renderer>().material = m;
        }
        return go;
    }

    // ---------------------------------------------------------------- shared materials
    // Many small decorations (windows, doors, parapets) share ONE material per color,
    // so Unity can batch them and the game stays fast on phones.
    static readonly Dictionary<string, Material> shared = new Dictionary<string, Material>();

    public static GameObject SharedPrim(PrimitiveType type, string name, Transform parent,
                                        Vector3 localPos, Vector3 scale, Color color, bool glow)
    {
        GameObject go = GameObject.CreatePrimitive(type);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = localPos;
        go.transform.localScale = scale;
        Object.Destroy(go.GetComponent<Collider>());

        Renderer r = go.GetComponent<Renderer>();
        string key = color.ToString() + (glow ? "g" : "l");
        Material m;
        if (!shared.TryGetValue(key, out m) || m == null)
        {
            Material template = r.sharedMaterial;
            Shader unlit = glow ? Shader.Find("Unlit/Color") : null;
            m = unlit != null ? new Material(unlit) : new Material(template);
            m.color = color;
            shared[key] = m;
        }
        r.sharedMaterial = m;
        return go;
    }

    // ---------------------------------------------------------------- textures
    static readonly Dictionary<string, Texture2D> cache = new Dictionary<string, Texture2D>();

    // Soft procedural noise texture between two colors (concrete, asphalt, dirt...).
    // grain = amount of fine speckle, blotch = size of large stains.
    public static Texture2D Noise(string key, Color a, Color b, float blotch, float grain, int seed)
    {
        Texture2D t;
        if (cache.TryGetValue(key, out t) && t != null) return t;

        const int size = 128;
        t = new Texture2D(size, size, TextureFormat.RGB24, true);
        t.wrapMode = TextureWrapMode.Repeat;
        t.filterMode = FilterMode.Bilinear;
        System.Random rnd = new System.Random(seed);
        float ox = seed * 13.7f, oy = seed * 7.3f;

        Color[] px = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (float)x / size, v = (float)y / size;
                // tileable value: blend of perlin samples wrapped around the edges
                float n = Tileable(u, v, blotch, ox, oy) * 0.65f + Tileable(u, v, blotch * 3f, ox + 40f, oy + 40f) * 0.35f;
                float speck = ((float)rnd.NextDouble() - 0.5f) * grain;
                px[y * size + x] = Color.Lerp(a, b, Mathf.Clamp01(n + speck));
            }
        }
        t.SetPixels(px);
        t.Apply(true);
        cache[key] = t;
        return t;
    }

    static float Tileable(float u, float v, float freq, float ox, float oy)
    {
        float f = Mathf.Max(1f, Mathf.Round(freq));
        float p00 = Mathf.PerlinNoise(ox + u * f, oy + v * f);
        float p10 = Mathf.PerlinNoise(ox + (u - 1f) * f, oy + v * f);
        float p01 = Mathf.PerlinNoise(ox + u * f, oy + (v - 1f) * f);
        float p11 = Mathf.PerlinNoise(ox + (u - 1f) * f, oy + (v - 1f) * f);
        return Mathf.Lerp(Mathf.Lerp(p00, p10, u), Mathf.Lerp(p01, p11, u), v);
    }

    // Puts a texture on an object and repeats it tx x ty times.
    public static void Texture(GameObject go, Texture2D tex, float tx, float ty)
    {
        Material m = go.GetComponent<Renderer>().material;
        m.mainTexture = tex;
        m.mainTextureScale = new Vector2(tx, ty);
    }
}
