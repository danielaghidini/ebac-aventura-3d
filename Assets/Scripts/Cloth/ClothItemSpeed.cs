namespace Cloth
{
    // Roupa que deixa o jogador mais rapido por um tempo
    public class ClothItemSpeed : ClothItemBase
    {
        public float targetSpeed = 20f;

        public override void Collect()
        {
            base.Collect();
            Player.Instance.ChangeSpeed(targetSpeed, duration);
        }
    }
}
