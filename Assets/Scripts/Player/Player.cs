using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Ebac.StateMachine;
using Ebac.Core.Singleton;
using Cloth;

public class Player : Singleton<Player>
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

    [Header("Life")]
    public HealthBase healthBase;
    public List<Collider> colliders;
    public float timeToRevive = 3f;

    [Header("Cloth")]
    [SerializeField] private ClothChanger _clothChanger;
    public ClothType currentCloth = ClothType.NONE;

    private float _defaultSpeed;
    private Coroutine _speedCoroutine;
    private Coroutine _textureCoroutine;

    private float _vSpeed = 0f;
    private float _inputAxisVertical;
    private bool _alive = true;

    private void OnValidate()
    {
        if (healthBase == null) healthBase = GetComponent<HealthBase>();
    }

    protected override void Awake()
    {
        base.Awake();
        OnValidate();
        healthBase.OnDamage += Damage;
        healthBase.OnKill += OnKill;
        _defaultSpeed = speed;
    }

    private void Start()
    {
        _stateMachine = new StateMachine<PlayerStates>();
        _stateMachine.Init();
        _stateMachine.RegisterStates(PlayerStates.IDLE, new PlayerStateIdle());
        _stateMachine.RegisterStates(PlayerStates.WALK, new PlayerStateWalk());
        _stateMachine.RegisterStates(PlayerStates.JUMP, new PlayerStateJump());

        SwitchState(PlayerStates.IDLE);
        LoadFromSave();
    }

    // Coloca o jogador como ele estava no jogo salvo
    private void LoadFromSave()
    {
        var setup = SaveManager.Instance.Setup;

        healthBase.SetLife(setup.life);
        ClothManager.Instance.LoadCloth(setup.cloth);
        CheckpointManager.Instance.lastCheckpointKey = setup.lastCheckpoint;

        // Com o Character Controller ligado nao da para mudar a posicao
        characterController.enabled = false;
        Respawn();
        characterController.enabled = true;
    }

    private void Update()
    {
        // Morto ou com o menu aberto nao anda
        if (!_alive || Time.timeScale == 0) return;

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
        SFXPool.Instance.Play(SFXType.JUMP);
    }

    // Liga ou desliga a animacao de correr
    public void SetRunAnimation(bool run)
    {
        animator.SetBool("Run", run);
    }

    #region CLOTH
    // Muda a velocidade por um tempo e depois volta ao normal
    public void ChangeSpeed(float localSpeed, float duration)
    {
        if (_speedCoroutine != null) StopCoroutine(_speedCoroutine);
        _speedCoroutine = StartCoroutine(ChangeSpeedCoroutine(localSpeed, duration));
    }

    private IEnumerator ChangeSpeedCoroutine(float localSpeed, float duration)
    {
        speed = localSpeed;
        yield return new WaitForSeconds(duration);
        speed = _defaultSpeed;
    }

    // Muda a roupa por um tempo e depois volta para a roupa normal
    public void ChangeTexture(ClothSetup setup, float duration)
    {
        if (_textureCoroutine != null) StopCoroutine(_textureCoroutine);
        _textureCoroutine = StartCoroutine(ChangeTextureCoroutine(setup, duration));
    }

    private IEnumerator ChangeTextureCoroutine(ClothSetup setup, float duration)
    {
        currentCloth = setup.clothType;
        _clothChanger.ChangeTexture(setup);
        yield return new WaitForSeconds(duration);
        _clothChanger.ResetTexture();
        currentCloth = ClothType.NONE;
    }
    #endregion

    #region LIFE
    // Levou dano: pisca, a borda da tela fica vermelha e a camera treme
    private void Damage(HealthBase h)
    {
        flashColors.ForEach(i => i.Flash());
        SFXPool.Instance.Play(SFXType.DAMAGE);
        EffectsManager.Instance.ChangeVignette();
        ShakeCamera.Instance.Shake();
    }

    // Morreu: toca a animacao, desliga os colliders e renasce depois de um tempo
    private void OnKill(HealthBase h)
    {
        if (!_alive) return;

        _alive = false;
        animator.speed = 1;
        animator.SetTrigger("Dead");
        colliders.ForEach(i => i.enabled = false);
        UIMessage.Instance.Show("Você morreu");

        Invoke(nameof(Revive), timeToRevive);
    }

    private void Revive()
    {
        healthBase.ResetLife();
        animator.SetTrigger("Revive");
        Respawn();

        // Espera um pouco, senao o Character Controller nao deixa mudar a posicao
        Invoke(nameof(TurnOnColliders), 0.1f);
    }

    private void TurnOnColliders()
    {
        colliders.ForEach(i => i.enabled = true);
        _alive = true;
    }

    // Volta para o ultimo checkpoint, se tiver algum
    public void Respawn()
    {
        if (CheckpointManager.Instance.HasCheckpoint())
            transform.position = CheckpointManager.Instance.GetPositionFromLastCheckpoint();
    }
    #endregion
}
