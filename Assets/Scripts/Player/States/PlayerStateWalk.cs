using Ebac.StateMachine;

// Andando: vai para frente enquanto a tecla estiver apertada
public class PlayerStateWalk : StateBase
{
    private Player _player;

    public override void OnStateEnter(object o = null)
    {
        base.OnStateEnter(o);
        _player = (Player)o;
    }

    public override void OnStateStay()
    {
        _player.Walk();

        if (_player.IsJumpPressed())
            _player.SwitchState(Player.PlayerStates.JUMP);
        else if (!_player.IsForwardPressed())
            _player.SwitchState(Player.PlayerStates.IDLE);
    }
}
