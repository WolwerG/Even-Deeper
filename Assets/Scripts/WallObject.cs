using UnityEngine;
using UnityEngine.Tilemaps;

public class WallObject : CellObject
{
    public Tile ObstacleTile;
    public int MaxHealth= 3;
    public Tile DamagedTile;

    private int m_HealthPoint;
    private Tile m_OriginalTile;

    public float HitShakeDuration = 0.08f;
    public float HitShakeMagnitude = 0.05f;
    public float BreakShakeDuration = 0.15f;
    public float BreakShakeMagnitude = 0.12f;
    public override void Init(Vector2Int cell)
    {
        base.Init(cell);

        m_HealthPoint = MaxHealth;

        m_OriginalTile = GameManager.Instance.BoardManager.GetCellTile(cell);
        GameManager.Instance.BoardManager.SetCellTile(cell, ObstacleTile);
    }
    
    public override bool PlayerWantsToEnter()
    {
        m_HealthPoint -= 1;
        if (DamagedTile != null)
        {
            GameManager.Instance.BoardManager.SetCellTile(m_Cell, DamagedTile);
        }

        if (m_HealthPoint > 0)
        
        {
        SFXManager.Instance?.Play(SFXType.WallHit);
        return false;
        }

        SFXManager.Instance?.Play(SFXType.WallHit);
        CameraShake.Instance?.Shake(ShakeType.WallBreak);
        GameManager.Instance.BoardManager.SetCellTile(m_Cell, m_OriginalTile);
        Destroy(gameObject);
        return true;

    }
}
