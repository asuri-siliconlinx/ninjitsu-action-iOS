using UnityEngine;

public class KatanaMount : MonoBehaviour
{
    public Material bladeMat, wrap, guard;
    void Awake()
    {
        Katana.Build(transform, bladeMat, wrap, guard, Color.red, out var blade);
        var p = GetComponentInParent<Player>(); if (p) p.bladeRenderer = blade;
        var n = GetComponentInParent<Ninja>(); if (n) n.bladeRenderer = blade;
    }
}
