using System.Collections.Generic;
using UnityEngine;

// O tiro: anda sempre para frente, da dano em quem tiver uma das tags e some
public class ProjectileBase : MonoBehaviour
{
    public float timeToDestroy = 2f;
    public float speed = 50f;
    public float damageAmount = 1f;

    // Tags que este tiro pode acertar
    public List<string> tagsToHit;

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
        foreach (var t in tagsToHit)
        {
            if (collision.transform.tag == t)
            {
                var damageable = collision.transform.GetComponent<IDamageable>();

                if (damageable != null)
                {
                    // Direcao do impacto, sem mexer na altura
                    Vector3 dir = collision.transform.position - transform.position;
                    dir.y = 0;
                    dir = dir.normalized;

                    damageable.Damage(damageAmount, dir);
                }

                break;
            }
        }

        Destroy(gameObject);
    }
}
