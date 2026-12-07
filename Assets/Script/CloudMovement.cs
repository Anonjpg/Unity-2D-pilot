using UnityEngine;

public class CloudMovement : MonoBehaviour
{
    [Header("Camera Reference")]
    [SerializeField] private Transform cameraTransform;

    [Header("Cloud Speed")]
    [SerializeField] private float baseSpeed = 0.05f;
    [SerializeField] private float leftSpeedMultiplier = 1.5f;
    [SerializeField] private float rightSpeedMultiplier = 0.4f;

    [Header("Stability")]
    [SerializeField, Min(0f)] private float cameraMovementDeadZone = 0.01f;
    [SerializeField, Min(0f)] private float maxCameraMovementPerFrame = 1.5f;

    [Header("Loop")]
    [SerializeField] private float leftLimit = -20f;
    [SerializeField] private float rightLimit = 20f;

    private Vector3 lastCameraPosition;

    void Start()
    {
        if (cameraTransform != null)
            lastCameraPosition = cameraTransform.position;
    }

    void LateUpdate()
    {
        if (cameraTransform == null) return;

        float cameraMovement = cameraTransform.position.x - lastCameraPosition.x;
        lastCameraPosition = cameraTransform.position;

        if (Mathf.Abs(cameraMovement) < cameraMovementDeadZone)
            cameraMovement = 0f;

        cameraMovement = Mathf.Clamp(
            cameraMovement,
            -maxCameraMovementPerFrame,
            maxCameraMovementPerFrame
        );

        float multiplier = 0f;

        if (cameraMovement < 0)
        {
            multiplier = leftSpeedMultiplier;
        }
        else if (cameraMovement > 0)
        {
            multiplier = rightSpeedMultiplier;
        }

        // Use camera distance directly and cap one-frame camera jumps.
        float cloudMovement = baseSpeed * Time.deltaTime
            + Mathf.Abs(cameraMovement) * multiplier;

        Vector3 position = transform.localPosition;
        position.x -= cloudMovement;

        float loopWidth = rightLimit - leftLimit;
        if (loopWidth > 0f && position.x <= leftLimit)
        {
            float overshoot = leftLimit - position.x;
            position.x = rightLimit - Mathf.Repeat(overshoot, loopWidth);
        }

        transform.localPosition = position;
    }
}
