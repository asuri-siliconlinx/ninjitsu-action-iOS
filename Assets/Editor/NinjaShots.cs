using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class NinjaShots
{
    public static void Run()
    {
        ShaderUtil.allowAsyncCompilation = false;
        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        foreach (var n in new[] { "island_tree_01", "island_tree_02", "grass_medium_01", "fern_02", "boulder_01" })
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Generated/{n}.prefab");
            if (!p) { Debug.Log($"DIAG {n} missing"); continue; }
            var i = Object.Instantiate(p); var b = Bnd(i); Debug.Log($"DIAG {n} size={b.size} childCount={i.transform.childCount}"); Object.DestroyImmediate(i);
        }
        var pl = GameObject.Find("Player"); Debug.Log($"DIAG player size={Bnd(pl).size}");
        var t = Terrain.activeTerrain; Debug.Log($"DIAG trees={t.terrainData.treeInstanceCount} details={t.terrainData.detailPrototypes.Length}");
        var cam = Camera.main; Directory.CreateDirectory("Shots");
        Shot(cam, pl.transform.position + new Vector3(2.5f, 2.2f, -5f), pl.transform.position + Vector3.up * 1.2f, "close");
        Shot(cam, new Vector3(0, 14, -75), new Vector3(0, 6, 0), "village");
        Shot(cam, new Vector3(-60, 30, -150), new Vector3(30, 5, 0), "aerial");
        Shot(cam, new Vector3(70, 9, -95), new Vector3(100, 4, -50), "lake");
        Shot(cam, new Vector3(18, 7, 10), new Vector3(30, 4, 22), "house");
    }
    static Bounds Bnd(GameObject g) { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }
    static void Shot(Camera c, Vector3 pos, Vector3 look, string name)
    {
        c.transform.position = pos; c.transform.LookAt(look);
        var rt = new RenderTexture(1600, 740, 24, RenderTextureFormat.ARGB32); c.targetTexture = rt; c.Render();
        RenderTexture.active = rt; var tex = new Texture2D(1600, 740, TextureFormat.RGB24, false); tex.ReadPixels(new Rect(0, 0, 1600, 740), 0, 0); tex.Apply();
        File.WriteAllBytes($"Shots/{name}.png", tex.EncodeToPNG()); c.targetTexture = null; RenderTexture.active = null;
    }
}
