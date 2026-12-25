using System.Transactions;
using UnityEngine;

public class Enemy : CellObject
{
    public int Health = 3;
    public float MoveSpeed = 5.0f;

    private int m_CurrentHealth;

    private Animator m_Animator;

    private bool m_IsMoving;
    private Vector3 m_MoveTarget;

    private CellObject m_CoveredObject;

    private void Update()
    {
        if (!m_IsMoving) return;

        transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);

        if (transform.position == m_MoveTarget)
        {
            m_IsMoving = false;
            m_Animator.SetBool("Moving", false);
        }
    }

    private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        GameManager.Instance.TurnManager.OnTick += TurnHappened;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null && GameManager.Instance.TurnManager != null)
        {
            GameManager.Instance.TurnManager.OnTick -= TurnHappened;
        }

        if (m_CoveredObject != null)
        {
            Destroy(m_CoveredObject.gameObject);
        }
    }

    public override void Init(Vector2Int coord)
    {
        base.Init(coord);
        m_CurrentHealth = Health;
    }

    public override bool PlayerWantsToEnter()
    {
        m_CurrentHealth -= 1;

        if (m_CurrentHealth <=0)
        {
            CameraShake.Instance?.Shake(ShakeType.EnemyDeath);
            Die();
        }
        else
        {
            CameraShake.Instance?.Shake(ShakeType.EnemyHit);
        }
        return false;
    }

    void Die()
    {
        SFXManager.Instance?.Play(SFXType.EnemyDeath);
        var currentCell = GameManager.Instance.BoardManager.GetCellData(m_Cell);
        if (currentCell != null && currentCell.ContainedObject == this)
        {
            currentCell.ContainedObject = m_CoveredObject;
            m_CoveredObject = null;
        }

        GameManager.Instance.TurnManager.OnTick -= TurnHappened;
        m_IsMoving = false;
        m_Animator.SetBool("Moving", false);

        m_Animator.ResetTrigger("Attack");
        m_Animator.SetTrigger("Death");

    }


    public void FinishDeath()
    {
        Destroy(gameObject);
    }

    bool MoveTo(Vector2Int coord)
    {
        var board = GameManager.Instance.BoardManager;
        var targetCell = board.GetCellData(coord);

        if (targetCell == null
            || !targetCell.Passable)
        {
            return false;
        }

        if (targetCell.ContainedObject != null && !(targetCell.ContainedObject is FoodObject))
        {
            return false;
        }

        //remove eney from current cell
        var currentCell = board.GetCellData(m_Cell);
        currentCell.ContainedObject = m_CoveredObject;

        //add it to the next cell
        m_CoveredObject = targetCell.ContainedObject;
        targetCell.ContainedObject = this;
        m_Cell = coord;
        m_MoveTarget = board.CellToWorld(coord);
        m_IsMoving = true;
        m_Animator.SetBool("Moving", true);

        return true;
    }

    void TurnHappened()
    {
        //We added a public property that return the player current cell!
        var playerCell = GameManager.Instance.PlayerController.Cell;

        int xDist = playerCell.x - m_Cell.x;
        int yDist = playerCell.y - m_Cell.y;

        int absXDist = Mathf.Abs(xDist);
        int absYDist = Mathf.Abs(yDist);

        if ((xDist == 0 && absYDist == 1)
            ||(yDist == 0 && absXDist == 1))
        {
            //we are adjacent to te player, attack!
            GameManager.Instance.ChangeFood(-3);
            GameManager.Instance.PlayerController.Blink();
            CameraShake.Instance?.Shake(ShakeType.PlayerHit);
            m_Animator.SetTrigger("Attack");

        }
        else
        {
            if (absXDist > absYDist)
            {
                if (!TryMoveInX(xDist))
                {
                    //if our move was not succesful (so no move and not attack)
                    //we try to move along Y
                    TryMoveInY(yDist);

                }
            }
            else
            {
                if (!TryMoveInY(yDist))
                {
                    TryMoveInX(xDist);
                }
            }
        }
    }

    bool TryMoveInX(int xDist)
    {
        //try to get closer in x

        //player to our right
        if (xDist > 0)
        {
            return MoveTo(m_Cell + Vector2Int.right);
        }

        //player to our left
        return MoveTo(m_Cell + Vector2Int.left);

    }

    bool TryMoveInY(int yDist)
    {
        //try to get closer in y

        //player on top
        if (yDist > 0)
        {
            return MoveTo(m_Cell + Vector2Int.up);
        }

        //player below
        return MoveTo(m_Cell + Vector2Int.down);
    }

    
    
}
