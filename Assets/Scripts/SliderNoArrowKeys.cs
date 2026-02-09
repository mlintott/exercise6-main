using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Slider that does not respond to arrow keys (or other axis move input).
/// Dragging and clicking the track still work normally.
/// </summary>
public class SliderNoArrowKeys : Slider
{
    public override void OnMove(AxisEventData eventData)
    {
        // Intentionally do nothing so arrow keys don't change the value.
    }
}
