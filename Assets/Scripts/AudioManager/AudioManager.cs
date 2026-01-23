using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    [SerializeField] private AudioSource audioSourceSfx,
    audioSourceMusic;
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
