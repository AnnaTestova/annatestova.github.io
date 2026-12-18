using UnityEngine;

public class AltitudeDisplay : MonoBehaviour
{
    [Header("Instrument Hands")]
    public RectTransform longHand;
    public RectTransform shortHand;

    [Header("Altitude Settings")]
    public float currentAltitude = 0f;
    public float altitudeChangeRate = 100f;

    void Update()
    {
        if (Input.GetKey(KeyCode.I))
            currentAltitude += altitudeChangeRate * Time.deltaTime;

        if (Input.GetKey(KeyCode.K))
            currentAltitude -= altitudeChangeRate * Time.deltaTime;

        currentAltitude = Mathf.Clamp(currentAltitude, 0f, 20000f);

        float longAngle = (currentAltitude / 1000f) * 360f;

        float shortAngle = (currentAltitude / 10000f) * 360f;

        longHand.localRotation = Quaternion.Euler(0f, 0f, -longAngle);
        shortHand.localRotation = Quaternion.Euler(0f, 0f, -shortAngle);
    }
}
