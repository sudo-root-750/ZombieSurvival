using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// First-person player: move, sprint (stamina), jump, melee bat, flashlight.
// PC: WASD + mouse, Shift = run, Space = jump, Left click = swing.
// Android: on-screen joystick and buttons (see TouchInput).
public class Player : MonoBehaviour
{
    public float health = 100f;
    public float stamina = 100f;
    public float hurt;                 // red screen flash (0..1)
    public Camera cam;

    CharacterController cc;
    Light flashlight;
    Transform batPivot;
    float yaw, pitch, velY;
    float cooldown;
    float swingT = 1f;
    bool exhausted;

    void Awake()
    {
        cc = GetComponent<CharacterController>();

        GameObject camGo = new GameObject("PlayerCamera");
        camGo.tag = "MainCamera";
        camGo.transform.SetParent(transform, false);
        camGo.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        cam = camGo.AddComponent<Camera>();
        cam.fieldOfView = 75f;
        cam.nearClipPlane = 0.05f;
        cam.farClipPlane = 160f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        camGo.AddComponent<AudioListener>();

        // flashlight
        GameObject fl = new GameObject("Flashlight");
        fl.transform.SetParent(camGo.transform, false);
        flashlight = fl.AddComponent<Light>();
        flashlight.type = LightType.Spot;
        flashlight.range = 30f;
        flashlight.spotAngle = 60f;
        flashlight.intensity = 0f;
        flashlight.shadows = LightShadows.None;

        // baseball bat (a pivot so it can swing)
        batPivot = new GameObject("BatPivot").transform;
        batPivot.SetParent(camGo.transform, false);
        batPivot.localPosition = new Vector3(0.38f, -0.32f, 0.45f);
        Util.Prim(PrimitiveType.Cube, "Bat", batPivot, new Vector3(0f, 0f, 0.38f),
                  new Vector3(0.07f, 0.07f, 0.85f), new Color(0.5f, 0.33f, 0.16f), false);
        Util.Prim(PrimitiveType.Cube, "Grip", batPivot, new Vector3(0f, 0f, 0.02f),
                  new Vector3(0.09f, 0.09f, 0.2f), new Color(0.08f, 0.08f, 0.08f), false);
        batPivot.localRotation = Quaternion.Euler(-45f, 0f, 0f);
    }

    void Start()
    {
        if (!TouchInput.Active)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        float dt = Time.deltaTime;

        hurt = Mathf.Max(0f, hurt - dt * 1.5f);
        flashlight.intensity = Mathf.Lerp(0f, 3.2f, 1f - gm.Dayness);
        cam.backgroundColor = RenderSettings.fogColor;

        if (gm.gameOver)
        {
            UpdateBat(dt);
            return;
        }

        // ---- read input ----
        Vector2 mv, lk;
        bool sprint, jump, attack;
        if (TouchInput.Active)
        {
            TouchInput t = gm.touch;
            mv = t.move; lk = t.look; sprint = t.sprint; jump = t.jumpDown; attack = t.attack;
        }
        else
        {
            mv = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            lk = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * 2f;
            sprint = Input.GetKey(KeyCode.LeftShift);
            jump = Input.GetKeyDown(KeyCode.Space);
            attack = Input.GetMouseButton(0);

            if (Cursor.lockState != CursorLockMode.Locked)
            {
                // click the game window to capture the mouse again
                if (Input.GetMouseButtonDown(0))
                {
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                }
                lk = Vector2.zero;
                attack = false;
            }
        }

        // ---- look ----
        yaw += lk.x;
        pitch = Mathf.Clamp(pitch - lk.y, -80f, 80f);
        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        // ---- move ----
        Vector3 dir = transform.right * mv.x + transform.forward * mv.y;
        if (dir.sqrMagnitude > 1f) dir.Normalize();
        bool moving = dir.sqrMagnitude > 0.01f;

        bool running = sprint && moving && !exhausted && stamina > 0f;
        float speed = running ? 8f : 4.6f;
        if (running) stamina -= 20f * dt;
        else stamina = Mathf.Min(100f, stamina + 16f * dt);
        if (stamina <= 0f) { stamina = 0f; exhausted = true; }
        if (exhausted && stamina > 25f) exhausted = false;

        if (cc.isGrounded)
        {
            if (velY < 0f) velY = -2f;
            if (jump && stamina >= 10f)
            {
                velY = 7.6f;
                stamina -= 10f;
            }
        }
        velY -= 22f * dt;
        cc.Move((dir * speed + Vector3.up * velY) * dt);

        if (transform.position.y < -10f)   // safety net
        {
            cc.enabled = false;
            transform.position = new Vector3(0f, 0.1f, 0f);
            cc.enabled = true;
            velY = 0f;
        }

        // ---- attack ----
        cooldown -= dt;
        if (attack && cooldown <= 0f && stamina >= 8f)
        {
            cooldown = 0.6f;
            stamina -= 8f;
            swingT = 0f;
            StartCoroutine(HitRoutine());
        }
        UpdateBat(dt);
    }

    void UpdateBat(float dt)
    {
        if (swingT < 1f) swingT += dt / 0.35f;
        float k = Mathf.Sin(Mathf.Clamp01(swingT) * Mathf.PI);
        batPivot.localRotation = Quaternion.Euler(Mathf.Lerp(-45f, 55f, k), Mathf.Lerp(0f, -25f, k), 0f);
    }

    IEnumerator HitRoutine()
    {
        yield return new WaitForSeconds(0.16f);   // hit lands mid-swing
        if (GameManager.Instance == null || GameManager.Instance.gameOver) yield break;

        Vector3 center = transform.position + Vector3.up * 1.0f + transform.forward * 1.2f;
        Collider[] cols = Physics.OverlapSphere(center, 1.7f);
        HashSet<Zombie> done = new HashSet<Zombie>();
        foreach (Collider c in cols)
        {
            Zombie z = c.GetComponentInParent<Zombie>();
            if (z == null || z.dead || !done.Add(z)) continue;

            Vector3 to = z.transform.position - transform.position;
            to.y = 0f;
            if (to.magnitude > 2.9f || Vector3.Angle(transform.forward, to) > 75f) continue;
            z.TakeDamage(38f, transform.forward, true);
        }
    }

    public void TakeDamage(float d)
    {
        if (GameManager.Instance.gameOver) return;
        health -= d;
        hurt = 1f;
        if (health <= 0f)
        {
            health = 0f;
            GameManager.Instance.GameOver();
        }
    }

    public void Heal(float h)
    {
        health = Mathf.Min(100f, health + h);
    }
}
