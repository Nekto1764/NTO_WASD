using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [SerializeField] private AudioClip ambientSwamp;
    [SerializeField] private AudioClip buildPlace;
    [SerializeField] private AudioClip trainComplete;
    [SerializeField] private AudioClip resourceDeposit;
    [SerializeField] private AudioClip unitCommand;
    [SerializeField] private AudioClip unitDeath;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField] private AudioClip buildingDestroy;
    [SerializeField] private AudioClip victory;
    [SerializeField] private AudioClip uiClick;
    [SerializeField] private AudioClip uiError;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject go = new GameObject("AudioManager");
        go.AddComponent<AudioManager>();
        DontDestroyOnLoad(go);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        EnsureSources();
        LoadClips();
    }

    private void Start()
    {
        PlayMusic(ambientSwamp, 0.03f);
    }

    private void EnsureSources()
    {
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }
    }

    private void LoadClips()
    {
        if (ambientSwamp == null) ambientSwamp = Resources.Load<AudioClip>("Audio/Music/ambient_swamp");
        if (buildPlace == null) buildPlace = Resources.Load<AudioClip>("Audio/SFX/build");
        if (buildPlace == null) buildPlace = Resources.Load<AudioClip>("Audio/SFX/build_place");
        if (trainComplete == null) trainComplete = Resources.Load<AudioClip>("Audio/SFX/train_completed");
        if (resourceDeposit == null) resourceDeposit = Resources.Load<AudioClip>("Audio/SFX/resource_deposit");
        if (unitCommand == null) unitCommand = Resources.Load<AudioClip>("Audio/SFX/unit_command");
        if (unitDeath == null) unitDeath = Resources.Load<AudioClip>("Audio/SFX/unit death");
        if (enemyDeath == null) enemyDeath = Resources.Load<AudioClip>("Audio/SFX/enemy death");
        if (buildingDestroy == null) buildingDestroy = Resources.Load<AudioClip>("Audio/SFX/destroy");
        if (victory == null) victory = Resources.Load<AudioClip>("Audio/SFX/victory");
        if (uiClick == null) uiClick = Resources.Load<AudioClip>("Audio/UI/ui_click");
        if (uiError == null) uiError = Resources.Load<AudioClip>("Audio/UI/ui_error");
    }

    public void PlayMusic(AudioClip clip, float volume = 1f)
    {
        if (clip == null || musicSource == null)
        {
            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            musicSource.volume = Mathf.Clamp01(volume);
            return;
        }

        musicSource.clip = clip;
        musicSource.volume = Mathf.Clamp01(volume);
        musicSource.Play();
    }

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip == null || sfxSource == null)
        {
            return;
        }

        sfxSource.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    public void PlayBuildPlace() => PlaySfx(buildPlace, 0.8f);
    public void PlayTrainComplete() => PlaySfx(trainComplete, 0.8f);
    public void PlayResourceDeposit() => PlaySfx(resourceDeposit, 0.45f);
    public void PlayUnitCommand() => PlaySfx(unitCommand, 0.35f);
    public void PlayUnitDeath() => PlaySfx(unitDeath, 0.75f);
    public void PlayEnemyDeath() => PlaySfx(enemyDeath, 0.75f);
    public void PlayBuildingDestroy() => PlaySfx(buildingDestroy, 0.9f);
    public void PlayVictory() => PlaySfx(victory, 0.85f);
    public void PlayUiClick() => PlaySfx(uiClick, 0.6f);
    public void PlayUiError() => PlaySfx(uiError, 0.6f);
}
