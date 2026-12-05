using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Anim anim;
    public Health health;
    public CameraRig cam;
    public Renderer bladeRenderer;
    public float walkSpeed = 2.2f, runSpeed = 6.2f, rollSpeed = 8.5f;
    public float gravity = -22f, jumpVel = 8f;
    public Vector2 moveInput, lookInput;
    public bool attackPressed, spinPressed, rollPressed, jumpPressed;
    public float spinCooldown, spinCooldownMax = 4f;
    CharacterController cc;
    float vy;
    bool busy, rolling, airborne;
    int combo;
    float comboTimer, regenDelay;
    Coroutine action;

    static readonly string[] Combo = { "Sword_Regular_A", "Sword_Regular_B", "Sword_Regular_C" };

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        health.Damaged += (a, from) =>
        {
            cam.Shake(0.6f);
            Fx.Blood(transform.position + Vector3.up * 1.2f);
            GameManager.I.Haptic();
            regenDelay = 4f;
            if (!busy && !health.Dead) Act(HitReact());
        };
        health.Died += () => { if (action != null) StopCoroutine(action); StartCoroutine(Die()); };
    }

    public void TakeHit(float dmg, Vector3 from) { health.Hit(dmg, from); }

    public void Respawn(Vector3 pos)
    {
        StopAllCoroutines(); action = null;
        busy = rolling = airborne = false; vy = 0; combo = 0; spinCooldown = 0; regenDelay = 0;
        health.invulnerable = false; health.ResetFull();
        Time.timeScale = 1f;
        cc.enabled = false; transform.position = pos; cc.enabled = true;
        anim.Locomotion(0, 0.05f);
        anim.animator.Play("Locomotion", 0, 0);
    }

    void Update()
    {
        if (health.Dead) { ApplyGravity(Vector3.zero); return; }
        cam.Look(lookInput);
        comboTimer -= Time.deltaTime;
        if (comboTimer <= 0) combo = 0;
        spinCooldown = Mathf.Max(0, spinCooldown - Time.deltaTime);
        regenDelay -= Time.deltaTime;
        if (regenDelay <= 0) health.Heal(3f * Time.deltaTime);

        Vector3 camF = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
        Vector3 camR = Vector3.Cross(Vector3.up, camF);
        Vector3 move = camF * moveInput.y + camR * moveInput.x;
        float mag = Mathf.Clamp01(move.magnitude);

        if (!busy)
        {
            if (attackPressed) { Act(Attack()); }
            else if (spinPressed && spinCooldown <= 0) { Act(Spin()); }
            else if (rollPressed) { Act(Roll(mag > 0.1f ? move.normalized : transform.forward)); }
            else if (jumpPressed && cc.isGrounded) { vy = jumpVel; airborne = true; anim.Play("NinjaJump_Start", 0.08f); }
        }

        if (!busy)
        {
            Vector3 vel = move.normalized * Mathf.Lerp(0, mag > 0.6f ? runSpeed : walkSpeed * 1.6f, mag);
            if (mag > 0.05f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), Time.deltaTime * 12f);
            ApplyGravity(vel);
            if (airborne)
            {
                if (cc.isGrounded && vy <= 0) { airborne = false; anim.Play("NinjaJump_Land", 0.05f); StartCoroutine(Lock(0.15f)); }
                else if (anim.Current != "NinjaJump_Idle_Loop" && vy < 2f) anim.Play("NinjaJump_Idle_Loop", 0.2f);
            }
            else anim.Locomotion(mag < 0.05f ? 0f : mag > 0.6f ? Mathf.Lerp(0.66f, 1f, (mag - 0.6f) / 0.4f) : mag * 0.55f);
        }
        attackPressed = spinPressed = rollPressed = jumpPressed = false;
    }

    void ApplyGravity(Vector3 horizontal)
    {
        if (cc.isGrounded && vy < 0) vy = -2f;
        vy += gravity * Time.deltaTime;
        cc.Move((horizontal + Vector3.up * vy) * Time.deltaTime);
    }

    void Act(IEnumerator r) { if (action != null) StopCoroutine(action); action = StartCoroutine(Wrap(r)); }
    IEnumerator Wrap(IEnumerator r) { busy = true; yield return r; busy = false; action = null; }
    IEnumerator Lock(float t) { busy = true; float e = 0; while (e < t) { e += Time.deltaTime; ApplyGravity(Vector3.zero); yield return null; } busy = false; }

    Ninja AutoTarget(float range)
    {
        Ninja best = null; float bestScore = float.MaxValue;
        foreach (var n in GameManager.I.ninjas)
        {
            if (n.health.Dead) continue;
            Vector3 d = n.transform.position - transform.position; d.y = 0;
            float dist = d.magnitude;
            if (dist > range) continue;
            float score = dist + Vector3.Angle(transform.forward, d) * 0.03f;
            if (score < bestScore) { bestScore = score; best = n; }
        }
        return best;
    }

    IEnumerator Attack()
    {
        string clip = Combo[combo];
        combo = (combo + 1) % Combo.Length; comboTimer = 1.1f;
        var t = AutoTarget(6f);
        float speed = 1.35f;
        anim.Play(clip, 0.06f, speed);
        float len = anim.Length(clip) / speed;
        float hitAt = len * 0.38f, end = len * 0.72f, e = 0; bool hit = false;
        while (e < end)
        {
            e += Time.deltaTime;
            if (t && !t.health.Dead)
            {
                Vector3 d = t.transform.position - transform.position; d.y = 0;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(d), Time.deltaTime * 18f);
                float lunge = d.magnitude > 1.6f && e < hitAt ? 7f : 0f;
                ApplyGravity(transform.forward * lunge);
            }
            else ApplyGravity(transform.forward * (e < hitAt ? 1.5f : 0));
            if (!hit && e >= hitAt) { hit = true; DealDamage(2.4f, 100f, 34f, combo == 0 ? 2f : 1f); }
            yield return null;
        }
    }

    IEnumerator Spin()
    {
        spinCooldown = spinCooldownMax;
        float speed = 1.5f;
        anim.Play("Sword_Heavy_Combo", 0.06f, speed);
        float len = Mathf.Min(anim.Length("Sword_Heavy_Combo") / speed, 1.6f), e = 0; int hits = 0;
        bladeRenderer.material.EnableKeyword("_EMISSION");
        bladeRenderer.material.SetColor("_EmissionColor", new Color(0.4f, 0.8f, 2.5f));
        while (e < len)
        {
            e += Time.deltaTime;
            ApplyGravity(transform.forward * 2f);
            if (hits < 3 && e > len * (0.25f + hits * 0.25f)) { hits++; DealDamage(3.2f, 360f, 30f, 2.5f); cam.Shake(0.4f); }
            yield return null;
        }
        bladeRenderer.material.SetColor("_EmissionColor", Color.black);
    }

    IEnumerator Roll(Vector3 dir)
    {
        transform.rotation = Quaternion.LookRotation(dir);
        health.invulnerable = true;
        anim.Play("Roll", 0.05f, 1.3f);
        float len = anim.Length("Roll") / 1.3f, e = 0;
        while (e < len * 0.85f) { e += Time.deltaTime; ApplyGravity(dir * rollSpeed * Mathf.Lerp(1f, 0.4f, e / len)); yield return null; }
        health.invulnerable = false;
    }

    IEnumerator HitReact()
    {
        anim.Play("Hit_Chest", 0.05f, 1.4f);
        float e = 0; while (e < 0.4f) { e += Time.deltaTime; ApplyGravity(-transform.forward * 1.5f); yield return null; }
    }

    IEnumerator Die()
    {
        busy = true;
        anim.Play("Death01", 0.1f);
        yield return new WaitForSeconds(2.2f);
        GameManager.I.GameOver();
    }

    void DealDamage(float range, float arc, float dmg, float knock)
    {
        bool any = false;
        foreach (var n in GameManager.I.ninjas.ToArray())
        {
            if (n.health.Dead) continue;
            Vector3 d = n.transform.position - transform.position; d.y = 0;
            if (d.magnitude > range + n.radius) continue;
            if (Vector3.Angle(transform.forward, d) > arc * 0.5f) continue;
            n.TakeHit(dmg, transform.position, knock);
            any = true;
        }
        if (any) { cam.Shake(0.35f); GameManager.I.Haptic(); StartCoroutine(HitStop()); }
    }

    IEnumerator HitStop() { Time.timeScale = 0.05f; yield return new WaitForSecondsRealtime(0.05f); Time.timeScale = 1f; }
}
