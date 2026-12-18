using UnityEngine;

public class HorizonMovement : MonoBehaviour
{
    [Header("Pitch Settings")]
    public float pitch = 0f;
    public float pitchSpeed = 20f;
    public float pitchSensitivity = 2f;

    [Header("Roll Settings")]
    public float roll = 0f;
    public float rollSpeed = 30f;

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
            pitch += pitchSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.S))
            pitch -= pitchSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.A))
            roll -= rollSpeed * Time.deltaTime;

        if (Input.GetKey(KeyCode.D))
            roll += rollSpeed * Time.deltaTime;

        pitch = Mathf.Clamp(pitch, -30f, 30f);
        roll = Mathf.Clamp(roll, -60f, 60f);

        transform.localPosition = initialPosition
            + Vector3.up * pitch * pitchSensitivity;

        transform.localRotation = initialRotation
            * Quaternion.Euler(0f, 0f, -roll);
    }
}
