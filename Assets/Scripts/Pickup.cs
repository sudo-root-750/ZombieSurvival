using UnityEngine;

public enum PickupKind { Medkit, PistolAmmo, Shells, Weapon }

// Items lying on the ground. Walk over them to add them to the inventory.
public class Pickup : MonoBehaviour
{
    public PickupKind kind;
    public int amount;
    public WeaponType weapon;

    // life = seconds before it disappears (0 = never)
    public static void Spawn(Vector3 pos, PickupKind kind, int amount, WeaponType weapon, float life)
    {
        GameObject root = new GameObject(kind.ToString());
        root.transform.position = pos;
        Color glow = new Color(0.3f, 1f, 0.4f);

        switch (kind)
        {
            case PickupKind.Medkit:
                Util.Prim(PrimitiveType.Cube, "Box", root.transform, Vector3.zero, new Vector3(0.5f, 0.35f, 0.35f), Color.white, false);
                Util.Prim(PrimitiveType.Cube, "CrossA", root.transform, new Vector3(0, 0.19f, 0), new Vector3(0.3f, 0.03f, 0.1f), Color.red, false);
                Util.Prim(PrimitiveType.Cube, "CrossB", root.transform, new Vector3(0, 0.19f, 0), new Vector3(0.1f, 0.03f, 0.3f), Color.red, false);
                break;

            case PickupKind.PistolAmmo:
                glow = new Color(1f, 0.85f, 0.3f);
                Util.Prim(PrimitiveType.Cube, "Box", root.transform, Vector3.zero, new Vector3(0.35f, 0.18f, 0.25f), new Color(0.75f, 0.6f, 0.2f), false);
                Util.Prim(PrimitiveType.Cube, "Label", root.transform, new Vector3(0, 0.1f, 0), new Vector3(0.2f, 0.02f, 0.15f), new Color(0.15f, 0.15f, 0.15f), false);
                break;

            case PickupKind.Shells:
                glow = new Color(1f, 0.5f, 0.3f);
                Util.Prim(PrimitiveType.Cube, "Box", root.transform, Vector3.zero, new Vector3(0.38f, 0.2f, 0.26f), new Color(0.6f, 0.15f, 0.12f), false);
                Util.Prim(PrimitiveType.Cylinder, "Shell", root.transform, new Vector3(-0.08f, 0.14f, 0f), new Vector3(0.08f, 0.06f, 0.08f), new Color(0.85f, 0.7f, 0.3f), false);
                Util.Prim(PrimitiveType.Cylinder, "Shell", root.transform, new Vector3(0.08f, 0.14f, 0f), new Vector3(0.08f, 0.06f, 0.08f), new Color(0.85f, 0.7f, 0.3f), false);
                break;

            default:   // a weapon
                glow = new Color(0.4f, 0.8f, 1f);
                Util.Prim(PrimitiveType.Cube, "Weapon", root.transform, Vector3.zero, new Vector3(0.12f, 0.1f, 0.8f), new Color(0.2f, 0.2f, 0.22f), false);
                Util.Prim(PrimitiveType.Cube, "WeaponGrip", root.transform, new Vector3(0f, -0.08f, -0.22f), new Vector3(0.1f, 0.18f, 0.12f), new Color(0.35f, 0.22f, 0.1f), false);
                break;
        }

        Light l = root.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = glow;
        l.range = 5f;
        l.intensity = 1.3f;
        l.shadows = LightShadows.None;

        Pickup p = root.AddComponent<Pickup>();
        p.kind = kind;
        p.amount = amount;
        p.weapon = weapon;
        if (life > 0f) Destroy(root, life);
    }

    // what a zombie leaves behind (sometimes)
    public static void Drop(Vector3 pos, bool isVolatile)
    {
        Vector3 p = new Vector3(pos.x, 0.5f, pos.z);
        float r = Random.value;
        float medkit = isVolatile ? 0.35f : 0.12f;
        float pistol = medkit + (isVolatile ? 0.2f : 0.12f);
        float shells = pistol + (isVolatile ? 0.12f : 0.07f);

        if (r < medkit) Spawn(p, PickupKind.Medkit, 1, WeaponType.Bat, 90f);
        else if (r < pistol) Spawn(p, PickupKind.PistolAmmo, Random.Range(5, 10), WeaponType.Bat, 90f);
        else if (r < shells) Spawn(p, PickupKind.Shells, Random.Range(2, 5), WeaponType.Bat, 90f);
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);

        GameManager gm = GameManager.Instance;
        if (gm == null || gm.player == null) return;

        Vector3 d = gm.player.transform.position - transform.position;
        float dy = Mathf.Abs(d.y - 0.5f);
        d.y = 0f;
        if (d.magnitude < 1.5f && dy < 2.5f)
        {
            string text = gm.player.Collect(kind, amount, weapon);
            gm.ShowBanner("Picked up: " + text);
            Destroy(gameObject);
        }
    }
}
