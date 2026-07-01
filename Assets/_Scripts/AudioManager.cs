using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioSource footstepSource; // Dedicated source for looping footsteps

    [Header("Music Clips")]
    public AudioClip menuMusic;
    public AudioClip level1Music;
    public AudioClip level2Music;
    public AudioClip bossMusic;
    public AudioClip creditsMusic;

    [Header("Settings")]
    public float musicFadeDuration = 1.5f;
    public float duckedVolume = 0.3f;
    public float duckFadeSpeed = 2f;

    private AudioClip _currentMusicClip;
    private float _baseVolume = 0f;
    private float _targetDuck = 1f;
    private float _currentDuck = 1f;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        OnSceneLoaded(SceneManager.GetActiveScene(), LoadSceneMode.Single);
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void Update()
    {
        _currentDuck = Mathf.MoveTowards(_currentDuck, _targetDuck, duckFadeSpeed * Time.deltaTime);
        if (musicSource != null)
        {
            musicSource.volume = _baseVolume * _currentDuck;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioClip targetClip = null;

        switch (scene.name)
        {
            case "Menu":
                targetClip = menuMusic;
                break;
            case "Spawn":
            case "Level1":
                targetClip = level1Music;
                break;
            case "Level2":
                targetClip = level2Music;
                break;
            case "BossLevel":
                targetClip = bossMusic;
                break;
            case "Credits":
                targetClip = creditsMusic;
                break;
            default:
                return;
        }

        if (targetClip != _currentMusicClip)
        {
            StartCoroutine(SwitchMusic(targetClip));
        }
    }

    private IEnumerator SwitchMusic(AudioClip newClip)
    {
        if (musicSource.isPlaying || _baseVolume > 0f)
        {
            float timer = 0f;
            while (timer < musicFadeDuration)
            {
                timer += Time.deltaTime;
                _baseVolume = Mathf.Lerp(1f, 0f, timer / musicFadeDuration);
                yield return null;
            }
            _baseVolume = 0f;
            musicSource.Stop();
        }

        _currentMusicClip = newClip;
        if (newClip != null)
        {
            musicSource.clip = newClip;
            musicSource.Play();
            float timer = 0f;
            while (timer < musicFadeDuration)
            {
                timer += Time.deltaTime;
                _baseVolume = Mathf.Lerp(0f, 1f, timer / musicFadeDuration);
                yield return null;
            }
            _baseVolume = 1f;
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void DuckMusic(bool duck)
    {
        _targetDuck = duck ? duckedVolume : 1f;
    }

    /// <summary>
    /// Starts or stops the looping footstep track.
    /// </summary>
    public void PlayFootsteps(AudioClip clip, bool play)
    {
        if (footstepSource == null) return;

        if (play)
        {
            if (footstepSource.clip != clip)
                footstepSource.clip = clip;

            if (!footstepSource.isPlaying)
                footstepSource.Play();
        }
        else
        {
            if (footstepSource.isPlaying)
                footstepSource.Stop();
        }
    }
}