using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runs the game: day/night cycle, zombie spawning, HUD (drawn with OnGUI), game over.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public Player player;
    public TouchInput touch;
    public bool gameOver;
    public int kills;
    public int nights;
    public bool IsNight { get; private set; }
    public float Dayness { get; private set; } = 1f;   // 1 = bright day, 0 = night

    const float CycleSeconds = 200f;   // one full day + night
    float clock = 0.12f;               // 0 = sunrise, 0.25 = noon, 0.5 = sunset, 0.75 = midnight
    Light sun;
    readonly List<Zombie> zombies = new List<Zombie>();
    float spawnTimer;
    string banner = "";
    float bannerTimer;
    GUIStyle label, labelRight, big, medium, small;
    Texture2D vignette;

    static readonly Color DayAmbient = new Color(0.55f, 0.55f, 0.5f);
    static readonly Color NightAmbient = new Color(0.09f, 0.1f, 0.16f);
    static readonly Color DayFog = new Color(0.62f, 0.68f, 0.72f);
    static readonly Color NightFog = new Color(0.03f, 0.035f, 0.06f);

    void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        QualitySettings.shadowDistance = 50f;

        World.Build();

        GameObject sunGo = new GameObject("Sun");
        sun = sunGo.AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.shadows = LightShadows.Hard;
        sun.color = new Color(1f, 0.95f, 0.85f);

        GameObject p = new GameObject("Player");
        p.transform.position = new Vector3(0f, 0.1f, 0f);
        CharacterController c = p.AddComponent<CharacterController>();
        c.height = 1.8f;
        c.radius = 0.4f;
        c.center = new Vector3(0f, 0.9f, 0f);
        c.stepOffset = 0.4f;
        player = p.AddComponent<Player>();

        touch = gameObject.AddComponent<TouchInput>();

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.ExponentialSquared;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        ApplyLighting();

        for (int i = 0; i < 8; i++) SpawnZombie(false, 18f, 45f);
        ShowBanner("Survive. Collect medkits. Beware the night.");
    }

    void Update()
    {
        if (gameOver) return;

        clock += Time.deltaTime / CycleSeconds;
        if (clock >= 1f) clock -= 1f;

        bool wasNight = IsNight;
        ApplyLighting();
        if (wasNight && !IsNight)
        {
            nights++;
            ShowBanner("You survived night " + nights + "!");
        }
        if (!wasNight && IsNight)
            ShowBanner("NIGHT FALLS - volatiles are hunting!");

        bannerTimer -= Time.deltaTime;
        RunSpawner();
    }

    void ApplyLighting()
    {
        float s = Mathf.Sin(clock * Mathf.PI * 2f);
        IsNight = s < -0.08f;
        Dayness = Mathf.Clamp01(s * 2f + 0.5f);

        sun.transform.rotation = Quaternion.Euler(clock * 360f, -30f, 0f);
        sun.intensity = Mathf.Clamp01(s * 3f) * 1.1f;

        RenderSettings.ambientLight = Color.Lerp(NightAmbient, DayAmbient, Dayness);
        RenderSettings.fogColor = Color.Lerp(NightFog, DayFog, Dayness);
        RenderSettings.fogDensity = Mathf.Lerp(0.03f, 0.012f, Dayness);

        foreach (Light l in World.Lamps)
            if (l != null) l.intensity = (1f - Dayness) * 1.6f;

        // lit windows and lamp bulbs glow only when it is dark
        bool lightsOn = Dayness < 0.4f;
        foreach (Renderer r in World.LitWindows)
            if (r != null) r.enabled = lightsOn;
        foreach (Renderer r in World.LampBulbs)
            if (r != null) r.enabled = lightsOn;
    }

    void RunSpawner()
    {
        spawnTimer -= Time.deltaTime;
        if (spawnTimer > 0f) return;
        spawnTimer = 1.2f;

        zombies.RemoveAll(z => z == null);
        int normal = 0, vols = 0;
        foreach (Zombie z in zombies)
        {
            if (z.dead) continue;
            if (z.isVolatile) vols++; else normal++;
        }

        int normalTarget = Mathf.Min(10 + nights * 2 + (IsNight ? 4 : 0), 28);
        int volTarget = IsNight ? Mathf.Min(2 + nights * 2, 10) : 0;

        if (vols < volTarget) SpawnZombie(true, 25f, 40f);
        else if (normal < normalTarget) SpawnZombie(false, 28f, 50f);
    }

    void SpawnZombie(bool vol, float min, float max)
    {
        for (int i = 0; i < 8; i++)
        {
            float a = Random.value * Mathf.PI * 2f;
            float d = Random.Range(min, max);
            Vector3 p = player.transform.position + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * d;
            p.y = 0.1f;
            if (Mathf.Abs(p.x) > World.Half - 3f || Mathf.Abs(p.z) > World.Half - 3f) continue;
            if (World.IsBlocked(p, 1.5f)) continue;
            zombies.Add(Zombie.Create(p, vol));
            return;
        }
    }

    void ShowBanner(string text)
    {
        banner = text;
        bannerTimer = 4f;
    }

    public void GameOver()
    {
        gameOver = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // ------------------------------------------------------------------ HUD
    static Texture2D MakeVignette()
    {
        Texture2D t = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        t.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float dx = (x - 31.5f) / 32f, dy = (y - 31.5f) / 32f;
                float a = Mathf.Clamp01((Mathf.Sqrt(dx * dx + dy * dy) - 0.45f) / 0.8f);
                t.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        }
        t.Apply();
        return t;
    }

    void Vignette(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, vignette);
        GUI.color = old;
    }

    static void Fill(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    static void Bar(float x, float y, float w, float h, float value, Color c)
    {
        Fill(new Rect(x - 2f, y - 2f, w + 4f, h + 4f), new Color(0f, 0f, 0f, 0.6f));
        Fill(new Rect(x, y, w * Mathf.Clamp01(value), h), c);
    }

    void OnGUI()
    {
        if (label == null)
        {
            label = new GUIStyle(GUI.skin.label) { fontSize = 22, fontStyle = FontStyle.Bold };
            label.normal.textColor = Color.white;
            labelRight = new GUIStyle(label) { alignment = TextAnchor.UpperRight };
            big = new GUIStyle(GUI.skin.label) { fontSize = 56, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            big.normal.textColor = Color.white;
            medium = new GUIStyle(big) { fontSize = 28 };
            small = new GUIStyle(label) { fontSize = 15 };
            vignette = MakeVignette();
        }

        float s = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1f));
        float vw = Screen.width / s;
        const float vh = 720f;
        bool repaint = Event.current.type == EventType.Repaint;

        if (repaint && player != null)
        {
            // screen-edge darkening (stronger at night) and red flash when hit
            Vignette(new Rect(0f, 0f, vw, vh), new Color(0f, 0f, 0f, Mathf.Lerp(0.8f, 0.45f, Dayness)));
            if (player.hurt > 0f)
                Vignette(new Rect(0f, 0f, vw, vh), new Color(0.9f, 0f, 0f, Mathf.Clamp01(player.hurt)));

            // health and stamina bars with labels
            Bar(20f, 20f, 260f, 22f, player.health / 100f, new Color(0.8f, 0.15f, 0.15f));
            Bar(20f, 52f, 260f, 12f, player.stamina / 100f, new Color(0.9f, 0.75f, 0.2f));

            // day/night strip: marker moves along the cycle
            float tx = vw - 330f, ty = 84f, tw = 310f;
            Fill(new Rect(tx, ty, tw, 8f), new Color(0f, 0f, 0f, 0.55f));
            Fill(new Rect(tx, ty, tw * 0.5f, 8f), new Color(0.95f, 0.8f, 0.35f, 0.9f));
            Fill(new Rect(tx + tw * 0.5f, ty, tw * 0.5f, 8f), new Color(0.2f, 0.25f, 0.5f, 0.9f));
            Fill(new Rect(tx + tw * clock - 3f, ty - 4f, 6f, 16f), Color.white);

            // crosshair
            Fill(new Rect(vw / 2f - 1f, vh / 2f - 8f, 2f, 16f), new Color(1f, 1f, 1f, 0.75f));
            Fill(new Rect(vw / 2f - 8f, vh / 2f - 1f, 16f, 2f), new Color(1f, 1f, 1f, 0.75f));
        }

        GUI.Label(new Rect(24f, 66f, 260f, 20f), "HEALTH " + Mathf.CeilToInt(player.health) + "   STAMINA " + Mathf.CeilToInt(player.stamina), small);
        GUI.Label(new Rect(vw - 330f, 14f, 310f, 30f), (IsNight ? "NIGHT" : "DAY") + "   Nights: " + nights, labelRight);
        GUI.Label(new Rect(vw - 330f, 44f, 310f, 30f), "Kills: " + kills, labelRight);

        if (bannerTimer > 0f && !gameOver)
            GUI.Label(new Rect(0f, 90f, vw, 50f), banner, medium);

        if (!TouchInput.Active && Time.timeSinceLevelLoad < 15f && !gameOver)
            GUI.Label(new Rect(20f, vh - 40f, 900f, 30f),
                      "WASD move   Shift run   Space jump   Left click swing bat   Esc release mouse", label);

        if (repaint && touch != null && !gameOver)
            touch.Draw(vw);

        if (gameOver)
        {
            if (repaint) Fill(new Rect(0f, 0f, vw, vh), new Color(0f, 0f, 0f, 0.7f));
            GUI.Label(new Rect(0f, 190f, vw, 80f), "YOU DIED", big);
            GUI.Label(new Rect(0f, 280f, vw, 50f), "Nights survived: " + nights + "     Kills: " + kills, medium);
            if (GUI.Button(new Rect(vw / 2f - 120f, 400f, 240f, 70f), "RESTART"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }
}
