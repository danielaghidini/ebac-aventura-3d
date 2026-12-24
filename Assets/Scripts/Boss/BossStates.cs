using Ebac.StateMachine;

namespace Boss
{
    // Base dos estados do chefao: guarda quem e o chefao
    public class BossStateBase : StateBase
    {
        protected BossBase boss;

        public override void OnStateEnter(object o = null)
        {
            base.OnStateEnter(o);
            boss = (BossBase)o;
        }
    }

    // Aparece crescendo
    public class BossStateInit : BossStateBase
    {
        public override void OnStateEnter(object o = null)
        {
            base.OnStateEnter(o);
            boss.StartInitAnimation();
        }
    }

    // Anda ate um ponto e, quando chega, ataca
    public class BossStateWalk : BossStateBase
    {
        public override void OnStateEnter(object o = null)
        {
            base.OnStateEnter(o);
            boss.GoToRandomPoint(OnArrive);
        }

        private void OnArrive()
        {
            boss.SwitchState(BossAction.ATTACK);
        }

        public override void OnStateExit()
        {
            base.OnStateExit();
            boss.StopAllCoroutines();
        }
    }

    // Ataca algumas vezes e, quando termina, volta a andar
    public class BossStateAttack : BossStateBase
    {
        public override void OnStateEnter(object o = null)
        {
            base.OnStateEnter(o);
            boss.StartAttack(EndAttacks);
        }

        private void EndAttacks()
        {
            boss.SwitchState(BossAction.WALK);
        }

        public override void OnStateExit()
        {
            base.OnStateExit();
            boss.StopAllCoroutines();
        }
    }

    public class BossStateDeath : BossStateBase
    {
        public override void OnStateEnter(object o = null)
        {
            base.OnStateEnter(o);
            boss.StartDeathAnimation();
        }
    }
}
