using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Joystick : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform knob;
    public float radius = 110f;
    public Vector2 Value { get; private set; }
    public void SetValue(Vector2 v) { Value = v; }
    RectTransform rt;
    void Awake() { rt = (RectTransform)transform; }
    public void OnPointerDown(PointerEventData e) { OnDrag(e); }
    public void OnDrag(PointerEventData e)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rt, e.position, e.pressEventCamera, out var p);
        p = Vector2.ClampMagnitude(p, radius);
        knob.anchoredPosition = p;
        Value = p / radius;
    }
    public void OnPointerUp(PointerEventData e) { Value = Vector2.zero; knob.anchoredPosition = Vector2.zero; }
}

public class LookPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public Vector2 Delta { get; private set; }
    Vector2 accum;
    public void OnPointerDown(PointerEventData e) { }
    public void OnDrag(PointerEventData e) { accum += e.delta; }
    public void OnPointerUp(PointerEventData e) { }
    void LateUpdate() { Delta = accum; accum = Vector2.zero; }
}

public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    public bool Pressed { get; private set; }
    bool down;
    public Image fill;
    public Image icon;
    public void OnPointerDown(PointerEventData e) { Pressed = true; down = true; transform.localScale = Vector3.one * 0.92f; }
    public void OnPointerUp(PointerEventData e) { down = false; transform.localScale = Vector3.one; }
    void LateUpdate() { Pressed = false; }
    public bool Held => down;
    public void SetCooldown(float f) { if (fill) fill.fillAmount = f; }
}
