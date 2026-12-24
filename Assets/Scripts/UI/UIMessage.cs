using UnityEngine;
using TMPro;
using Ebac.Core.Singleton;

// Mostra uma mensagem no centro da tela por alguns segundos
public class UIMessage : Singleton<UIMessage>
{
    public TextMeshProUGUI uiText;
    public float timeToHide = 2f;

    private void Start()
    {
        Hide();
    }

    public void Show(string message)
    {
        uiText.text = message;

        CancelInvoke();
        Invoke(nameof(Hide), timeToHide);
    }

    private void Hide()
    {
        uiText.text = "";
    }
}
