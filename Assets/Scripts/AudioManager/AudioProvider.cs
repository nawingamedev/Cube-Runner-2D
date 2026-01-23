using System.Collections.Generic;
using UnityEngine;

public class AudioProvider : MonoBehaviour
{
    public List<SoundFiles> soundFiles;
    public List<MusicFiles> musicFiles;
    
    public AudioClip GetClipByName(string _clipname)
    {
        foreach(SoundFiles clip in soundFiles)
        {
            if (clip.clipName == _clipname)
            {
                return clip.audioClip;
            }
        }
        return null;
    }
    public AudioClip GetTrackByName(string _trackName)
    {
        foreach(MusicFiles clip in musicFiles)
        {
            if (clip.trackName == _trackName)
            {
                return clip.musicTrack;
            }
        }
        return null;
    }
}
[System.Serializable]
public class SoundFiles
{
    public AudioClip audioClip;
    public string clipName;
}
[System.Serializable]
public class MusicFiles
{
    public AudioClip musicTrack;
    public string trackName;
}