using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    [Header("Camera Reference")]
    [SerializeField] private Transform cameraTransform;

    [Header("Cloud Speed")]
    [SerializeField] private float baseSpeed = 0.05f;
    [SerializeField] private float leftSpeedMultiplier = 1.5f;
    [SerializeField] private float rightSpeedMultiplier = 0.4f;

    [Header("Loop")]
    [SerializeField] private float leftLimit = -20f;
    [SerializeField] private float rightLimit = 20f;

    private Vector3 lastCameraPosition;

    void Start()
    {
        if (cameraTransform != null)
            lastCameraPosition = cameraTransform.position;
    }

    void Update()
    {
        if (cameraTransform == null) return;

        float cameraMovement =
            cameraTransform.position.x - lastCameraPosition.x;

        float cameraSpeed = Mathf.Abs(cameraMovement)
            / Time.deltaTime;

        lastCameraPosition = cameraTransform.position;

        float multiplier = 0f;

        if (cameraMovement < 0)
        {
            multiplier = leftSpeedMultiplier;
        }
        else if (cameraMovement > 0)
        {
            multiplier = rightSpeedMultiplier;
        }

        float cloudSpeed = baseSpeed +
            (cameraSpeed * multiplier);

        transform.localPosition +=
            Vector3.left * cloudSpeed * Time.deltaTime;

        if (transform.localPosition.x <= leftLimit)
        {
            Vector3 pos = transform.localPosition;
            pos.x = rightLimit;
            transform.localPosition = pos;
        }
    }
}
