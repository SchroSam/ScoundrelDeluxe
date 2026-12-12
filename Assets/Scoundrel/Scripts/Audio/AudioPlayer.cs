using System.Collections.Generic;
using Unity.Scripting.LifecycleManagement;
using UnityEngine;

[System.Serializable]
public class Sound
{
    public AudioClip clip;
    [Range(0f, 1f)]
    public float volume = 1f;
    [Range(0f, 3f)]
    public float pitch = 1f;

    public Sound(AudioClip clip)
    {
        this.clip = clip;
        volume = 1f;
        pitch = 1f;
    }
}


[AutoStaticsCleanup]
public partial class AudioPlayer : MonoBehaviour
{
    public static AudioPlayer instance;

    [Header("Music")]
    public AudioSource musicSource;
    public List<Sound> musicClips;

    [Header("SFX")]
    private List<Sound> sfxClips;
    private readonly List<AudioSource> activeSFXSources = new List<AudioSource>();
    public GameObject SFXPrefab;

    private void Awake()
    {
        if (instance == null)
        {
            musicClips = new List<Sound>
            {
                new Sound(Resources.Load<AudioClip>("Audio/Music/08 - Shop")),
                new Sound(Resources.Load<AudioClip>("Audio/Music/09 - Battle 2")),
                new Sound(Resources.Load<AudioClip>("Audio/Music/05 - Battle 1")),
                new Sound(Resources.Load<AudioClip>("Audio/Music/13 - Decisive Battle 1 - Don't Be Afraid")),
                new Sound(Resources.Load<AudioClip>("Audio/Music/17 - Decisive Battle 2 - The Calamity")),
                new Sound(Resources.Load<AudioClip>("Audio/Music/14 - Tales of Firelight Town"))

            };

            sfxClips = new List<Sound>
            {
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Healing")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/HitSound")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/SwordSound")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/PotBreak")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Whoosh")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Coins-01")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Coins-02")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Coins-03")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Coins-04")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Coins-05")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Rage")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Fireball")),
                new Sound(Resources.Load<AudioClip>("Audio/SFX/Start"))
            };

            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMusic(string name)
    {

        //Debug.Log(musicClips[0].clip.name);
        Sound sound = musicClips.Find(s => s.clip.name == name);
        if (sound != null)
        {
            musicSource.Stop();
            musicSource.clip = sound.clip;
            musicSource.volume = sound.volume;
            musicSource.pitch = sound.pitch;
            musicSource.loop = true;
            musicSource.Play();
            // if (musicSource.loop == true)
            // {
            //     Debug.LogWarning("Looping");
            // }
            // else
            // { 
            //     Debug.LogWarning("Not Looping"); 
            // }
        }
        else
        {
            Debug.LogWarning("Music not found: " + name);
        }
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    public void PlaySFX(string name, bool pitchMod = false)
    {
        Sound sound = sfxClips.Find(s => s.clip.name == name);
        if (sound != null)
        {
            activeSFXSources.RemoveAll(source => source == null);

            GameObject sfxInstance = Instantiate(
                SFXPrefab,
                transform.position,
                transform.rotation);
            AudioSource sfxInstanceSource = sfxInstance.GetComponent<AudioSource>();
            sfxInstanceSource.playOnAwake = false;
            sfxInstanceSource.clip = sound.clip;
            sfxInstanceSource.volume = sound.volume;
            if(pitchMod)
                sfxInstanceSource.pitch *= Random.Range(0.90f, 1.1f);

            sfxInstanceSource.Play();
            activeSFXSources.Add(sfxInstanceSource);
            float playbackSpeed = Mathf.Max(Mathf.Abs(sfxInstanceSource.pitch), 0.01f);
            Destroy(sfxInstance, sound.clip.length / playbackSpeed);
        }
        else
        {
            Debug.LogWarning("SFX not found: " + name);
        }
    }

    public void StopSFX()
    {
        foreach(AudioSource source in activeSFXSources)
        {
            if(source != null)
            {
                source.Stop();
                Destroy(source.gameObject);
            }
        }

        activeSFXSources.Clear();
    }
}