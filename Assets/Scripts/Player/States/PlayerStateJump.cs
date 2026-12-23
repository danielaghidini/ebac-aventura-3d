using Ebac.StateMachine;

// Pulando: da o impulso ao entrar e espera voltar ao chao
public class PlayerStateJump : StateBase
{
    private Player _player;

    public override void OnStateEnter(object o = null)
    {
        base.OnStateEnter(o);
        _player = (Player)o;
        _player.Jump();
    }

    public override void OnStateStay()
    {
        if (!_player.HasLanded()) return;

        if (_player.IsForwardPressed())
            _player.SwitchState(Player.PlayerStates.WALK);
        else
            _player.SwitchState(Player.PlayerStates.IDLE);
    }
}
