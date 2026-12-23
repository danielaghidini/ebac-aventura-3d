using UnityEngine;

// A camera acompanha o personagem para frente, sempre atras dele
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float distance = 8f;

    private void LateUpdate()
    {
        Vector3 position = transform.position;
        position.z = target.position.z - distance;
        transform.position = position;
    }
}
