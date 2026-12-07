using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [SerializeField] private Transform m_Target;
    [SerializeField] private float m_SmoothSpeed = 8f;
    [SerializeField] private Vector2 m_Offset = new Vector2(0f, 1f);

    [Header("Limites do Mapa (Opcional)")]
    [SerializeField] private bool m_UseBounds = false;
    [SerializeField] private Vector2 m_MinBounds;
    [SerializeField] private Vector2 m_MaxBounds;

    private float m_FixedZ;

    private void Awake()
    {
        m_FixedZ = transform.position.z;

        if (m_Target == null)
        {
            Player player = FindFirstObjectByType<Player>();
            if (player != null)
            {
                m_Target = player.transform;
            }
        }
    }

    private void LateUpdate()
    {
        if (m_Target == null) return;

        float desiredX = m_Target.position.x + m_Offset.x;
        float desiredY = m_Target.position.y + m_Offset.y;

        if (m_UseBounds)
        {
            desiredX = Mathf.Clamp(desiredX, m_MinBounds.x, m_MaxBounds.x);
            desiredY = Mathf.Clamp(desiredY, m_MinBounds.y, m_MaxBounds.y);
        }

        Vector3 desiredPosition = new Vector3(desiredX, desiredY, m_FixedZ);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, m_SmoothSpeed * Time.deltaTime);
    }
}
