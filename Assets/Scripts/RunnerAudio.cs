using UnityEngine;

public sealed class RunnerAudio : MonoBehaviour
{
    public enum Cue { Step, Lane, Jump, Land, Slide, Coin, Signal, Impact, Button, PracticeClear }

    [Header("Nguồn phát")]
    [SerializeField] private AudioSource effects;
    [SerializeField] private AudioSource music;
    [Header("Bước chân và di chuyển")]
    [SerializeField] private AudioClip stepA;
    [SerializeField] private AudioClip stepB;
    [SerializeField] private AudioClip lane;
    [SerializeField] private AudioClip jump;
    [SerializeField] private AudioClip landing;
    [SerializeField] private AudioClip slide;
    [Header("Vật phẩm, giao diện và tín hiệu")]
    [SerializeField] private AudioClip coin;
    [SerializeField] private AudioClip signal;
    [SerializeField] private AudioClip impact;
    [SerializeField] private AudioClip button;
    [SerializeField] private AudioClip practiceClear;

    private const string EffectsKey = "Metro.Effects";
    private const string MusicKey = "Metro.Music";
    private bool alternateStep;
    private float lastSignal = -10f;

    public float EffectsVolume => effects.volume;
    public float MusicVolume => music.volume;

    private void Awake()
    {
        effects.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(EffectsKey, 0.78f));
        music.volume = Mathf.Clamp01(PlayerPrefs.GetFloat(MusicKey, 0.46f));
    }

    private void Start()
    {
        if (music.clip != null) music.Play();
    }

    public void SetEffectsVolume(float volume)
    {
        effects.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(EffectsKey, effects.volume);
    }

    public void SetMusicVolume(float volume)
    {
        music.volume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicKey, music.volume);
    }

    public void Play(Cue cue)
    {
        if (cue == Cue.Signal)
        {
            if (Time.unscaledTime - lastSignal < 1f) return;
            lastSignal = Time.unscaledTime;
        }
        if (cue == Cue.Step) alternateStep = !alternateStep;
        AudioClip clip = cue switch
        {
            Cue.Step => alternateStep ? stepA : stepB,
            Cue.Lane => lane,
            Cue.Jump => jump,
            Cue.Land => landing,
            Cue.Slide => slide,
            Cue.Coin => coin,
            Cue.Signal => signal,
            Cue.Impact => impact,
            Cue.Button => button,
            Cue.PracticeClear => practiceClear,
            _ => null
        };
        if (clip != null) effects.PlayOneShot(clip, cue == Cue.Step ? 0.58f : 1f);
    }

    public void PlayButton() => Play(Cue.Button);
}
