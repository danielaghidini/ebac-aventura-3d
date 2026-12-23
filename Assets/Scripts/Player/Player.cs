using UnityEngine;
using Ebac.StateMachine;

public class Player : MonoBehaviour
{
    public enum PlayerStates
    {
        IDLE,
        WALK,
        JUMP
    }

    private StateMachine<PlayerStates> _stateMachine;

    public Rigidbody myRigidbody;
    public Collider playerCollider;

    [Header("Setup")]
    public float speed = 5f;
    public float forceJump = 7f;
    public float spaceToGround = 0.1f;

    [Header("Keys")]
    public KeyCode forwardKey = KeyCode.W;
    public KeyCode jumpKey = KeyCode.Space;

    private void Start()
    {
        _stateMachine = new StateMachine<PlayerStates>();
        _stateMachine.Init();
        _stateMachine.RegisterStates(PlayerStates.IDLE, new PlayerStateIdle());
        _stateMachine.RegisterStates(PlayerStates.WALK, new PlayerStateWalk());
        _stateMachine.RegisterStates(PlayerStates.JUMP, new PlayerStateJump());

        SwitchState(PlayerStates.IDLE);
    }

    private void Update()
    {
        _stateMachine.Update();
    }

    // Troca de estado e manda o proprio player para o estado novo
    public void SwitchState(PlayerStates state)
    {
        _stateMachine.SwitchState(state, this);
    }

    public bool IsForwardPressed()
    {
        return Input.GetKey(forwardKey);
    }

    public bool IsJumpPressed()
    {
        return Input.GetKeyDown(jumpKey) && IsGrounded();
    }

    public void Walk()
    {
        myRigidbody.linearVelocity = new Vector3(0, myRigidbody.linearVelocity.y, speed);
    }

    public void Stop()
    {
        myRigidbody.linearVelocity = new Vector3(0, myRigidbody.linearVelocity.y, 0);
    }

    public void Jump()
    {
        myRigidbody.linearVelocity = new Vector3(0, forceJump, myRigidbody.linearVelocity.z);
    }

    // Dispara um raio para baixo: se bater em algo, o personagem esta no chao
    public bool IsGrounded()
    {
        float distToGround = playerCollider.bounds.extents.y;
        return Physics.Raycast(playerCollider.bounds.center, Vector3.down, distToGround + spaceToGround);
    }

    // Terminou de subir e encostou no chao
    public bool HasLanded()
    {
        return myRigidbody.linearVelocity.y <= 0.01f && IsGrounded();
    }
}
