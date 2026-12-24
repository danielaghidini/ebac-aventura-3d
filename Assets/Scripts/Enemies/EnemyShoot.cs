namespace Enemy
{
    // Inimigo que atira: usa o mesmo sistema de arma do jogador
    public class EnemyShoot : EnemyBase
    {
        public GunBase gunBase;

        protected override void Init()
        {
            base.Init();
            gunBase.StartShoot();
        }

        protected override void OnKill()
        {
            base.OnKill();
            gunBase.StopShoot();
        }
    }
}
