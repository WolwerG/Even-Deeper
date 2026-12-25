using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
   private BoardManager m_Board;
   private Vector2Int m_CellPosition;

   public Vector2Int Cell => m_CellPosition;

   private bool m_IsGameOver;

   private bool m_IsMoving;

   private Vector3 m_MoveTarget;

   public float MoveSpeed = 5.0f;
   private Animator m_Animator;
   private SpriteRenderer m_SpriteRenderer;
   private SpriteBlink m_SpriteBlink;

   private void Awake()
    {
        m_Animator = GetComponent<Animator>();
        m_SpriteRenderer = GetComponent<SpriteRenderer>();
        m_SpriteBlink = GetComponent<SpriteBlink>();
    }

    public void Blink()
    {
        m_SpriteBlink?.Blink();
    }


   public void Spawn(BoardManager boardManager, Vector2Int cell)
   {
       m_Board = boardManager;
       MoveTo(cell, true);
   }
  
   public void MoveTo(Vector2Int cell, bool immediate)
   {
       m_CellPosition = cell;
       
       if (immediate)
        {
            m_IsMoving = false;
            transform.position = m_Board.CellToWorld(m_CellPosition); 
        }
        else
        {
            m_IsMoving = true;
            m_MoveTarget = m_Board.CellToWorld(m_CellPosition);
            SFXManager.Instance?.Play(SFXType.Footstep);
        }

        m_Animator.SetBool("Moving", m_IsMoving);

   }

   public void GameOver()
    {
        m_IsGameOver = true;
    }

    public void Init()
    {
        m_IsGameOver = false;
    }

    private void Update()
    {
        if (PauseMenuManager.IsPaused) return;
        
        if (m_IsGameOver)
        {
            if (Keyboard.current.enterKey.wasPressedThisFrame)
            {
                GameManager.Instance.StartNewGame();
            }
            return;
        }

        if (m_IsMoving)
        {
            transform.position = Vector3.MoveTowards(transform.position, m_MoveTarget, MoveSpeed * Time.deltaTime);

            if (transform.position == m_MoveTarget)
            {
                m_IsMoving = false;
                m_Animator.SetBool("Moving", false);
                var cellData = m_Board.GetCellData(m_CellPosition);
                if (cellData.ContainedObject != null)
                    cellData.ContainedObject.PlayerEntered();
            }
            return;

        }

        Vector2Int newCellTarget = m_CellPosition;
        bool hasMoved = false;

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            newCellTarget.y += 1;
            hasMoved = true;
        }

        else if (Keyboard.current.downArrowKey.wasPressedThisFrame)
       {
           newCellTarget.y -= 1;
           hasMoved = true;
       }

       else if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
       {
           newCellTarget.x += 1;
           hasMoved = true;
           m_SpriteRenderer.flipX = false;
       }

       else if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
       {
           newCellTarget.x -= 1;
           hasMoved = true;
           m_SpriteRenderer.flipX = true;
       }

       if (hasMoved)
        {
            BoardManager.CellData cellData = m_Board.GetCellData(newCellTarget);

            if (cellData != null && cellData.Passable)
            {
                GameManager.Instance.TurnManager.Tick();
                
                if (cellData.ContainedObject == null)
                {
                    MoveTo(newCellTarget, false);
                }
                else if (cellData.ContainedObject.PlayerWantsToEnter())
                {
                    MoveTo(newCellTarget, false);
                }
                else
                {
                    m_Animator.SetTrigger("Attack");
                }
            }
        }

    }
    

}