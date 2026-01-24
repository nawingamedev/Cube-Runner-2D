using System.IO;
using UnityEngine;
using UnityEngine.Timeline;

public class MainDataManager : MonoBehaviour
{
    public static MainDataManager instance;
    public PlayerMainData playerMainData{ get; private set; }
    [SerializeField] private string folderName = "GameData",
    fileName = "playerData.json";
    private string filePath;

    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        filePath = Path.Combine(Application.persistentDataPath,folderName,fileName);
        if (!Directory.Exists(Path.Combine(Application.persistentDataPath,folderName)))
        {
            Directory.CreateDirectory(Path.Combine(Application.persistentDataPath,folderName));
        }
        LoadData();
    }
    void LoadData()
    {
        if (File.Exists(filePath))
        {
            string jsonData = File.ReadAllText(filePath);
            playerMainData = JsonUtility.FromJson<PlayerMainData>(jsonData);
        }
        else
        {
            playerMainData = CreateNewData();
            string jsonData = JsonUtility.ToJson(playerMainData);
            File.WriteAllText(filePath,jsonData);
        }
    }
    void SaveData(PlayerMainData mainData)
    {
        string jsonData = JsonUtility.ToJson(mainData);
        File.WriteAllText(filePath,jsonData);
    }
    PlayerMainData CreateNewData()
    {
        SettingData settingData = new()
        {
            isHapticOn = true,
            musicVolume = true,
            sfxVolume = true
        };
        PlayerMainData newData = new()
        {
            totalCoins = 10,
            totalEarnedCoins = 0,
            maxDistanceInRun = 0,
            maxCoinsinRun = 0,
            totalDistanceCovered = 0,
            speedBoost = 2,
            shield = 2,
            settingData = settingData
        };
        return newData;
    }
    public void AddCoins(int coins,bool isEarned)
    {
        if (isEarned)
        {
            playerMainData.totalEarnedCoins += coins;
        }
        playerMainData.totalCoins += coins;
        SaveData(playerMainData);
    }
    public int DeductCoins(int price)
    {
        int balance = price - playerMainData.totalCoins;

        if (balance < 0)
        {
            playerMainData.totalCoins -= price;
            SaveData(playerMainData);
            return balance;
        }
        else
        {
            return 0;
        }
    }
    public void UpdateTotalDistane(float _distance)
    {
        playerMainData.totalDistanceCovered += _distance;
        SaveData(playerMainData);
    }
    public void UpdateDistance(float _distance)
    {
        playerMainData.totalDistanceCovered += _distance;
        SaveData(playerMainData);
    }
    public void UpdateMaxDist(float _maxDist)
    {
        if(playerMainData.maxDistanceInRun < _maxDist)
            playerMainData.maxDistanceInRun = _maxDist;
        SaveData(playerMainData);
    }
    public void UpdateMaxCoins(int _maxCoins)
    {
        if(playerMainData.maxCoinsinRun < _maxCoins)
            playerMainData.maxCoinsinRun = _maxCoins;
        SaveData(playerMainData);
    }
    public void SettingUpdate(SettingData settingData)
    {
        playerMainData.settingData = settingData;
        SaveData(playerMainData);
    }
}
[System.Serializable]
public class PlayerMainData
{
    public int totalCoins;
    public int totalEarnedCoins;
    public int maxCoinsinRun;
    public float totalDistanceCovered;
    public float maxDistanceInRun;
    public int shield;
    public int speedBoost;
    public SettingData settingData;
}
[System.Serializable]
public class SettingData
{
    public bool isHapticOn;
    public bool musicVolume;
    public bool sfxVolume;
}
