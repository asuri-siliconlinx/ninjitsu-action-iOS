using UnityEngine;

public class DemoBot : MonoBehaviour
{
    public static bool Enabled
    {
        get
        {
            if (System.Environment.GetEnvironmentVariable("NINJA_DEMO") == "1") return true;
            foreach (var a in System.Environment.GetCommandLineArgs()) if (a == "-demo") return true;
            return System.IO.File.Exists(System.IO.Path.Combine(Application.persistentDataPath, "demo"));
        }
    }
    float think;
    void Update()
    {
        var gm = GameManager.I; if (!gm || !gm.playing) return;
        var p = gm.player; if (p.health.Dead) return;
        Ninja target = null; float best = float.MaxValue; int close = 0;
        foreach (var n in gm.ninjas)
        {
            if (n.health.Dead) continue;
            float d = Vector3.Distance(n.transform.position, p.transform.position);
            if (d < 3.5f) close++;
            if (d < best) { best = d; target = n; }
        }
        p.cam.Look(new Vector2(12f * Time.deltaTime * 10f, 0) * 0f);
        if (!target) { p.moveInput = new Vector2(0, 0.6f); return; }
        Vector3 to = target.transform.position - p.transform.position; to.y = 0;
        Vector3 camF = Vector3.ProjectOnPlane(p.cam.transform.forward, Vector3.up).normalized;
        Vector3 camR = Vector3.Cross(Vector3.up, camF);
        Vector3 dir = to.normalized;
        p.moveInput = best > 2f ? new Vector2(Vector3.Dot(dir, camR), Vector3.Dot(dir, camF)) : Vector2.zero;
        float yawTo = Mathf.DeltaAngle(p.cam.yaw, Quaternion.LookRotation(to).eulerAngles.y);
        p.cam.yaw += yawTo * Time.deltaTime * 1.5f;
        think -= Time.deltaTime;
        if (think <= 0)
        {
            think = 0.35f;
            if (close >= 3 && p.spinCooldown <= 0) p.spinPressed = true;
            else if (best < 2.8f) p.attackPressed = true;
            else if (p.health.current < 35 && Random.value < 0.2f) p.rollPressed = true;
        }
    }
}
