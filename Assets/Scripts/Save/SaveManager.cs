using System.IO;
using UnityEngine;
using Ebac.Core.Singleton;
using Cloth;
using Items;

// Salva e carrega o jogo em um arquivo de texto (JSON)
public class SaveManager : Singleton<SaveManager>
{
    [SerializeField] private SaveSetup _saveSetup;

    private string _path;

    public SaveSetup Setup
    {
        get { return _saveSetup; }
    }

    protected override void Awake()
    {
        base.Awake();
        _path = Application.persistentDataPath + "/save.txt";

        // O primeiro SaveManager continua existindo quando troca de cena
        if (Instance == this) DontDestroyOnLoad(gameObject);

        CreateNewSave();
    }

    // Jogo novo: tudo volta para o valor inicial
    public void CreateNewSave()
    {
        _saveSetup = new SaveSetup();
    }

    public bool HasSave()
    {
        return File.Exists(_path);
    }

    // Pega como o jogador esta agora e guarda no arquivo
    public void Save()
    {
        _saveSetup.lastCheckpoint = CheckpointManager.Instance.lastCheckpointKey;
        _saveSetup.cloth = Player.Instance.currentCloth;
        _saveSetup.life = Player.Instance.healthBase.CurrentLife;
        _saveSetup.coins = ItemManager.Instance.GetItemByType(ItemType.COIN).soInt.value;
        _saveSetup.lifePacks = ItemManager.Instance.GetItemByType(ItemType.LIFE_PACK).soInt.value;

        string setupToJson = JsonUtility.ToJson(_saveSetup, true);
        File.WriteAllText(_path, setupToJson);
        Debug.Log("Jogo salvo em " + _path);
    }

    // Le o arquivo e monta o SaveSetup de novo
    public void Load()
    {
        string fileLoaded = File.ReadAllText(_path);
        _saveSetup = JsonUtility.FromJson<SaveSetup>(fileLoaded);
    }
}

// Tudo o que fica salvo no arquivo
[System.Serializable]
public class SaveSetup
{
    public int lastCheckpoint = 0;
    public ClothType cloth = ClothType.NONE;
    public float life = 10f;
    public int coins = 0;
    public int lifePacks = 0;
}
