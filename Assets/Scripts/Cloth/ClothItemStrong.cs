namespace Cloth
{
    // Roupa que deixa o jogador mais forte: ele perde menos vida por um tempo
    public class ClothItemStrong : ClothItemBase
    {
        // 0.5 = so metade do dano
        public float damageMultiply = 0.5f;

        public override void Collect()
        {
            base.Collect();
            Player.Instance.healthBase.ChangeDamageMultiply(damageMultiply, duration);
        }
    }
}
