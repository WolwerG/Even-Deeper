using UnityEngine;

public enum SFXType
{
    Footstep, EnemyDeath, WallHit, WallBreak, FoodPickup
}

[System.Serializable]
public struct SFXPreset
{
    public AudioClip CLip;
    [Range(0f, 1f)] public float Volume;
}

[RequireComponent(typeof(AudioSource))]
public class SFXManager : MonoBehaviour
{
    public static SFXManager Instance
    {
        get;
        private set;
    }

    [Header("SFX Presets")]
public SFXPreset Footstep = new SFXPreset
{
    Volume = 0.7f
};

public SFXPreset EnemyDeath = new SFXPreset
{
    Volume = 1f
};

public SFXPreset Wallhit = new SFXPreset
{
    Volume = 0.9f
};

public SFXPreset WallBreak = new SFXPreset
{
    Volume = 1f
};

public SFXPreset FoodPickup = new SFXPreset
{
    Volume = 0.6f
};

private AudioSource m_AudioSource;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        m_AudioSource = GetComponent<AudioSource>();
        m_AudioSource.playOnAwake = false;
        m_AudioSource.loop = false;
    }

    public void Play(SFXType type)
    {
        SFXPreset preset = type switch
        {
            SFXType.Footstep => Footstep,
            SFXType.EnemyDeath => EnemyDeath,
            SFXType.WallHit => Wallhit,
            SFXType.WallBreak => WallBreak,
            SFXType.FoodPickup => FoodPickup,
            _ => default
        };

        if (preset.CLip == null) return;

        m_AudioSource.PlayOneShot(preset.CLip, preset.Volume);
    }
}