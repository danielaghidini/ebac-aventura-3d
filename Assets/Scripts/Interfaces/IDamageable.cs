using UnityEngine;

// Tudo que pode levar dano usa esta interface
public interface IDamageable
{
    void Damage(float damage);
    void Damage(float damage, Vector3 dir);
}
