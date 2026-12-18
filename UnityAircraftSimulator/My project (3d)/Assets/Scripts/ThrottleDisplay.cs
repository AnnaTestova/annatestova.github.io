using UnityEngine;
using TMPro;

public class ThrottleDisplay : MonoBehaviour
{
    public ControlStickMovement controls;
    public TMP_Text throttleText;

    void Update()
    {
        throttleText.text = "THROTTLE: " +
            controls.throttlePercent.ToString("F0") + "%";
    }
}
