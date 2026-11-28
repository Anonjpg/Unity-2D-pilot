
using UnityEngine;

public class BackgroundController : MonoBehaviour
{
    private float startPos;
    private float startCameraPos;

    public GameObject cam;
    public float parallaxEffect;

    public bool parallaxActive = true;

    void Start()
    {
        startPos = transform.position.x;
        startCameraPos = cam.transform.position.x;
    }

    void FixedUpdate()
    {
        if (!parallaxActive)
            return;

        float distance =
            (cam.transform.position.x - startCameraPos) * parallaxEffect;

        transform.position = new Vector3(startPos + distance, transform.position.y, transform.position.z);
    }
}

