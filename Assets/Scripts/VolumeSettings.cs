using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    private const string MASTER_KEY = "MasterVolume";
    private const string BGM_KEY = "BGMVolume";
    private const string SFX_KEY = "SFXVolume";

    private void Start()
    {
        LoadVolume();
    }

    public void SetMasterVolume(float value)
    {
        SetAndSaveVolume(MASTER_KEY, value);
    }

    public void SetBGMVolume(float value)
    {
        SetAndSaveVolume(BGM_KEY, value);
    }

    public void SetSFXVolume(float value)
    {
        SetAndSaveVolume(SFX_KEY, value);
    }

    private void ApplyMixerVolume(string key, float value)
    {
        if (audioMixer == null)
        {
            Debug.LogError("Audio Mixer Kosong");
            return;
        } 


        float dB = Mathf.Log10(Mathf.Clamp(value, 0.0001f, 1f)) * 20f;
        bool ok = audioMixer.SetFloat(key, dB);
        Debug.Log($"{key} = {value:F2} ({dB:F1} dB) | Masuk ke mixer: {ok}");
    }

    private void SetAndSaveVolume(string key, float value)
    {
        ApplyMixerVolume(key, value);
        PlayerPrefs.SetFloat(key, value);
        PlayerPrefs.Save();
    }

    public void LoadVolume()
    {
        float master = PlayerPrefs.GetFloat(MASTER_KEY, 1f);
        float bgm = PlayerPrefs.GetFloat(BGM_KEY, 1f);
        float sfx = PlayerPrefs.GetFloat(SFX_KEY, 1f);

        if (masterSlider != null) masterSlider.SetValueWithoutNotify(master);
        if (bgmSlider != null) bgmSlider.SetValueWithoutNotify(bgm);
        if(sfxSlider != null) sfxSlider.SetValueWithoutNotify(sfx);

        ApplyMixerVolume(MASTER_KEY, master);
        ApplyMixerVolume(BGM_KEY, bgm);
        ApplyMixerVolume(SFX_KEY, sfx);

    }
}