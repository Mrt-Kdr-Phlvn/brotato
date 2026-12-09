using UnityEngine;

public class Fireball : MonoBehaviour
{
    public int damage = 25;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Konsola neye çarptığını yazdır (Test için)
        Debug.Log("Alev topu şuna çarptı: " + collision.gameObject.name);

        if (collision.CompareTag("Enemy"))
        {
            Enemy enemy = collision.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.Hit(damage);
                Debug.Log("Düşmana hasar verildi!");
            }
        }
    }
}