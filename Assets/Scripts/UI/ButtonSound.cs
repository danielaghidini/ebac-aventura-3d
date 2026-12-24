using UnityEngine;
using TMPro;

// Botao que liga e desliga o som
public class ButtonSound : MonoBehaviour
{
    public TextMeshProUGUI uiText;

    private void Start()
    {
        UpdateText();
    }

    public void ToggleSound()
    {
        SoundManager.Instance.ToggleSound();
        UpdateText();
    }

    private void UpdateText()
    {
        uiText.text = SoundManager.Instance.IsSoundOn() ? "Som: ligado" : "Som: desligado";
    }
}
