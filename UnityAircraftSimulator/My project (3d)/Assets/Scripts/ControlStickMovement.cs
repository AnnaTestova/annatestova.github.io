
using UnityEngine;

public class ControlStickMovement : MonoBehaviour
{
    public float tiltAngle = 15f;
    public float returnSpeed = 5f;

    public float throttlePercent = 0f;
    public float ThrottlePercent => throttlePercent;
    public float throttleChangeRate = 25f;

    private Quaternion neutralRotation;

    void Start()
    {
        neutralRotation = transform.localRotation;
    }

    void Update()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A))
            horizontal = -1f;

        if (Input.GetKey(KeyCode.D))
            horizontal = 1f;

        if (Input.GetKey(KeyCode.W))
            vertical = 1f;

        if (Input.GetKey(KeyCode.S))
            vertical = -1f;

        Quaternion targetRotation = neutralRotation * Quaternion.Euler(
            horizontal * tiltAngle,
            0f,
            vertical * tiltAngle
        );

        transform.localRotation = Quaternion.Lerp(
            transform.localRotation,
            targetRotation,
            Time.deltaTime * returnSpeed
        );

        if (Input.GetKey(KeyCode.UpArrow))
            throttlePercent += throttleChangeRate * Time.deltaTime;

        if (Input.GetKey(KeyCode.DownArrow))
            throttlePercent -= throttleChangeRate * Time.deltaTime;

        throttlePercent = Mathf.Clamp(throttlePercent, 0f, 100f);
    }
}
