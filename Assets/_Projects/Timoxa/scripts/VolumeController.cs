using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class VolumeController : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;

    private const string MusicKey = "musicVolume";
    private const string SfxKey = "sfxVolume";

    void Start()
    {
        float music = PlayerPrefs.GetFloat(MusicKey, 1f);
        float sfx = PlayerPrefs.GetFloat(SfxKey, 1f);

        musicSlider.SetValueWithoutNotify(music);
        sfxSlider.SetValueWithoutNotify(sfx);

        ApplyVolume(MusicKey, music);
        ApplyVolume(SfxKey, sfx);
    }

    private void OnEnable()
    {
        musicSlider.onValueChanged.AddListener(SetMusicVolume);
        sfxSlider.onValueChanged.AddListener(SetSfxVolume);
    }

    private void OnDisable()
    {
        musicSlider.onValueChanged.RemoveListener(SetMusicVolume);
        sfxSlider.onValueChanged.RemoveListener(SetSfxVolume);
    }

    public void SetMusicVolume(float value)
    {
        ApplyVolume(MusicKey, value);
        PlayerPrefs.SetFloat(MusicKey, value);
    }

    public void SetSfxVolume(float value)
    {
        ApplyVolume(SfxKey, value);
        PlayerPrefs.SetFloat(SfxKey, value);
    }

    private void ApplyVolume(string parameter, float value)
    {
        float decibels = value > 0f ? Mathf.Log10(value) * 20f : -80f;

        audioMixer.SetFloat(parameter, decibels);
    }

    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
    }
}