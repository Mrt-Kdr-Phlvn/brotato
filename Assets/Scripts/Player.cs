using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class Player : MonoBehaviour
{
    // Singleton yapısı: Diğer scriptlerin Player.Instance yazarak ulaşmasını sağlar
    public static Player Instance;

    [SerializeField] TextMeshProUGUI healthText;
    [SerializeField] TextMeshProUGUI goldText;
    public int gold = 0; 
    [SerializeField] float moveSpeed = 6;

    Animator anim;
    Rigidbody2D rb;
    
    public int maxHealth = 100;
    public int currentHealth;

    bool dead = false;

    float moveHorizontal, moveVertical;
    Vector2 movement;
    int facingDirection = 1;

    [Header("Skill Settings (Dash/Q)")]
    [SerializeField] float dashForce = 20f;
    [SerializeField] float dashDuration = 0.2f; 
    [SerializeField] float skillCooldown = 3f;
    [SerializeField] float blastRadius = 3f;
    [SerializeField] int blastDamage = 60;
    [SerializeField] GameObject blastEffectPrefab;
    [SerializeField] Image cooldownImage; 

    [Header("Fireball Skill Settings (E)")]
    public FireballManager fireballManager;
    public bool hasFireballSkill = false;
    public float fireballDuration = 5f;
    public float fireballCooldown = 10f;
    private float fireballCooldownTimer = 0f;
    private bool isFireballActive = false;

    [Header("UI Elements")]
    [SerializeField] GameObject fireballSkillUI;
    [SerializeField] Image fireballCooldownImage;

    // --- YENİ EKLENEN VORTEX (R) DEĞİŞKENLERİ ---
    [Header("Vortex Skill Settings (R)")]
    public GameObject vortexPrefab; 
    public bool hasVortexSkill = false;
    public float vortexCooldown = 15f;
    public float vortexSearchRadius = 12f;
    private float vortexTimer = 0f;
    [SerializeField] GameObject vortexSkillUI; 
    [SerializeField] Image vortexCooldownImage;
    // --------------------------------------------

    float skillTimer;
    bool canUseSkill = true;
    bool isDashing = false;

    private void Awake()
    {
        // Singleton bağlantısını kuruyoruz
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        currentHealth = maxHealth;
        healthText.text = maxHealth.ToString();

        // Skill UI Başlangıç Kontrolleri
        if (fireballSkillUI != null) fireballSkillUI.SetActive(hasFireballSkill);
        if (vortexSkillUI != null) vortexSkillUI.SetActive(hasVortexSkill);
        
        UpdateGoldUI(); 
    }

    private void Update()
    {
        if (dead)
        {
            movement = Vector2.zero;
            anim.SetFloat("velocity", 0);
            return;
        }

        // Hareket Girdileri
        moveHorizontal = Input.GetAxisRaw("Horizontal");
        moveVertical = Input.GetAxisRaw("Vertical");
        movement = new Vector2(moveHorizontal, moveVertical).normalized;

        if (!isDashing)
        {
            anim.SetFloat("velocity", movement.magnitude);
        }

        // Yön Çevirme
        if (movement.x != 0)
        {
            facingDirection = movement.x > 0 ? 1 : -1;
        }
        transform.localScale = new Vector2(facingDirection, 1);

        // Yetenek Kontrolleri
        HandleDashInput();
        HandleFireballInput();
        HandleVortexInput(); // YENİ EKLENDİ
    }

    private void FixedUpdate()
    {
        if (!isDashing)
        {
            rb.velocity = movement * moveSpeed;
        }
    }

    // --- DASH (Q) YETENEĞİ ---
    void HandleDashInput()
    {
        if (!canUseSkill)
        {
            skillTimer -= Time.deltaTime;
            if (cooldownImage != null)
                cooldownImage.fillAmount = skillTimer / skillCooldown;

            if (skillTimer <= 0) 
            {
                canUseSkill = true;
                if (cooldownImage != null) cooldownImage.fillAmount = 0;
            }
        }

        if (Input.GetKeyDown(KeyCode.Q) && canUseSkill && !dead)
        {
            ExecuteDash();
            if (cooldownImage != null) cooldownImage.fillAmount = 1;
        }
    }

    void ExecuteDash()
    {
        Vector2 dashDirection = movement != Vector2.zero ? movement : new Vector2(facingDirection, 0);

        isDashing = true;
        rb.velocity = dashDirection * dashForce; 
        Invoke("StopDash", dashDuration);

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, blastRadius);
        foreach (Collider2D enemyCollider in hitEnemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null) enemy.Hit(blastDamage);
        }

        canUseSkill = false;
        skillTimer = skillCooldown;
    }

    void StopDash() { isDashing = false; }

    // --- ALEV TOPU (E) YETENEĞİ ---
    void HandleFireballInput()
    {
        if (hasFireballSkill)
        {
            if (fireballCooldownImage != null && !fireballCooldownImage.gameObject.activeSelf)
            {
                fireballCooldownImage.gameObject.SetActive(true);
            }

            if (fireballCooldownTimer > 0)
            {
                fireballCooldownTimer -= Time.deltaTime;
                if (fireballCooldownImage != null)
                {
                    fireballCooldownImage.fillAmount = fireballCooldownTimer / fireballCooldown;
                }
            }
            else
            {
                if (fireballCooldownImage != null) fireballCooldownImage.fillAmount = 0;
            }

            if (Input.GetKeyDown(KeyCode.E) && fireballCooldownTimer <= 0 && !isFireballActive)
            {
                StartCoroutine(ActivateFireballSkill());
                fireballCooldownTimer = fireballCooldown;
                if (fireballCooldownImage != null) fireballCooldownImage.fillAmount = 1f;
            }
        }
        else
        {
            if (fireballCooldownImage != null) fireballCooldownImage.gameObject.SetActive(false);
        }
    }
    
    IEnumerator ActivateFireballSkill()
    {
        isFireballActive = true;
        if (fireballManager != null) fireballManager.SetupAndActivate(); 

        yield return new WaitForSeconds(fireballDuration);

        if (fireballManager != null) fireballManager.Deactivate(); 
        isFireballActive = false;
    }

    // --- YENİ: VORTEX / VAKUM (R) YETENEĞİ ---
    void HandleVortexInput()
    {
        if (!hasVortexSkill) return;

        if (vortexTimer > 0)
        {
            vortexTimer -= Time.deltaTime;
            if (vortexCooldownImage != null) vortexCooldownImage.fillAmount = vortexTimer / vortexCooldown;
        }
        else
        {
            if (vortexCooldownImage != null) vortexCooldownImage.fillAmount = 0;
        }

        if (Input.GetKeyDown(KeyCode.R) && vortexTimer <= 0)
        {
            Transform target = GetNearestEnemy();
            if (target != null)
            {
                Instantiate(vortexPrefab, target.position, Quaternion.identity);
                vortexTimer = vortexCooldown;
                if (vortexCooldownImage != null) vortexCooldownImage.fillAmount = 1f;
            }
        }
    }

    Transform GetNearestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        Transform nearest = null;
        float minDistance = vortexSearchRadius;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < minDistance)
            {
                minDistance = dist;
                nearest = enemy.transform;
            }
        }
        return nearest;
    }
    // -----------------------------------------

    // --- CAN VE HASAR SİSTEMİ ---
    public void IncreaseMaxHealth(int amount, int cost)
    {
        if (gold >= cost)
        {
            gold -= cost;
            maxHealth += amount;
            currentHealth += amount; 
            healthText.text = currentHealth.ToString();
            UpdateGoldUI();
        }
    }

    public void Heal(int healAmount, int cost)
    {
        if (gold >= cost && currentHealth < maxHealth)
        {
            gold -= cost;
            currentHealth += healAmount;
            if (currentHealth > maxHealth) currentHealth = maxHealth;

            healthText.text = currentHealth.ToString();
            UpdateGoldUI();
        }
    }

    public void Hit(int damage)
    {
        anim.SetTrigger("hit");
        currentHealth -= damage;
        healthText.text = Mathf.Clamp(currentHealth, 0, maxHealth).ToString();

        if (currentHealth <= 0) Die();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy != null) Hit(20);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Coin"))
        {
            int kazanilanPara = collision.gameObject.GetComponent<Coin>().deger;
            gold += kazanilanPara;
            UpdateGoldUI();
            Destroy(collision.gameObject);
        }
    }

    public void UpdateGoldUI()
    {
        if (goldText != null) goldText.text = "Altin: " + gold.ToString();
    }

    void Die()
    {
        dead = true;
        GameManager.instance.GameOver();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, blastRadius);
    }
}