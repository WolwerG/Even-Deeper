using UnityEngine;

 public enum ShakeType
    {
        PlayerHit, EnemyHit, EnemyDeath, WallHit, WallBreak
    }

    [System.Serializable]
    public struct ShakePreset
    {
        public float Duration;
        public float Magnitude;
    }

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance
    {
        get; private set;
    }

    [Header("Global Setting")]
    [Range(0f, 2f)] public float GlobalIntensity = 1f;
    public ShakePreset PlayerHit = new ShakePreset { Duration = 0.2f, Magnitude = 0.2f};
    public ShakePreset EnemyHit = new ShakePreset { Duration = 0.1f, Magnitude = 0.08f};
    public ShakePreset EnemyDeath = new ShakePreset { Duration = 0.2f, Magnitude = 0.18f};
    public ShakePreset WallHit = new ShakePreset { Duration = 0.08f, Magnitude = 0.05f};
    public ShakePreset WallBreak = new ShakePreset { Duration = 0.18f, Magnitude = 0.15f};

   

    public void Shake(ShakeType type)
    {
        ShakePreset preset = type switch
        {
            ShakeType.PlayerHit => PlayerHit,
            ShakeType.EnemyHit => EnemyHit,
            ShakeType.EnemyDeath => EnemyDeath,
            ShakeType.WallHit => WallHit,
            ShakeType.WallBreak => WallBreak,
            _                   => EnemyHit
        };

        Shake(preset.Duration, preset.Magnitude * GlobalIntensity);

    }

    private Vector3 m_OriginalPos;
    private float m_ShakeDuration;
    private float m_ShakeTimer;
    private float m_ShakeMagnitude;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(this);
            return;
        }
        Instance = this;

    }

    public void Shake(float duration, float magnitude)
    {
        if (duration <= 0f || magnitude <= 0f) return;

        if (m_ShakeTimer <= 0f)
        {
            m_OriginalPos = transform.localPosition;
        }

        m_ShakeDuration = Mathf.Max(m_ShakeDuration, duration);
        m_ShakeTimer = Mathf.Max(m_ShakeTimer, duration);
        m_ShakeMagnitude = Mathf.Max(m_ShakeMagnitude, magnitude);
    }

    private void Update()
    {
        if (m_ShakeTimer > 0f)
        {
            float progress = m_ShakeTimer / m_ShakeDuration;
            float currentMagnitude = m_ShakeMagnitude * progress;

            Vector2 offset = Random.insideUnitCircle * currentMagnitude;
            transform.localPosition = m_OriginalPos + new Vector3(offset.x, offset.y, 0f);

            m_ShakeTimer -= Time.deltaTime;

            if (m_ShakeTimer <= 0f)
            {
                transform.localPosition = m_OriginalPos;
                m_ShakeDuration = 0f;
                m_ShakeMagnitude = 0f;
            }
        }
    }
}
