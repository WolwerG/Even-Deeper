using UnityEngine;

public class SpriteBlink : MonoBehaviour
{
    [SerializeField]
    private float blinkDecaySpeed = 10f;

    private SpriteRenderer[] m_Renderers;
    private MaterialPropertyBlock m_PropertybBlock;
    private float m_BlinkFactor;

    private void Awake()
    {
        m_Renderers = GetComponentsInChildren<SpriteRenderer>();
        m_PropertybBlock = new MaterialPropertyBlock();
    }

    public void Blink()
    {
        m_BlinkFactor = 1f;
        ApplyBlinkFactor();
    }

    private void Update()
    {
        if (m_BlinkFactor <= 0f) return;

        m_BlinkFactor = Mathf.Lerp(m_BlinkFactor, 0f, Time.deltaTime * blinkDecaySpeed);

        if (m_BlinkFactor < 0.01f)
        {
            m_BlinkFactor = 0f;
        }

        ApplyBlinkFactor();
    }

    private void ApplyBlinkFactor()
    {
        foreach (var renderer in m_Renderers)
        {
            renderer.GetPropertyBlock(m_PropertybBlock);
            m_PropertybBlock.SetFloat("_BlinkFactor", m_BlinkFactor);
            renderer.SetPropertyBlock(m_PropertybBlock);
        }
    }
}
