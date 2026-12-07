using UnityEngine;

public abstract class BaseEnemy : BaseCharacter
{
    [Header("Detecção (Raycast 2D)")]
    [SerializeField] protected float m_SightRange = 8f;
    [SerializeField] protected Vector2 m_RayOriginOffset = new Vector2(0f, 0.8f);
    [SerializeField] protected string m_PlayerTag = "Player";
    [SerializeField] protected LayerMask m_RaycastLayers;

    protected Player m_Player;

    protected override void Setup()
    {
        Health = MaxHealth;
        m_Player = FindFirstObjectByType<Player>();
        OnEnemySetup();
    }

    protected virtual void OnEnemySetup() { }

    protected override void UpdateLogic()
    {
        if (CanWalk())
        {
            Walk();
        }
    }
    
    /// Lança um Physics2D.Raycast na direção horizontal atual.
    /// Retorna true apenas se o primeiro objeto atingido dentro do alcance tiver a tag do Player.
    /// Obstáculos nas m_RaycastLayers bloqueiam o raio antes de chegar ao Player.
    
    protected virtual bool CanSeePlayer(out RaycastHit2D hit)
    {
        Vector2 origin = (Vector2)transform.position + m_RayOriginOffset;
        int dirX = FacingDirection >= 0 ? 1 : -1;
        Vector2 direction = new Vector2(dirX, 0f);

        hit = Physics2D.Raycast(origin, direction, m_SightRange, m_RaycastLayers);
        Debug.DrawRay(origin, direction * m_SightRange, hit.collider != null ? Color.green : Color.red);

        if (hit.collider == null) return false;

        return hit.collider.CompareTag(m_PlayerTag);
    }

    protected bool HasLineOfSightToPlayer()
    {
        return CanSeePlayer(out _);
    }

    protected override void DieLogic()
    {
        GameplayManager.OnEnemyDied?.Invoke();
    }
}
