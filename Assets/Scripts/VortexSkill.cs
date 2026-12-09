using UnityEngine;

public class VortexSkill : MonoBehaviour
{
    public float pullForce = 22f;
    public float radius = 5f;
    public float duration = 2.5f;

    void Start()
    {
        Destroy(gameObject, duration);
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        // Büyüme efekti
        transform.localScale = Vector3.Lerp(transform.localScale, Vector3.one * (radius/3), Time.deltaTime * 5f);

        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, radius);
        foreach (Collider2D col in colliders)
        {
            if (col.CompareTag("Enemy"))
            {
                Vector2 direction = (transform.position - col.transform.position);
                if (direction.magnitude > 0.2f)
                {
                    col.transform.position += (Vector3)direction.normalized * pullForce * Time.deltaTime;
                }
            }
        }
    }
}