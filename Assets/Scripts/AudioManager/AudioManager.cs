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
        ChangeMusic("BGM");
    }
    public void Initialize()
    {
        SettingData settingData = MainDataManager.instance.playerMainData.settingData;
        audioMixer.SetFloat("Music_Vol", settingData.musicVolume ? 0f : -80f);
        audioMixer.SetFloat("SFX_Vol", settingData.sfxVolume ? 0f : -80f);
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
        audioSourceMusic.Play();
    }
    
}
