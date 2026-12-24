using UnityEngine;

// Base das habilidades do personagem: guarda o player e as teclas
public class PlayerAbilityBase : MonoBehaviour
{
    protected Player player;
    protected Inputs inputs;

    private void OnValidate()
    {
        if (player == null) player = GetComponent<Player>();
    }

    private void Start()
    {
        inputs = new Inputs();
        inputs.Enable();

        OnValidate();
        Init();
    }

    private void OnEnable()
    {
        if (inputs != null) inputs.Enable();
    }

    private void OnDisable()
    {
        if (inputs != null) inputs.Disable();
    }

    protected virtual void Init()
    {
    }
}
