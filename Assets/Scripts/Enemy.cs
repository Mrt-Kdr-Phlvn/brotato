using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] int maxHealth = 100;
    [SerializeField] float speed = 2f;

    [Header("Charger Settings")]
    [SerializeField] bool isCharger;
    [SerializeField] float distanceToCharge = 5f;
    [SerializeField] float chargeSpeed = 12f;
    [SerializeField] float prepareTime = 1.5f; // Bir tık hızlandırdım, daha heyecanlı olur
    [SerializeField] GameObject coinPrefab;

    private int currentHealth;
    private float defaultSpeed; // Orijinal hızı saklamak için

    bool isCharging = false;
    bool isPreparingCharge = false;

    Animator anim;
    Transform target;

    private void Start()
    {
        currentHealth = maxHealth;
        defaultSpeed = speed; // Başlangıç hızını kaydet
        
        // Player.Instance kullanarak daha performanslı hedef bulma
        if (Player.Instance != null)
            target = Player.Instance.transform;
            
        anim = GetComponent<Animator>();
    }

    private void Update()
    {
        // Dalga bitmişse veya hedef yoksa hareket etme
        if (WaveManager.Instance != null && !WaveManager.Instance.WaveRunning()) return;
        if (target == null) return;

        // Şarj (Hazırlık) aşamasındayken durup beklemesi için
        if (isPreparingCharge) return;

        HandleMovement();
        
        if (isCharger)
        {
            HandleChargerLogic();
        }
    }

    void HandleMovement()
    {
        Vector3 direction = target.position - transform.position;
        direction.Normalize();

        // Hareket
        transform.position += direction * speed * Time.deltaTime;

        // Karakterin yönüne göre düşmanı çevirme
        var playerToTheRight = target.position.x > transform.position.x;
        transform.localScale = new Vector2(playerToTheRight ? -1 : 1, 1);
    }

    void HandleChargerLogic()
    {
        // Mesafe kontrolü ve hücum başlatma
        if (!isCharging && !isPreparingCharge && 
            Vector2.Distance(transform.position, target.position) < distanceToCharge)
        {
            isPreparingCharge = true;
            // Hazırlık animasyonu varsa buraya eklenebilir
            Invoke("StartCharging", prepareTime);
        }
    }

    void StartCharging()
    {
        isPreparingCharge = false;
        isCharging = true;
        speed = chargeSpeed;
        
        // Hücum süresi sınırlı olsun (Örn: 2 saniye sonra yorulsun ve yavaşlasın)
        Invoke("ResetCharge", 2f);
    }

    void ResetCharge()
    {
        isCharging = false;
        speed = defaultSpeed;
    }

    public void Hit(int damage)
    {
        currentHealth -= damage;
        
        if (anim != null)
            anim.SetTrigger("hit");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (coinPrefab != null)
        {
            Instantiate(coinPrefab, transform.position, Quaternion.identity);
        }
        
        Destroy(gameObject);
    }
}