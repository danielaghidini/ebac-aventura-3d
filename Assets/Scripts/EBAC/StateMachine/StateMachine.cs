using System.Collections.Generic;

namespace Ebac.StateMachine
{
    // T e o enum com os estados de quem estiver usando a State Machine
    public class StateMachine<T> where T : System.Enum
    {
        public Dictionary<T, StateBase> dictionaryState;

        private StateBase _currentState;

        public StateBase CurrentState
        {
            get { return _currentState; }
        }

        public void Init()
        {
            dictionaryState = new Dictionary<T, StateBase>();
        }

        // Liga cada item do enum a classe do estado
        public void RegisterStates(T typeEnum, StateBase state)
        {
            dictionaryState.Add(typeEnum, state);
        }

        // Sai do estado atual e entra no novo
        public void SwitchState(T state, object o = null)
        {
            if (_currentState != null) _currentState.OnStateExit();

            _currentState = dictionaryState[state];
            _currentState.OnStateEnter(o);
        }

        // Quem usa a State Machine chama este Update
        public void Update()
        {
            if (_currentState != null) _currentState.OnStateStay();
        }
    }
}
