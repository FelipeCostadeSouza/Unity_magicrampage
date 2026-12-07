using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float m_Speed = 12f;
    [SerializeField] private float m_MaxLifetime = 3f;

    [SerializeField] private int m_PierceCount = 0;

    [SerializeField] private float m_MaxRange = 0f;
    [SerializeField] private bool m_ExplodeOnMaxRange = true;
    [SerializeField] private float m_RotationSpeed = 0f;

    [SerializeField] private float m_AreaRadius = 0f;

    [SerializeField] private LayerMask m_DamageableLayers;
    [SerializeField] private LayerMask m_SolidObstacleLayers;

    private int m_DirectionX = 1;
    private int m_Damage;
    private BaseCharacter m_Owner;
    private float m_FixedY;
    private int m_RemainingPierces;
    private readonly HashSet<Collider2D> m_AlreadyHit = new HashSet<Collider2D>();

    public void Initialize(BaseCharacter owner, int directionX, int damage, Vector3 spawnPosition)
    {
        m_Owner = owner;
        m_DirectionX = directionX >= 0 ? 1 : -1;
        m_Damage = damage;
        m_RemainingPierces = m_PierceCount;

        transform.position = spawnPosition;
        m_FixedY = spawnPosition.y;
        private float m_StartX;
        m_StartX = spawnPosition.x;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * m_DirectionX;
        transform.localScale = scale;

        Destroy(gameObject, m_MaxLifetime);
    }

    private void Update()
    {
        Vector3 pos = transform.position;
        pos.x += m_DirectionX * m_Speed * Time.deltaTime;
        pos.y = m_FixedY;
        transform.position = pos;

        if (m_RotationSpeed != 0f)
        {
            transform.Rotate(0f, 0f, -m_RotationSpeed * m_DirectionX * Time.deltaTime);
        }

        if (m_MaxRange > 0f && Mathf.Abs(transform.position.x - m_StartX) >= m_MaxRange)
        {
            if (m_AreaRadius > 0f && m_ExplodeOnMaxRange)
            {
                ApplyAreaDamage(transform.position);
            }
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (m_Owner != null && other.transform.IsChildOf(m_Owner.transform)) return;
        if (m_AlreadyHit.Contains(other)) return;

        int otherLayerBit = 1 << other.gameObject.layer;
        bool isSolidObstacle = (m_SolidObstacleLayers.value & otherLayerBit) != 0;
        bool isDamageable = (m_DamageableLayers.value & otherLayerBit) != 0;

        if (!isSolidObstacle && !isDamageable) return;

        m_AlreadyHit.Add(other);

        if (m_AreaRadius > 0f)
        {
            ApplyAreaDamage(transform.position);
            Destroy(gameObject);
            return;
        }

        if (isDamageable && other.TryGetComponent<BaseCharacter>(out var targetCharacter))
        {
            targetCharacter.TakeDamage(m_Damage);

            if (m_RemainingPierces > 0)
            {
                m_RemainingPierces--;
                return; // Continua voando em linha reta
            }
        }

        Destroy(gameObject);
    }

    private void ApplyAreaDamage(Vector3 center)
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(center, m_AreaRadius, m_DamageableLayers);
        HashSet<BaseCharacter> damagedCharacters = new HashSet<BaseCharacter>();

        foreach (var hit in hits)
        {
            if (m_Owner != null && hit.transform.IsChildOf(m_Owner.transform)) continue;

            if (hit.TryGetComponent<BaseCharacter>(out var character) && damagedCharacters.Add(character))
            {
                character.TakeDamage(m_Damage);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (m_AreaRadius > 0f)
        {
            Gizmos.color = new Color(1f, 0.4f, 0f, 0.35f);
            Gizmos.DrawWireSphere(transform.position, m_AreaRadius);
        }
    }
}
