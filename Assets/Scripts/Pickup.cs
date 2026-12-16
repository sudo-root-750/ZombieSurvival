using UnityEngine;

// A medkit dropped by zombies. Walk over it to heal.
public class Pickup : MonoBehaviour
{
    public static void Spawn(Vector3 pos)
    {
        GameObject root = new GameObject("Medkit");
        root.transform.position = new Vector3(pos.x, 0.5f, pos.z);

        Util.Prim(PrimitiveType.Cube, "Box", root.transform, Vector3.zero, new Vector3(0.5f, 0.35f, 0.35f), Color.white, false);
        Util.Prim(PrimitiveType.Cube, "CrossA", root.transform, new Vector3(0, 0.19f, 0), new Vector3(0.3f, 0.03f, 0.1f), Color.red, false);
        Util.Prim(PrimitiveType.Cube, "CrossB", root.transform, new Vector3(0, 0.19f, 0), new Vector3(0.1f, 0.03f, 0.3f), Color.red, false);

        Light glow = root.AddComponent<Light>();
        glow.type = LightType.Point;
        glow.color = new Color(0.3f, 1f, 0.4f);
        glow.range = 5f;
        glow.intensity = 1.3f;
        glow.shadows = LightShadows.None;

        root.AddComponent<Pickup>();
        Destroy(root, 90f);
    }

    void Update()
    {
        transform.Rotate(0f, 90f * Time.deltaTime, 0f);

        GameManager gm = GameManager.Instance;
        if (gm == null || gm.player == null) return;

        Vector3 d = gm.player.transform.position - transform.position;
        d.y = 0f;
        if (d.magnitude < 1.5f && gm.player.health < 100f)
        {
            gm.player.Heal(35f);
            Destroy(gameObject);
        }
    }
}
