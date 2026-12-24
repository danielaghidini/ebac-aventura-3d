using UnityEngine;
using UnityEngine.SceneManagement;

// Menu de dentro do jogo: Esc abre e fecha, e tem o botao de salvar
public class MenuSave : MonoBehaviour
{
    public GameObject panel;
    public KeyCode keyMenu = KeyCode.Escape;
    public int menuScene = 0;

    private void Start()
    {
        Close();
    }

    private void Update()
    {
        if (!Input.GetKeyDown(keyMenu)) return;

        if (panel.activeSelf) Close();
        else Open();
    }

    // Abre o menu e pausa o jogo. Morto nao pode salvar
    public void Open()
    {
        if (Player.Instance.healthBase.CurrentLife <= 0) return;

        panel.SetActive(true);
        Time.timeScale = 0;
    }

    public void Close()
    {
        panel.SetActive(false);
        Time.timeScale = 1;
    }

    public void SaveGame()
    {
        SaveManager.Instance.Save();
        UIMessage.Instance.Show("Jogo salvo");
        Close();
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(menuScene);
    }
}
