using Ebac.StateMachine;

// Parado: toca a animacao Idle e espera o jogador andar ou pular
public class PlayerStateIdle : StateBase
{
    private Player _player;

    public override void OnStateEnter(object o = null)
    {
        base.OnStateEnter(o);
        _player = (Player)o;
        _player.SetRunAnimation(false);
    }

    public override void OnStateStay()
    {
        if (_player.IsJumpPressed())
            _player.SwitchState(Player.PlayerStates.JUMP);
        else if (_player.IsWalking())
            _player.SwitchState(Player.PlayerStates.WALK);
    }
}
