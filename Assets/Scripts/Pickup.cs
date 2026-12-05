using UnityEngine;

public class Pickup : MonoBehaviour
{
    public float heal = 25f;
    float t;
    Vector3 basePos;
    void Start() { basePos = transform.position; }
    void Update()
    {
        t += Time.deltaTime;
        transform.position = basePos + Vector3.up * (Mathf.Sin(t * 3f) * 0.12f);
        transform.Rotate(0, 90f * Time.deltaTime, 0);
        var p = GameManager.I ? GameManager.I.player : null;
        if (p && !p.health.Dead && (p.transform.position - basePos).sqrMagnitude < 1.6f)
        {
            p.health.Heal(heal);
            Fx.Sparks(transform.position, 10, new Color(0.4f, 1f, 0.5f));
            Destroy(gameObject);
        }
        if (t > 30f) Destroy(gameObject);
    }
}
