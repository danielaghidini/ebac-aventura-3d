using UnityEngine;

// A camera fica sempre atras do personagem e olha para ele
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 7f;
    public float height = 4f;
    public float lookHeight = 1.5f;
    public float smooth = 6f;

    private void LateUpdate()
    {
        Vector3 position = target.position - target.forward * distance + Vector3.up * height;
        transform.position = Vector3.Lerp(transform.position, position, smooth * Time.deltaTime);
        transform.LookAt(target.position + Vector3.up * lookHeight);
    }
}
