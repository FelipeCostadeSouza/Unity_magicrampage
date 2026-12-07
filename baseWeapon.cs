using UnityEngine;

public class BaseWeapon : MonoBehaviour
{
    [SerializeField] protected int m_Damage = 10;
    [SerializeField] protected float m_AttackCooldown = 1f;

    [SerializeField] protected GameObject m_Root;
    [SerializeField] protected SpriteRenderer m_SpriteRenderer;

    [Header("Disparo do Projétil")]
    [SerializeField] protected Projectile m_ProjectilePrefab;
    [SerializeField] protected float m_SpawnForwardOffset = 0.4f;

    protected float m_LastAttackTime = -Mathf.Infinity;
    protected BaseCharacter m_Owner;
    protected bool m_Active = false;

    public void SetOwner(BaseCharacter owner)
    {
        m_Owner = owner;
    }

    public void SetActive(bool value)
    {
        m_Active = value;
        if (m_Root != null)
        {
            m_Root.SetActive(value);
        }
    }

    public virtual bool CanUse()
    {
        if (m_Owner == null) return false;
        if (!m_Active) return false;
        if (m_ProjectilePrefab == null) return false;
        if (Time.time - m_LastAttackTime < m_AttackCooldown) return false;
        return true;
    }
    protected Projectile FireProjectile(
        float speed,
        int pierceCount = 0,
        float areaRadius = 0f,
        float maxRange = 0f,
        float rotationSpeed = 0f)
    {
        m_LastAttackTime = Time.time;

        int dirX = m_Owner.FacingDirection >= 0 ? 1 : -1;
        Vector3 chestPos = m_Owner.GetChestSpawnPosition();
        Vector3 spawnPos = new Vector3(
            chestPos.x + (dirX * m_SpawnForwardOffset),
            chestPos.y,
            chestPos.z
        );

        Projectile projectile = Instantiate(m_ProjectilePrefab, spawnPos, Quaternion.identity);
        projectile.Initialize(
            m_Owner,
            dirX,
            m_Damage,
            spawnPos,
            speed,
            pierceCount,
            areaRadius,
            maxRange,
            rotationSpeed
        );
        return projectile;
    }

    public virtual void Use()
    
}
