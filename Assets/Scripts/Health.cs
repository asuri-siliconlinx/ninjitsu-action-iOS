using System;
using UnityEngine;

public class Health : MonoBehaviour
{
    public float max = 100f;
    public float current;
    public bool invulnerable;
    public bool Dead => current <= 0f;
    public event Action<float, Vector3> Damaged;
    public event Action Died;

    void Awake() { current = max; }

    public bool Hit(float amount, Vector3 from)
    {
        if (Dead || invulnerable) return false;
        current = Mathf.Max(0f, current - amount);
        Damaged?.Invoke(amount, from);
        if (Dead) Died?.Invoke();
        return true;
    }

    public void Heal(float amount) { if (!Dead) current = Mathf.Min(max, current + amount); }
    public void ResetFull() { current = max; }
}
