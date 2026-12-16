using UnityEngine;

// A zombie built from primitives. Two kinds:
//  - normal: slow shambler, faster at night
//  - volatile: fast night hunter (Dying Light style), burns up at dawn
public class Zombie : MonoBehaviour
{
    public bool isVolatile;
    public bool dead;

    float hp;
    float damage;
    float attackCd;
    float velY;
    float animT;
    float flash;
    float fallT;
    float wanderTimer;
    bool aggro;
    float sideSign;
    Vector3 wanderDir;
    Vector3 knock;

    CharacterController cc;
    Transform visual, armL, armR;
    Renderer[] rends;
    Color[] baseColors;

    public static Zombie Create(Vector3 pos, bool vol)
    {
        GameObject go = new GameObject(vol ? "Volatile" : "Zombie");
        go.transform.position = pos;
        go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);

        CharacterController c = go.AddComponent<CharacterController>();
        c.height = 1.8f;
        c.radius = 0.38f;
        c.center = new Vector3(0f, 0.9f, 0f);
        c.stepOffset = 0.3f;

        Zombie z = go.AddComponent<Zombie>();
        z.Build(vol, c);
        return z;
    }

    void Build(bool vol, CharacterController controller)
    {
        cc = controller;
        isVolatile = vol;
        hp = vol ? 140f : 90f;
        damage = vol ? 22f : 12f;
        sideSign = Random.value < 0.5f ? 1f : -1f;
        wanderTimer = Random.Range(0f, 3f);

        visual = new GameObject("Visual").transform;
        visual.SetParent(transform, false);

        float v = Random.Range(-0.06f, 0.06f);
        Color skin = vol ? new Color(0.55f + v, 0.6f + v, 0.68f + v) : new Color(0.38f + v, 0.52f + v, 0.3f + v);
        Color[] shirts =
        {
            new Color(0.35f, 0.15f, 0.15f), new Color(0.2f, 0.25f, 0.38f),
            new Color(0.3f, 0.3f, 0.28f), new Color(0.15f, 0.3f, 0.18f)
        };
        Color shirt = vol ? new Color(0.12f, 0.12f, 0.14f) : shirts[Random.Range(0, shirts.Length)];
        Color pants = new Color(0.12f, 0.13f, 0.18f);
        Color eyes = vol ? new Color(1f, 0.55f, 0.1f) : new Color(1f, 0.1f, 0.1f);

        // body
        Util.Prim(PrimitiveType.Cube, "Torso", visual, new Vector3(0f, 1.15f, 0f), new Vector3(0.6f, 0.8f, 0.35f), shirt, false);
        Util.Prim(PrimitiveType.Sphere, "Head", visual, new Vector3(0f, 1.72f, 0.02f), new Vector3(0.34f, 0.38f, 0.34f), skin, false);
        Util.Prim(PrimitiveType.Cube, "EyeL", visual, new Vector3(-0.08f, 1.76f, 0.17f), new Vector3(0.06f, 0.05f, 0.04f), eyes, false);
        Util.Prim(PrimitiveType.Cube, "EyeR", visual, new Vector3(0.08f, 1.76f, 0.17f), new Vector3(0.06f, 0.05f, 0.04f), eyes, false);
        Util.Prim(PrimitiveType.Cube, "LegL", visual, new Vector3(-0.14f, 0.4f, 0f), new Vector3(0.22f, 0.8f, 0.24f), pants, false);
        Util.Prim(PrimitiveType.Cube, "LegR", visual, new Vector3(0.14f, 0.4f, 0f), new Vector3(0.22f, 0.8f, 0.24f), pants, false);

        // arms stretched forward
        armL = new GameObject("ArmL").transform;
        armL.SetParent(visual, false);
        armL.localPosition = new Vector3(-0.38f, 1.5f, 0f);
        Util.Prim(PrimitiveType.Cube, "Arm", armL, new Vector3(0f, 0f, 0.3f), new Vector3(0.13f, 0.13f, 0.6f), skin, false);

        armR = new GameObject("ArmR").transform;
        armR.SetParent(visual, false);
        armR.localPosition = new Vector3(0.38f, 1.5f, 0f);
        Util.Prim(PrimitiveType.Cube, "Arm", armR, new Vector3(0f, 0f, 0.3f), new Vector3(0.13f, 0.13f, 0.6f), skin, false);

        rends = GetComponentsInChildren<Renderer>();
        baseColors = new Color[rends.Length];
        for (int i = 0; i < rends.Length; i++)
            baseColors[i] = rends[i].material.color;
    }

    void Update()
    {
        GameManager gm = GameManager.Instance;
        if (gm == null || gm.player == null) return;
        float dt = Time.deltaTime;

        UpdateFlash(dt);

        if (dead)
        {
            fallT += dt;
            float k = Mathf.Clamp01(fallT * 2.5f);
            visual.localRotation = Quaternion.Euler(Mathf.Lerp(0f, -88f, k), 0f, 0f);
            if (fallT > 6f) Destroy(gameObject);
            return;
        }

        // volatiles burn in daylight
        if (isVolatile && !gm.IsNight)
            TakeDamage(dt * 22f, Vector3.zero, false);
        if (dead) return;

        Player player = gm.player;
        Vector3 to = player.transform.position - transform.position;
        float dy = Mathf.Abs(to.y);
        to.y = 0f;
        float dist = to.magnitude;

        if (dist > 100f)   // too far away, remove
        {
            Destroy(gameObject);
            return;
        }

        float detect = isVolatile ? 90f : (gm.IsNight ? 40f : 20f);
        if (aggro) detect = Mathf.Max(detect, 40f);
        bool chase = !gm.gameOver && dist < detect;

        Vector3 dir = Vector3.zero;
        float speed = 0f;

        if (chase)
        {
            if (dist > 1.4f)
            {
                dir = Avoid(to.normalized);
                speed = isVolatile ? 7.2f : (gm.IsNight ? 3.4f : 2.2f);
            }
            Face(to, dt);
        }
        else
        {
            wanderTimer -= dt;
            if (wanderTimer <= 0f)
            {
                wanderTimer = Random.Range(2f, 5f);
                Vector2 r = Random.insideUnitCircle;
                wanderDir = Random.value < 0.4f ? Vector3.zero : new Vector3(r.x, 0f, r.y).normalized;
            }
            dir = wanderDir;
            speed = 0.9f;
            if (dir.sqrMagnitude > 0.01f) Face(dir, dt);
        }

        // gravity + knockback
        if (cc.isGrounded && velY < 0f) velY = -1f;
        velY -= 20f * dt;
        knock = Vector3.Lerp(knock, Vector3.zero, 8f * dt);
        cc.Move((dir * speed + knock + Vector3.up * velY) * dt);

        // attack
        attackCd -= dt;
        if (chase && dist < 1.9f && dy < 1.8f && attackCd <= 0f)
        {
            attackCd = isVolatile ? 0.9f : 1.3f;
            animT = -1f;   // lunge animation
            player.TakeDamage(damage);
        }

        // simple animation
        float rate = isVolatile ? 14f : 6f;
        float sway = Mathf.Sin(Time.time * rate + GetInstanceID());
        float lunge = animT < 0f ? Mathf.Clamp01(-animT) : 0f;
        if (animT < 0f) animT += dt * 3f; else animT = 0f;
        float armAngle = -80f + sway * 10f + lunge * 25f;
        armL.localRotation = Quaternion.Euler(armAngle, 0f, 0f);
        armR.localRotation = Quaternion.Euler(armAngle + 5f, 0f, 0f);
        visual.localRotation = Quaternion.Euler(0f, 0f, speed > 0.1f ? sway * 4f : 0f);
    }

    void Face(Vector3 v, float dt)
    {
        v.y = 0f;
        if (v.sqrMagnitude < 0.0001f) return;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(v.normalized), 6f * dt);
    }

    // sidestep obstacles (cars, crates, buildings)
    Vector3 Avoid(Vector3 dir)
    {
        Vector3 origin = transform.position + Vector3.up * 0.8f;
        RaycastHit hit;
        if (Physics.SphereCast(origin, 0.3f, dir, out hit, 1.8f))
        {
            bool other = hit.collider.GetComponentInParent<Zombie>() != null ||
                         hit.collider.GetComponentInParent<Player>() != null;
            if (!other)
            {
                Vector3 side = Vector3.Cross(Vector3.up, dir) * sideSign;
                return (dir * 0.2f + side).normalized;
            }
        }
        return dir;
    }

    void UpdateFlash(float dt)
    {
        if (flash <= 0f) return;
        flash -= dt;
        float k = Mathf.Clamp01(flash / 0.15f);
        for (int i = 0; i < rends.Length; i++)
            rends[i].material.color = Color.Lerp(baseColors[i], Color.white, k);
    }

    public void TakeDamage(float d, Vector3 knockDir, bool counts)
    {
        if (dead) return;
        hp -= d;
        flash = 0.15f;
        if (counts)
        {
            aggro = true;
            if (knockDir.sqrMagnitude > 0.001f)
            {
                knockDir.y = 0f;
                knock = knockDir.normalized * 6f;
            }
        }
        if (hp <= 0f) Die(counts);
    }

    void Die(bool counts)
    {
        dead = true;
        cc.enabled = false;
        if (counts)
        {
            GameManager.Instance.kills++;
            if (Random.value < (isVolatile ? 0.6f : 0.2f))
                Pickup.Spawn(transform.position);
        }
    }
}
