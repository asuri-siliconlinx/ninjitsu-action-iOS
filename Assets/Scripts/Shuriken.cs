using UnityEngine;

public class Shuriken : MonoBehaviour
{
    public Vector3 velocity;
    public float damage = 12f;
    public float life = 3f;
    Transform spin;

    void Start() { spin = transform.GetChild(0); }

    void Update()
    {
        life -= Time.deltaTime;
        if (life <= 0) { Destroy(gameObject); return; }
        Vector3 step = velocity * Time.deltaTime;
        if (Physics.SphereCast(transform.position, 0.12f, velocity.normalized, out var hit, step.magnitude, ~0, QueryTriggerInteraction.Ignore))
        {
            var p = hit.collider.GetComponentInParent<Player>();
            if (p) p.TakeHit(damage, transform.position - velocity);
            if (!hit.collider.GetComponentInParent<Ninja>()) { Fx.Sparks(hit.point, 6); Destroy(gameObject); return; }
        }
        transform.position += step;
        spin.Rotate(0, 1400f * Time.deltaTime, 0, Space.Self);
    }
}
