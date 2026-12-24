using System.Collections.Generic;
using UnityEngine;
using Ebac.StateMachine;

public class Player : MonoBehaviour, IDamageable
{
    public enum PlayerStates
    {
        IDLE,
        WALK,
        JUMP
    }

    private StateMachine<PlayerStates> _stateMachine;

    public CharacterController characterController;
    public Animator animator;

    [Header("Setup")]
    public float speed = 5f;
    public float turnSpeed = 200f;
    public float gravity = 9.8f;
    public float jumpSpeed = 6f;
    public KeyCode jumpKey = KeyCode.Space;

    [Header("Run Setup")]
    public KeyCode keyRun = KeyCode.LeftShift;
    public float speedRun = 1.5f;

    [Header("Flash")]
    public List<FlashColor> flashColors;

    private float _vSpeed = 0f;
    private float _inputAxisVertical;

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
        // A e D viram o personagem, W e S andam para frente e para tras
        transform.Rotate(0, Input.GetAxis("Horizontal") * turnSpeed * Time.deltaTime, 0);
        _inputAxisVertical = Input.GetAxis("Vertical");
        var speedVector = transform.forward * _inputAxisVertical * speed;

        // Correr: anda mais rapido e acelera a animacao junto
        if (IsWalking() && Input.GetKey(keyRun))
        {
            speedVector *= speedRun;
            animator.speed = speedRun;
        }
        else
        {
            animator.speed = 1;
        }

        // No chao, empurra um pouco para baixo para nao desgrudar nas descidas
        if (IsGrounded()) _vSpeed = -5f;

        _stateMachine.Update();

        // A gravidade puxa para baixo o tempo todo
        _vSpeed -= gravity * Time.deltaTime;
        speedVector.y = _vSpeed;
        characterController.Move(speedVector * Time.deltaTime);
    }

    // Troca de estado e manda o proprio player para o estado novo
    public void SwitchState(PlayerStates state)
    {
        _stateMachine.SwitchState(state, this);
    }

    public bool IsWalking()
    {
        return _inputAxisVertical != 0;
    }

    public bool IsGrounded()
    {
        return characterController.isGrounded;
    }

    public bool IsJumpPressed()
    {
        return Input.GetKeyDown(jumpKey) && IsGrounded();
    }

    public void Jump()
    {
        _vSpeed = jumpSpeed;
    }

    // Liga ou desliga a animacao de correr
    public void SetRunAnimation(bool run)
    {
        animator.SetBool("Run", run);
    }

    #region LIFE
    // Por enquanto o jogador so pisca, ainda nao perde vida
    public void Damage(float damage)
    {
        flashColors.ForEach(i => i.Flash());
    }

    public void Damage(float damage, Vector3 dir)
    {
        Damage(damage);
    }
    #endregion
}
