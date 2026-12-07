using UnityEngine;

public abstract class BaseCharacter : MonoBehaviour
{
    [field: SerializeField] public string Name { get; protected set; }
    [field: SerializeField] public int MaxHealth { get; protected set; }
    public int Health { get; protected set; }
    public bool IsAlive { get; protected set; }

    [SerializeField] protected float m_Speed;
    [SerializeField] protected Animator m_Animator;
    [SerializeField] protected BaseWeapon[] m_Weapons;
    [SerializeField] protected Transform m_ChestPoint;

    public int FacingDirection { get; protected set; } = 1;

    protected Vector2 m_MovementDirection;
    protected BaseWeapon m_CurrentWeapon;

    public virtual Vector3 GetChestSpawnPosition()
    {
        if (m_ChestPoint != null) return m_ChestPoint.position;
        return transform.position + new Vector3(0f, 0.8f, 0f);
    }

    public void Initialize()
    {
        IsAlive = true;

        for (int i = 0; i < m_Weapons.Length; i++)
        {
            if (m_Weapons[i] != null)
            {
                m_Weapons[i].SetOwner(this);
            }
        }

        Setup();
    }
    protected abstract void Setup();

    protected void Update()
    {
        if (!IsAlive) return;
        UpdateLogic();
    }
    protected abstract void UpdateLogic();

    protected abstract bool CanWalk();
    protected abstract void Walk();

    public virtual void Attack()
    {
        if (m_CurrentWeapon == null) return;
        if (!CanAttack()) return;

        m_CurrentWeapon.Use();
    }
    protected virtual bool CanAttack()
    {
        if (m_CurrentWeapon == null) return false;
        return m_CurrentWeapon.CanUse();
    }

    protected virtual bool CanTakeDamage()
    {
        return IsAlive;
    }
    public virtual void TakeDamage(int damage)
    {
        if (!CanTakeDamage()) return;

        Health -= damage;
        if (m_Animator != null)
        {
            m_Animator.SetTrigger("Hit");
        }
        print($"{Name} took {damage} damage, remaining health: {Health}");
        if (Health <= 0)
        {
            Die();
        }
    }

    protected void Die()
    {
        if (!IsAlive) return;
        IsAlive = false;

        DieLogic();

        foreach (var weapon in m_Weapons)
        {
            if (weapon != null)
            {
                weapon.SetActive(false);
            }
        }

        if (m_Animator != null)
        {
            m_Animator.SetBool("Dead", true);
        }
        Destroy(gameObject, 5f);
    }
    protected abstract void DieLogic();
}
