using UnityEngine;

//all game sounds in one place. Other scripts call AudioManager.Instance.PlayCash() etc.
//music speeds up near the end, the clock tick-tock loops for the last few seconds,
//and the music goes quiet while the anomaly sting plays.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    public AudioSource musicSource;          //the Music child (Loop + Play On Awake ticked)
    public float fastMusicSeconds = 15f;     //music speeds up below this
    public float fastMusicPitch = 1.25f;     //1 = normal speed

    [Header("Clock ticking")]
    public AudioSource tickSource;           //the Tick child (Loop ticked, Play On Awake unticked)
    public float tickSeconds = 30f;          //ticking starts below this

    [Header("Sound effects")]
    public AudioSource sfxSource;            //the SFX child (Play On Awake unticked)
    public AudioClip cash;
    public AudioClip oof;
    public AudioClip squish;

    [Header("Customer enters")]
    public AudioClip customerEnter;

    [Header("Anomaly enters")]
    public AudioClip anomalyEnter;
    public float duckVolume = 0.1f;          //music volume while the sting plays
    public float fadeBackSeconds = 1.5f;     //how long the music takes to come back up

    float musicVolume;   //normal music volume, taken from the Music Audio Source
    float duckTimer;     //music stays quiet while this is above 0

    void Awake()
    {
        Instance = this;
        if (musicSource != null) musicVolume = musicSource.volume;
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    public void PlayCash() { Play(cash); }
    public void PlayOof() { Play(oof); }
    public void PlaySquish() { Play(squish); }

    public void PlayCustomerEnter() { Play(customerEnter); }

    public void PlayAnomalyEnter()
    {
        if (anomalyEnter == null) return;
        Play(anomalyEnter);
        duckTimer = anomalyEnter.length;   //quiet for exactly as long as the sting
    }

    void Play(AudioClip clip)
    {
        if (clip != null && sfxSource != null) sfxSource.PlayOneShot(clip);
    }

    void Update()
    {
        //music ducking (unscaled time, so it still recovers while the shop is open)
        if (musicSource != null)
        {
            if (duckTimer > 0f)
            {
                duckTimer -= Time.unscaledDeltaTime;
                musicSource.volume = Mathf.MoveTowards(musicSource.volume, duckVolume, 4f * Time.unscaledDeltaTime);
            }
            else
            {
                float speed = fadeBackSeconds > 0f ? musicVolume / fadeBackSeconds : 100f;
                musicSource.volume = Mathf.MoveTowards(musicSource.volume, musicVolume, speed * Time.unscaledDeltaTime);
            }
        }

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        //game over: music and ticking stop
        if (gm.IsOver)
        {
            if (musicSource != null && musicSource.isPlaying) musicSource.Stop();
            if (tickSource != null && tickSource.isPlaying) tickSource.Stop();
            return;
        }

        if (musicSource != null)
            musicSource.pitch = gm.TimeLeft <= fastMusicSeconds ? fastMusicPitch : 1f;

        //tick-tock loops from tickSeconds until the end. Paused while the shop is open (the timer is frozen too).
        if (tickSource != null && gm.TimeLeft <= tickSeconds)
        {
            if (gm.ShopOpen) tickSource.Pause();
            else if (!tickSource.isPlaying) tickSource.Play();
        }
    }
}