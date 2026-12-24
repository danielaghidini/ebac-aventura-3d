using System.Collections;
using UnityEngine;

// Arma com limite de tiros: quando as balas acabam, precisa recarregar
public class GunShootLimit : GunBase
{
    public int maxShoot = 5;
    public float timeToRecharge = 1f;

    private int _currentShoots = 0;
    private bool _recharging = false;

    protected override IEnumerator ShootCoroutine()
    {
        // Nao atira enquanto estiver recarregando
        if (_recharging) yield break;

        while (_currentShoots < maxShoot)
        {
            Shoot();
            _currentShoots++;

            if (_currentShoots >= maxShoot)
            {
                StartRecharge();
                yield break;
            }

            yield return new WaitForSeconds(timeBetweenShoot);
        }
    }

    private void StartRecharge()
    {
        _recharging = true;
        StartCoroutine(RechargeCoroutine());
    }

    private IEnumerator RechargeCoroutine()
    {
        yield return new WaitForSeconds(timeToRecharge);
        _currentShoots = 0;
        _recharging = false;
    }
}
