using UnityEngine;

// Habilidade de atirar: X atira, 1 e 2 trocam de arma
public class PlayerAbilityShoot : PlayerAbilityBase
{
    public GunBase gun1;
    public GunBase gun2;
    public Transform gunPosition;

    private GunBase _currentGun;

    protected override void Init()
    {
        base.Init();

        CreateGun(gun1);

        inputs.Gameplay.Shoot.performed += ctx => StartShoot();
        inputs.Gameplay.Shoot.canceled += ctx => CancelShoot();
        inputs.Gameplay.Gun1.performed += ctx => CreateGun(gun1);
        inputs.Gameplay.Gun2.performed += ctx => CreateGun(gun2);
    }

    // Tira a arma atual e coloca a nova na mao do personagem
    private void CreateGun(GunBase gun)
    {
        if (_currentGun != null) Destroy(_currentGun.gameObject);

        _currentGun = Instantiate(gun, gunPosition);
        _currentGun.transform.localPosition = Vector3.zero;
        _currentGun.transform.localEulerAngles = Vector3.zero;
    }

    private void StartShoot()
    {
        _currentGun.StartShoot();
    }

    private void CancelShoot()
    {
        _currentGun.StopShoot();
    }
}
