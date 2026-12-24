using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Parte de vida separada, para usar em qualquer objeto
public class HealthBase : MonoBehaviour, IDamageable
{
    public float startLife = 10f;
    public bool destroyOnKill = false;
    public float timeToDestroy = 2f;

    // 1 = dano normal, 0.5 = metade do dano
    public float damageMultiply = 1f;

    // Mostradores da vida na tela: pode ter 1, 2, 3 ou mais
    public List<UIFillUpdater> uiFillUpdaters;

    [SerializeField] private float _currentLife;

    public float CurrentLife
    {
        get { return _currentLife; }
    }

    // Avisam quem estiver usando a vida
    public Action<HealthBase> OnDamage;
    public Action<HealthBase> OnKill;

    private void Awake()
    {
        Init();
    }

    public void Init()
    {
        ResetLife();
    }

    public void ResetLife()
    {
        _currentLife = startLife;
        UpdateUI();
    }

    // Usado para carregar a vida que estava salva
    public void SetLife(float life)
    {
        _currentLife = life;
        UpdateUI();
    }

    public void Damage(float damage)
    {
        // Ja morreu
        if (_currentLife <= 0) return;

        _currentLife -= damage * damageMultiply;
        UpdateUI();
        OnDamage?.Invoke(this);

        if (_currentLife <= 0) Kill();
    }

    public void Damage(float damage, Vector3 dir)
    {
        Damage(damage);
    }

    // Muda o dano recebido por um tempo e depois volta ao normal
    public void ChangeDamageMultiply(float damageMultiply, float duration)
    {
        StartCoroutine(ChangeDamageMultiplyCoroutine(damageMultiply, duration));
    }

    private IEnumerator ChangeDamageMultiplyCoroutine(float damageMultiply, float duration)
    {
        this.damageMultiply = damageMultiply;
        yield return new WaitForSeconds(duration);
        this.damageMultiply = 1f;
    }

    private void UpdateUI()
    {
        uiFillUpdaters.ForEach(i => i.UpdateValue(startLife, _currentLife));
    }

    private void Kill()
    {
        if (destroyOnKill) Destroy(gameObject, timeToDestroy);
        OnKill?.Invoke(this);
    }
}
