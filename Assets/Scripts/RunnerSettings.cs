using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class RunnerSettings : MonoBehaviour
{
    [SerializeField] private GameObject panel;
    [SerializeField] private RunnerAudio audioPlayer;
    [SerializeField] private Slider effects;
    [SerializeField] private Slider music;

    public bool IsOpen => panel.activeSelf;

    public void Open()
    {
        if (IsOpen) return;
        effects.SetValueWithoutNotify(audioPlayer.EffectsVolume);
        music.SetValueWithoutNotify(audioPlayer.MusicVolume);
        EventSystem.current?.SetSelectedGameObject(null);
        panel.SetActive(true);
    }

    public void Close()
    {
        if (!IsOpen) return;
        panel.SetActive(false);
        EventSystem.current?.SetSelectedGameObject(null);
        PlayerPrefs.Save();
    }
}
