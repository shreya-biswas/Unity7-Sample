using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    public Transform target;
    [SerializeField] float smoothTime = 0.2f;
    [SerializeField] Vector2 offset = new Vector2(0f, 1.5f);

    Vector3 velocity;

    void LateUpdate()
    {
        if (target == null) return;
        var goal = new Vector3(target.position.x + offset.x, target.position.y + offset.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, goal, ref velocity, smoothTime);
    }
}
