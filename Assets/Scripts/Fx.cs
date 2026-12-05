using UnityEngine;

public static class Fx
{
    static Material mat;
    public static Material baseMaterial;
    static Material Mat()
    {
        if (!mat)
        {
            mat = baseMaterial ? new Material(baseMaterial) : new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
            mat.SetFloat("_Surface", 1); mat.SetFloat("_Blend", 2);
            mat.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.One);
            mat.SetInt("_ZWrite", 0);
            mat.renderQueue = 3000;
            var tex = new Texture2D(32, 32);
            for (int y = 0; y < 32; y++) for (int x = 0; x < 32; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 15.5f;
                tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(1 - d) * Mathf.Clamp01(1 - d)));
            }
            tex.Apply();
            mat.SetTexture("_BaseMap", tex);
        }
        return mat;
    }

    public static void Sparks(Vector3 pos, int count, Color? c = null) => Burst(pos, count, c ?? new Color(1f, 0.75f, 0.35f), 5f, 0.06f, 0.35f, 4f);
    public static void Blood(Vector3 pos) => Burst(pos, 14, new Color(0.55f, 0.03f, 0.03f), 3f, 0.09f, 0.5f, 9f, false);
    public static void Smoke(Vector3 pos) => Burst(pos, 20, new Color(0.15f, 0.15f, 0.17f, 0.6f), 1.2f, 0.6f, 1.3f, -0.6f, false);

    static void Burst(Vector3 pos, int count, Color color, float speed, float size, float life, float grav, bool additive = true)
    {
        var go = new GameObject("fx");
        go.transform.position = pos;
        var ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.duration = 0.1f; main.loop = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(life * 0.5f, life);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * 0.3f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(size * 0.5f, size);
        main.startColor = color;
        main.gravityModifier = grav / 9.81f;
        main.stopAction = ParticleSystemStopAction.Destroy;
        var em = ps.emission; em.rateOverTime = 0; em.SetBursts(new[] { new ParticleSystem.Burst(0, (short)count) });
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Sphere; sh.radius = 0.1f;
        var col = ps.colorOverLifetime; col.enabled = true;
        var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) });
        col.color = g;
        var r = go.GetComponent<ParticleSystemRenderer>();
        var m = Mat();
        if (!additive) { m = new Material(m); m.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); }
        r.sharedMaterial = m;
        ps.Play();
    }
}
