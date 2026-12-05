using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Hud : MonoBehaviour
{
    public Joystick joystick;
    public LookPad lookPad;
    public HoldButton attack, spin, roll, jump;
    Image healthFill;
    Text stats, banner, titleBest, overText;
    GameObject gamePanel, titlePanel, overPanel;
    RectTransform radar;
    readonly List<Image> blips = new List<Image>();
    Font font;
    Sprite circle;
    Coroutine bannerRoutine;

    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        circle = MakeCircle();
        if (!FindAnyObjectByType<EventSystem>())
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var sc = canvasGo.GetComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1600, 740); sc.matchWidthOrHeight = 1f;
        var root = canvasGo.transform;
        var safe = Rect(root, "Safe", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        safe.gameObject.AddComponent<SafeArea>();

        gamePanel = Rect(safe, "Game", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject;
        var g = gamePanel.transform;
        var look = Rect(g, "Look", new Vector2(0.35f, 0), Vector2.one, Vector2.zero, Vector2.zero);
        look.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        lookPad = look.gameObject.AddComponent<LookPad>();

        var joyArea = Rect(g, "JoyArea", Vector2.zero, new Vector2(0.35f, 0.75f), Vector2.zero, Vector2.zero);
        joyArea.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0);
        var joyBase = Rect(joyArea, "Base", new Vector2(0, 0), new Vector2(0, 0), new Vector2(150, 150), new Vector2(240, 240));
        var bi = joyBase.gameObject.AddComponent<Image>(); bi.sprite = circle; bi.color = new Color(1, 1, 1, 0.12f);
        var knob = Rect(joyBase, "Knob", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(100, 100));
        var ki = knob.gameObject.AddComponent<Image>(); ki.sprite = circle; ki.color = new Color(1, 1, 1, 0.45f); ki.raycastTarget = false;
        joystick = joyArea.gameObject.AddComponent<Joystick>();
        joystick.knob = knob;
        var joyFollow = joyArea.gameObject.AddComponent<JoystickRelay>(); joyFollow.baseRect = joyBase; joyFollow.joystick = joystick;

        attack = Button(g, "SLASH", new Vector2(-150, 140), 170, new Color(0.75f, 0.1f, 0.1f, 0.75f));
        spin = Button(g, "SPIN", new Vector2(-330, 95), 115, new Color(0.15f, 0.35f, 0.8f, 0.75f));
        roll = Button(g, "ROLL", new Vector2(-280, 250), 105, new Color(0.2f, 0.2f, 0.2f, 0.7f));
        jump = Button(g, "JUMP", new Vector2(-120, 330), 105, new Color(0.2f, 0.2f, 0.2f, 0.7f));

        var hb = Rect(g, "HealthBg", new Vector2(0, 1), new Vector2(0, 1), new Vector2(230, -45), new Vector2(380, 26));
        hb.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.55f);
        var hf = Rect(hb, "Fill", Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-6, -6));
        healthFill = hf.gameObject.AddComponent<Image>(); healthFill.color = new Color(0.85f, 0.15f, 0.15f);
        healthFill.sprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), Vector2.one * 0.5f);
        healthFill.type = Image.Type.Filled; healthFill.fillMethod = Image.FillMethod.Horizontal;
        stats = Label(g, "", 30, TextAnchor.UpperLeft, new Vector2(0, 1), new Vector2(240, -100), new Vector2(420, 50));

        radar = Rect(g, "Radar", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-110, -110), new Vector2(180, 180));
        var ri = radar.gameObject.AddComponent<Image>(); ri.sprite = circle; ri.color = new Color(0, 0, 0, 0.45f); ri.raycastTarget = false;
        var me = Rect(radar, "Me", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(12, 12));
        var mi = me.gameObject.AddComponent<Image>(); mi.sprite = circle; mi.color = Color.white; mi.raycastTarget = false;

        banner = Label(safe, "", 84, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.68f), Vector2.zero, new Vector2(1200, 140));
        banner.color = new Color(1f, 0.92f, 0.75f, 0f);

        titlePanel = Panel(safe, "Title", new Color(0, 0, 0, 0.35f));
        Label(titlePanel.transform, "NINJA WORLD", 120, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), Vector2.zero, new Vector2(1400, 160));
        titleBest = Label(titlePanel.transform, "", 34, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.52f), Vector2.zero, new Vector2(1000, 60));
        Label(titlePanel.transform, "TAP TO BEGIN", 44, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.3f), Vector2.zero, new Vector2(1000, 80));
        titlePanel.AddComponent<Button>().onClick.AddListener(() => GameManager.I.StartGame());

        overPanel = Panel(safe, "Over", new Color(0.15f, 0, 0, 0.55f));
        Label(overPanel.transform, "DEFEATED", 110, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.66f), Vector2.zero, new Vector2(1400, 160));
        overText = Label(overPanel.transform, "", 38, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(1200, 120));
        Label(overPanel.transform, "TAP TO RETRY", 44, TextAnchor.MiddleCenter, new Vector2(0.5f, 0.3f), Vector2.zero, new Vector2(1000, 80));
        overPanel.AddComponent<Button>().onClick.AddListener(() => GameManager.I.StartGame());
    }

    public void ShowTitle(int best) { titlePanel.SetActive(true); overPanel.SetActive(false); gamePanel.SetActive(false); titleBest.text = best > 0 ? $"BEST: {best} NINJAS" : "Survive the endless ninja waves"; }
    public void ShowGame() { titlePanel.SetActive(false); overPanel.SetActive(false); gamePanel.SetActive(true); }
    public void ShowGameOver(int kills, int wave, int best) { overPanel.SetActive(true); gamePanel.SetActive(false); overText.text = $"{kills} ninjas defeated  ·  wave {wave}\nbest {best}"; }

    public void Banner(string s) { if (bannerRoutine != null) StopCoroutine(bannerRoutine); bannerRoutine = StartCoroutine(BannerRoutine(s)); }
    IEnumerator BannerRoutine(string s)
    {
        banner.text = s; float t = 0;
        while (t < 2.2f) { t += Time.unscaledDeltaTime; float a = t < 0.3f ? t / 0.3f : t > 1.6f ? (2.2f - t) / 0.6f : 1f; var c = banner.color; c.a = a; banner.color = c; yield return null; }
    }

    public void UpdateStats(float hp, int kills, int wave, Player p, List<Ninja> ninjas)
    {
        healthFill.fillAmount = Mathf.Lerp(healthFill.fillAmount, hp, Time.deltaTime * 10f);
        stats.text = $"WAVE {wave}    KILLS {kills}";
        while (blips.Count < ninjas.Count)
        {
            var b = Rect(radar, "b", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(10, 10)).gameObject.AddComponent<Image>();
            b.sprite = circle; b.raycastTarget = false; blips.Add(b);
        }
        float yaw = p.cam.transform.eulerAngles.y;
        var rot = Quaternion.Euler(0, -yaw, 0);
        for (int i = 0; i < blips.Count; i++)
        {
            if (i >= ninjas.Count || !ninjas[i]) { blips[i].enabled = false; continue; }
            Vector3 d = rot * (ninjas[i].transform.position - p.transform.position);
            Vector2 v = new Vector2(d.x, d.z) / 35f * 85f; v = Vector2.ClampMagnitude(v, 85f);
            blips[i].enabled = true;
            blips[i].rectTransform.anchoredPosition = v;
            blips[i].color = ninjas[i].kind == NinjaKind.Elite ? new Color(1f, 0.8f, 0.2f) : ninjas[i].kind == NinjaKind.Thrower ? new Color(0.8f, 0.4f, 1f) : new Color(1f, 0.25f, 0.25f);
        }
    }

    HoldButton Button(Transform parent, string label, Vector2 pos, float size, Color c)
    {
        var r = Rect(parent, label, new Vector2(1, 0), new Vector2(1, 0), pos, new Vector2(size, size));
        var img = r.gameObject.AddComponent<Image>(); img.sprite = circle; img.color = c;
        var f = Rect(r, "cd", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero).gameObject.AddComponent<Image>();
        f.sprite = circle; f.color = new Color(0, 0, 0, 0.6f); f.type = Image.Type.Filled; f.fillMethod = Image.FillMethod.Radial360; f.fillAmount = 0; f.raycastTarget = false;
        var t = Label(r, label, Mathf.RoundToInt(size * 0.2f), TextAnchor.MiddleCenter, new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(size, size)); t.raycastTarget = false;
        var hbtn = r.gameObject.AddComponent<HoldButton>(); hbtn.fill = f; return hbtn;
    }

    GameObject Panel(Transform parent, string name, Color c)
    {
        var r = Rect(parent, name, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(400, 400));
        r.gameObject.AddComponent<Image>().color = c; return r.gameObject;
    }

    Text Label(Transform parent, string s, int size, TextAnchor anchor, Vector2 anchorPos, Vector2 pos, Vector2 sizeDelta)
    {
        var r = Rect(parent, "Label", anchorPos, anchorPos, pos, sizeDelta);
        var t = r.gameObject.AddComponent<Text>(); t.font = font; t.fontSize = size; t.alignment = anchor; t.text = s; t.color = Color.white; t.fontStyle = FontStyle.Bold;
        var sh = r.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, 0.7f); sh.effectDistance = new Vector2(2, -2);
        t.raycastTarget = false; return t;
    }

    static RectTransform Rect(Transform parent, string name, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size)
    {
        var go = new GameObject(name, typeof(RectTransform));
        var r = (RectTransform)go.transform; r.SetParent(parent, false);
        r.anchorMin = aMin; r.anchorMax = aMax; r.anchoredPosition = pos; r.sizeDelta = size; return r;
    }

    static Sprite MakeCircle()
    {
        int n = 128; var tex = new Texture2D(n, n, TextureFormat.RGBA32, false);
        for (int y = 0; y < n; y++) for (int x = 0; x < n; x++)
        {
            float d = Vector2.Distance(new Vector2(x, y), new Vector2(n / 2f - 0.5f, n / 2f - 0.5f));
            tex.SetPixel(x, y, new Color(1, 1, 1, Mathf.Clamp01(n / 2f - 1 - d)));
        }
        tex.Apply();
        return Sprite.Create(tex, new Rect(0, 0, n, n), new Vector2(0.5f, 0.5f));
    }
}

public class SafeArea : MonoBehaviour
{
    void Update()
    {
        var r = (RectTransform)transform; var s = Screen.safeArea;
        r.anchorMin = new Vector2(s.xMin / Screen.width, s.yMin / Screen.height);
        r.anchorMax = new Vector2(s.xMax / Screen.width, s.yMax / Screen.height);
    }
}

public class JoystickRelay : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform baseRect;
    public Joystick joystick;
    Vector2 home;
    void Start() { home = baseRect.anchoredPosition; joystick.enabled = false; }
    public void OnPointerDown(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, e.position, e.pressEventCamera, out var p);
        var pr = (RectTransform)transform; baseRect.anchoredPosition = p + pr.rect.size * pr.pivot;
        Relay(e);
    }
    public void OnDrag(PointerEventData e) { Relay(e); }
    public void OnPointerUp(PointerEventData e) { joystick.OnPointerUp(e); baseRect.anchoredPosition = home; }
    void Relay(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(baseRect, e.position, e.pressEventCamera, out var p);
        p = Vector2.ClampMagnitude(p, joystick.radius);
        joystick.knob.anchoredPosition = p;
        joystick.SetValue(p / joystick.radius);
    }
}
