using UnityEngine;

public class HeadingDisplay : MonoBehaviour
{
    [Header("Instrument")]
    public RectTransform headingPointer;

    [Header("Heading Settings")]
    public float currentHeading = 0f;
    public float turnRate = 45f;

    void Update()
    {
        if (Input.GetKey(KeyCode.A))
            currentHeading -= turnRate * Time.deltaTime;

        if (Input.GetKey(KeyCode.D))
            currentHeading += turnRate * Time.deltaTime;

        currentHeading = Mathf.Repeat(currentHeading, 360f);

        headingPointer.localRotation =
            Quaternion.Euler(0f, 0f, -currentHeading);
    }
}
