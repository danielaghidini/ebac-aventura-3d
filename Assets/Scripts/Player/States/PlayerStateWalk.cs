using Ebac.StateMachine;

// Andando: toca a animacao Run enquanto o personagem se move
public class PlayerStateWalk : StateBase
{
    private Player _player;

    public override void OnStateEnter(object o = null)
    {
        base.OnStateEnter(o);
        _player = (Player)o;
        _player.SetRunAnimation(true);
    }

    public override void OnStateStay()
    {
        if (_player.IsJumpPressed())
            _player.SwitchState(Player.PlayerStates.JUMP);
        else if (!_player.IsWalking())
            _player.SwitchState(Player.PlayerStates.IDLE);
    }
}
