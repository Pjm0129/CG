using UnityEngine;

public enum GameSound
{
    Hit,
    Dash,
    Heal,
    Speed,
    Shield,
    EffectEnd,
    Reflect,
    TurretFire,
    DeviceComplete,
    StageChange,
    ExitOpen,
    MissionComplete,
    GameOver,
    Pause,
    Resume,
    Click,
    HazardExplosion
}

[DisallowMultipleComponent]
public class GameSoundManager : MonoBehaviour
{
    public static GameSoundManager Instance { get; private set; }

    [Header("Player")]
    [SerializeField] private AudioClip hit;
    [SerializeField] private AudioClip dash;

    [Header("Items")]
    [SerializeField] private AudioClip heal;
    [SerializeField] private AudioClip speed;
    [SerializeField] private AudioClip shield;
    [SerializeField] private AudioClip effectEnd;
    [SerializeField] private AudioClip reflect;

    [Header("Turret")]
    [SerializeField] private AudioClip turretFire;

    [Header("Hazard")]
    [SerializeField] private AudioClip hazardExplosion;

    [Range(0f, 1f)]
    [SerializeField] private float hazardExplosionVolume = 0.35f;

    [Header("Mission")]
    [SerializeField] private AudioClip deviceComplete;
    [SerializeField] private AudioClip stageChange;
    [SerializeField] private AudioClip exitOpen;
    [SerializeField] private AudioClip missionComplete;
    [SerializeField] private AudioClip gameOver;

    [Header("Menu")]
    [SerializeField] private AudioClip pause;
    [SerializeField] private AudioClip resume;
    [SerializeField] private AudioClip click;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float gameplayVolume = 0.4f;

    [Range(0f, 1f)]
    [SerializeField] private float notificationVolume = 0.6f;

    private AudioSource gameplaySource;
    private AudioSource notificationSource;

    private bool gameplayPaused;
    private float nextReflectTime;
    private float nextTurretTime;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        gameplaySource = gameObject.AddComponent<AudioSource>();
        notificationSource = gameObject.AddComponent<AudioSource>();

        ConfigureSource(gameplaySource);
        ConfigureSource(notificationSource);
    }

    private void ConfigureSource(AudioSource source)
    {
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 0f;
    }

    private void Update()
    {
        bool shouldPause = Time.timeScale <= 0f;

        if (shouldPause == gameplayPaused)
            return;

        gameplayPaused = shouldPause;

        if (gameplayPaused)
            gameplaySource.Pause();
        else
            gameplaySource.UnPause();
    }

    public static void Play(GameSound sound)
    {
        if (Instance != null)
            Instance.PlayInternal(sound);
    }

    private void PlayInternal(GameSound sound)
    {
        AudioClip clip = GetClip(sound);

        if (clip == null)
            return;

        bool notification = IsNotification(sound);

        if (!notification && Time.timeScale <= 0f)
            return;

        if (sound == GameSound.Reflect)
        {
            if (Time.time < nextReflectTime)
                return;

            nextReflectTime = Time.time + 0.1f;
        }

        if (sound == GameSound.TurretFire)
        {
            if (Time.time < nextTurretTime)
                return;

            nextTurretTime = Time.time + 0.05f;
        }

        AudioSource source = notification
            ? notificationSource
            : gameplaySource;

        float volume = notification
            ? notificationVolume
            : gameplayVolume;

        if (sound == GameSound.HazardExplosion)
            volume *= hazardExplosionVolume;

        source.PlayOneShot(clip, volume);
    }

    private bool IsNotification(GameSound sound)
    {
        return sound == GameSound.GameOver ||
               sound == GameSound.MissionComplete ||
               sound == GameSound.StageChange ||
               sound == GameSound.ExitOpen ||
               sound == GameSound.Pause ||
               sound == GameSound.Resume ||
               sound == GameSound.Click;
    }

    private AudioClip GetClip(GameSound sound)
    {
        switch (sound)
        {
            case GameSound.Hit: return hit;
            case GameSound.Dash: return dash;
            case GameSound.Heal: return heal;
            case GameSound.Speed: return speed;
            case GameSound.Shield: return shield;
            case GameSound.EffectEnd: return effectEnd;
            case GameSound.Reflect: return reflect;
            case GameSound.TurretFire: return turretFire;
            case GameSound.DeviceComplete: return deviceComplete;
            case GameSound.StageChange: return stageChange;
            case GameSound.ExitOpen: return exitOpen;
            case GameSound.MissionComplete: return missionComplete;
            case GameSound.GameOver: return gameOver;
            case GameSound.Pause: return pause;
            case GameSound.Resume: return resume;
            case GameSound.Click: return click;
            case GameSound.HazardExplosion: return hazardExplosion;
            default: return null;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}