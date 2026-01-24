using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class SettingsState : UIbaseStates
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] Toggle musicToggle,sfxToggle,hapticToggle;
    public override void EnterState()
    {
        gameObject.SetActive(true);
        UpdateUI();
    }

    public override void ExitState()
    {
        gameObject.SetActive(false);
    }
    void UpdateUI()
    {
        SettingData settingData = MainDataManager.instance.playerMainData.settingData;
        musicToggle.isOn = settingData.musicVolume;
        sfxToggle.isOn = settingData.sfxVolume;
        hapticToggle.isOn = settingData.isHapticOn; 
    }
    public void HapticOnClick()
    {
        SettingData settingData = MainDataManager.instance.playerMainData.settingData;
        settingData.isHapticOn = hapticToggle.isOn;
        MainDataManager.instance.SettingUpdate(settingData);
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void MusicOnClick()
    {
        SettingData settingData = MainDataManager.instance.playerMainData.settingData;
        settingData.musicVolume = musicToggle.isOn;
        MainDataManager.instance.SettingUpdate(settingData);
        AudioManager.instance.Initialize();
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void SFXOnClick()
    {
        SettingData settingData = MainDataManager.instance.playerMainData.settingData;
        settingData.sfxVolume = sfxToggle.isOn;
        MainDataManager.instance.SettingUpdate(settingData);
        AudioManager.instance.Initialize();
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
    public void OnBackClick()
    {
        UIStateManager.instance.ChangeState(UIStates.DashboardState);
        AudioManager.instance.Play2D("button");
        HapticFeedManager.MediumFeedback();
    }
}
