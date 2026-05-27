using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }
    
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    
    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip jumpSound;
    public AudioClip damageSound;
    public AudioClip collectSound;
    public AudioClip victorySound;
    public AudioClip deathSound;
    public AudioClip buttonSound;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        PlayBackgroundMusic();
    }
    
    public void PlayBackgroundMusic()
    {
        if (musicSource != null && backgroundMusic != null)
        {
            musicSource.clip = backgroundMusic;
            musicSource.loop = true;
            musicSource.Play();
        }
    }
    
    public void PlayJumpSound()
    {
        PlaySFX(jumpSound);
    }
    
    public void PlayDamageSound()
    {
        PlaySFX(damageSound);
    }
    
    public void PlayCollectSound()
    {
        PlaySFX(collectSound);
    }
    
    public void PlayVictorySound()
    {
        PlaySFX(victorySound);
    }
    
    public void PlayDeathSound()
    {
        PlaySFX(deathSound);
    }
    
    public void PlayButtonSound()
    {
        PlaySFX(buttonSound);
    }
    
    void PlaySFX(AudioClip clip)
    {
        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }
}
