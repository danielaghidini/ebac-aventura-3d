using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu inicial: comeca um jogo novo ou carrega o jogo salvo
public class MenuLoad : MonoBehaviour
{
    public Button buttonLoad;
    public int gameScene = 1;

    private void Start()
    {
        // So da para carregar se ja tiver um jogo salvo
        buttonLoad.interactable = SaveManager.Instance.HasSave();
    }

    public void NewGame()
    {
        SaveManager.Instance.CreateNewSave();
        SceneManager.LoadScene(gameScene);
    }

    public void LoadGame()
    {
        SaveManager.Instance.Load();
        SceneManager.LoadScene(gameScene);
    }

    // So funciona no jogo exportado, no editor nao fecha
    public void Quit()
    {
        Application.Quit();
    }
}
