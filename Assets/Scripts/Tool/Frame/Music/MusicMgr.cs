using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class MusicMgr : Single<MusicMgr>
{
    
    private AudioSource musicSource;

    public float musicVolume = 0.5f;


    bool isSoundNoPlayingRemove = true;//音效是否没有在播放中就移除

    private GameObject soundObj;

    private List<AudioSource> soundSourceList = new List<AudioSource>();

    public float soundVolume = 0.5f;
    public MusicMgr()
    {
        MonoMgr.Instance().AddListener(Update);
    }
    private void Update()
    {
        if (!isSoundNoPlayingRemove)
            return;

        for (int i = 0; i < soundSourceList.Count; i++)
        {
            if (soundSourceList[i] == null || !soundSourceList[i].isPlaying)
            {
                RemoveSound(soundSourceList[i]);
            }
        }
    }

    public void PlayMusic(string clipName)
    {
        if(musicSource == null)
        {
            GameObject musicObj = new GameObject("Music");
            musicSource = musicObj.AddComponent<AudioSource>();
        }

        ResMgr.Instance().LoadResAsync<AudioClip>("Music/Music/" + clipName, (clip) =>
        {

            musicSource.clip = clip;
            musicSource.volume = musicVolume;
            musicSource.loop = true;
            musicSource.Play();
        });


    }

    public void StopMusic()
    {
        if(musicSource != null)
            musicSource.Stop();
    }

    public void PauseMusic()
    {
        if(musicSource != null)
            musicSource.Pause();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp(volume, 0, 1);
        if(musicSource != null)
            musicSource.volume = musicVolume;
    }



    public void SetSoundNoPlayingRemove( bool isOn)
    {
        isSoundNoPlayingRemove = isOn;
    }

    void PlaySound(string clipName,UnityAction<AudioSource> callBack = null)
    {
        if(soundObj == null)
            soundObj = new GameObject("Sound");

        ResMgr.Instance().LoadResAsync<AudioClip>("Music/Sound/" + clipName ,(clip) =>
        {
            if (soundObj != null)
            {
                AudioSource source = soundObj.AddComponent<AudioSource>();
                source.clip = clip;
                source.volume = soundVolume;
                source.Play();

                soundSourceList.Add(source);

                callBack?.Invoke(source);
            }
        });
    }


    public void PlaySound(string clipName, int num = 1, UnityAction<AudioSource> callBack = null)
    {
        if(num == 1)
            PlaySound(clipName, callBack);
        else
        {
            int index = Random.Range(1, num+1);
            PlaySound(clipName + index.ToString(), callBack);
        }
    }


    public void ChangeSoundClip(AudioSource source,string clipName,int audioNum = 1)
    {
        if (soundSourceList.Contains(source))
        {
            if (audioNum != 1)
            {
                int index = Random.Range(1, audioNum + 1);
                clipName = clipName + index.ToString();
            }

            ResMgr.Instance().LoadResAsync<AudioClip>("Music/Sound/" + clipName, (clip) =>
            {
                if(source!= null)
                    source.clip = clip;
            });

        }
    }


    public void RemoveSound(AudioSource source)
    {
        if (soundSourceList.Contains(source))
        {
            soundSourceList.Remove(source);
            GameObject.Destroy(source);
        }
        
    }
    public void RemoveAllSound()
    {
        for (int i = 0; i < soundSourceList.Count; i++)
        {
            soundSourceList.Remove(soundSourceList[i]);
            GameObject.Destroy(soundSourceList[i]);
        }
    }

    public void SetSoundVolume(float volume)
    {
        soundVolume = Mathf.Clamp(volume, 0, 1);
    }
    

}
