using UnityEngine;

namespace Ebac.StateMachine
{
    // Base de todos os estados: o que acontece ao entrar, ficar e sair
    public class StateBase
    {
        public virtual void OnStateEnter(object o = null)
        {
            Debug.Log("Entrou em " + GetType().Name);
        }

        public virtual void OnStateStay()
        {
        }

        public virtual void OnStateExit()
        {
        }
    }
}
