using Ebac.StateMachine;

// Parado: espera o jogador andar ou pular
public class PlayerStateIdle : StateBase
{
    private Player _player;

    public override void OnStateEnter(object o = null)
    {
        base.OnStateEnter(o);
        _player = (Player)o;
        _player.Stop();
    }

    public override void OnStateStay()
    {
        if (_player.IsJumpPressed())
            _player.SwitchState(Player.PlayerStates.JUMP);
        else if (_player.IsForwardPressed())
            _player.SwitchState(Player.PlayerStates.WALK);
    }
}
