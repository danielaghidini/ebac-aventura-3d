using System;
using System.Collections.Generic;
using UnityEngine;

// Parte de vida separada, para usar em qualquer objeto
public class HealthBase : MonoBehaviour, IDamageable
{
    public float startLife = 10f;
    public bool destroyOnKill = false;
    public float timeToDestroy = 2f;

    // Mostradores da vida na tela: pode ter 1, 2, 3 ou mais
    public List<UIFillUpdater> uiFillUpdaters;

    [SerializeField] private float _currentLife;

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

    public void Damage(float damage)
    {
        // Ja morreu
        if (_currentLife <= 0) return;

        _currentLife -= damage;
        UpdateUI();
        OnDamage?.Invoke(this);

        if (_currentLife <= 0) Kill();
    }

    public void Damage(float damage, Vector3 dir)
    {
        Damage(damage);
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
