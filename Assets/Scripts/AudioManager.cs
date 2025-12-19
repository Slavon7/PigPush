using UnityEngine; 
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public Sprite audioOn;
    public Sprite audioOff;
    public Sprite sfxOn;
    public Sprite sfxOff;

    public GameObject buttonAudio;
    public GameObject buttonSFX;

    public static AudioManager Instance;
    public AudioSource musicSource;
    public AudioSource sfxSource;

    public AudioClip track1, track2;
    public AudioClip buttonClickSound;

    [Header("SFX")]
    public AudioClip victorySound;   // <-- добавь сюда клип победы в инспекторе
    public AudioClip footstepClip;
    public AudioSource footstepSource;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private bool isSFXEnabled = true;
    private bool isMusicEnabled = true;

    private void Awake()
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
            return;
        }
        // Небольшая страховка: чтобы не было null
        if (sfxSource != null) sfxSource.playOnAwake = false;
        if (musicSource != null) musicSource.playOnAwake = false;
                // настроим источник шагов
        if (footstepSource != null)
        {
            footstepSource.playOnAwake = false;
            footstepSource.loop = true;          // шаги будут крутиться, пока идём
            footstepSource.spatialBlend = 0f;    // 2D звук
            footstepSource.volume = sfxVolume;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "Options")
        {
            if (buttonAudio == null)
            {
                buttonAudio = GameObject.Find("ButtonAudio");
                if (buttonAudio != null)
                {
                    buttonAudio.GetComponent<Button>().onClick.AddListener(OnOffAudio);
                    UpdateButtonSprite();
                }
            }
            if (buttonSFX == null)
            {
                buttonSFX = GameObject.Find("ButtonSFX");
                if (buttonSFX != null)
                {
                    buttonSFX.GetComponent<Button>().onClick.AddListener(OnOffSFX);
                    UpdateSFXButtonSprite();
                }
            }
        }
    }

    public void PlayTrack(int trackNumber, bool restartIfSame = false)
    {
        if (musicSource == null) return;

        AudioClip next = null;
        switch (trackNumber)
        {
            case 1: next = track1; break;
            case 2: next = track2; break;
            default: return;
        }

        // НЕ перезапускаем, если уже играет этот же трек
        if (!restartIfSame && musicSource.clip == next && musicSource.isPlaying) return;

        musicSource.clip = next;
        musicSource.loop = true;
        if (isMusicEnabled) musicSource.Play();
    }

    public void PlaySfxOneShot(AudioClip clip, float pitch = 1f, float volumeMul = 1f)
    {
        if (!isSFXEnabled || sfxSource == null || clip == null) return;

        float oldPitch = sfxSource.pitch;
        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(clip, sfxVolume * Mathf.Clamp01(volumeMul));
        sfxSource.pitch = oldPitch;
    }

    public void PlayButtonClickSound()
    {
        if (isSFXEnabled && buttonClickSound != null && sfxSource != null)
            sfxSource.PlayOneShot(buttonClickSound, sfxVolume);
    }

    // ====== НОВОЕ ======
    public void PlayVictory()
    {
        if (!isSFXEnabled || sfxSource == null || victorySound == null) return;
        sfxSource.PlayOneShot(victorySound, sfxVolume);
    }
    // ===================

    public void OnOffAudio()
    {
        isMusicEnabled = !isMusicEnabled;
        if (musicSource != null) musicSource.mute = !isMusicEnabled;
        UpdateButtonSprite();
    }

    public void OnOffSFX()
    {
        isSFXEnabled = !isSFXEnabled;
        UpdateSFXButtonSprite();
    }

    private void UpdateButtonSprite()
    {
        if (buttonAudio != null)
            buttonAudio.GetComponent<Image>().sprite = isMusicEnabled ? audioOn : audioOff;
    }

    private void UpdateSFXButtonSprite()
    {
        if (buttonSFX != null)
            buttonSFX.GetComponent<Image>().sprite = isSFXEnabled ? sfxOn : sfxOff;
    }

        public void StartFootsteps()
    {
        if (!isSFXEnabled || footstepSource == null || footstepClip == null) return;
        if (footstepSource.isPlaying) return; // уже играет
        footstepSource.clip = footstepClip;
        footstepSource.volume = sfxVolume;
        footstepSource.Play();
    }

    public void StopFootsteps()
    {
        if (footstepSource != null && footstepSource.isPlaying)
            footstepSource.Stop();
    }

}