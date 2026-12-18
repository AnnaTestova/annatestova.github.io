using UnityEngine;
using TMPro;

public class SpeedDisplay : MonoBehaviour
{
    [Header("Display References")]
    public TMP_Text currentSpeedText;
    public RectTransform speedTicks;
    public RectTransform speedNumbers;

    [Header("Speed Settings")]
    public float currentSpeed = 0f;
    public float speedChangeRate = 20f;

    private Vector2 initialTicksPosition;
    private Vector2 initialNumbersPosition;

    void Start()
    {
        initialTicksPosition = speedTicks.anchoredPosition;
        initialNumbersPosition = speedNumbers.anchoredPosition;

        currentSpeedText.text = currentSpeed.ToString("F0");
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.RightArrow))
        {
            currentSpeed += speedChangeRate * Time.deltaTime;
        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            currentSpeed -= speedChangeRate * Time.deltaTime;
        }

        currentSpeed = Mathf.Clamp(currentSpeed, 0f, 2200f);

        currentSpeedText.text = currentSpeed.ToString("F0");

        float tapeOffset = currentSpeed * (90f / 440f);

        speedTicks.anchoredPosition =
            initialTicksPosition - new Vector2(0f, tapeOffset);

        speedNumbers.anchoredPosition =
            initialNumbersPosition - new Vector2(0f, tapeOffset);
    }
}
