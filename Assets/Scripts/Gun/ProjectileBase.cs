using UnityEngine;

// O tiro: anda sempre para frente, da dano no que acertar e some
public class ProjectileBase : MonoBehaviour
{
    public float timeToDestroy = 2f;
    public float speed = 50f;
    public float damageAmount = 1f;

    private void Awake()
    {
        Destroy(gameObject, timeToDestroy);
    }

    private void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        var damageable = collision.transform.GetComponent<IDamageable>();
        if (damageable != null) damageable.Damage(damageAmount);

        Destroy(gameObject);
    }
}
