using UnityEngine;

public class Sword : BaseWeapon
{
    [Header("Configuração da Espada")]
    [SerializeField] private int m_PierceCount = 3;
    [SerializeField] private float m_RotationSpeed = 0f;

    public override void Use()
    {
        // Em Sword.Use()
        if (!CanUse()) return;
        FireProjectile(
            speed: m_ProjectileSpeed,
            pierceCount: m_PierceCount,
            rotationSpeed: m_RotationSpeed
        );
    }

}
