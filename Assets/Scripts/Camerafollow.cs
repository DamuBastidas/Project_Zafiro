using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;      // Drag your player here
    public Vector3 offset = new Vector3(0, 2, -10); // X, Y offset and Z depth
    public float smoothTime = 0.3f; // Lower = faster, Higher = smoother/slower

    private Vector3 velocity = Vector3.zero;

    void LateUpdate()
    {
        // Calculate desired position based on player position + offset
        Vector3 desiredPosition = target.position + offset;
        
        // Smoothly move camera to desired position
        transform.position = Vector3.SmoothDamp(transform.position, desiredPosition, ref velocity, smoothTime);
    }
}
