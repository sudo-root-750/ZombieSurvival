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
}
