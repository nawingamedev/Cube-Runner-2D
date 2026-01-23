using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] private AudioSource audioSourceSfx,
    audioSourceMusic;
    [SerializeField] AudioMixer audioMixer;
    private AudioProvider audioProvider;
    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        audioProvider = GetComponent<AudioProvider>();
    }
    void Start()
    {
        Initialize();
    }
    void Initialize()
    {
        SettingData settingData = MainDataManager.instance.playerMainData.settingData;
        if (settingData.musicVolume)
        {
            audioMixer.SetFloat("Music_Vol",0);
        }
        else
        {
            audioMixer.SetFloat("Music_Vol",-80f);
        }
        if (settingData.sfxVolume)
        {
            audioMixer.SetFloat("SFX_Vol",0);
        }
        else
        {
            audioMixer.SetFloat("SFX_Vol",-80f);
        }
    }
    public void Play2D(string _clipname)
    {
        AudioClip clip = audioProvider.GetClipByName(_clipname);
        audioSourceSfx.PlayOneShot(clip);
    }
    public void ChangeMusic(string trackName)
    {
        AudioClip track = audioProvider.GetTrackByName(trackName);
        audioSourceMusic.clip = track;
    }
    
}
