using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    Player player;
    GunManager gunManager;

    [Header("Max Can Geliştirme Ayarları")]
    public int maxHealthCost = 50;
    public int maxHealthAmount = 20;
    public int maxHealthPriceIncrease = 25;
    public TextMeshProUGUI maxHealthText;

    [Header("Silah Satın Alma Ayarları")]
    public int gunCost = 50;
    public int gunPriceIncrease = 50;
    public TextMeshProUGUI gunPriceText;

    [Header("Can Yenileme (Heal) Ayarları")]
    public int healCost = 10;
    public int healAmount = 20;

    [Header("Fireball Shop Settings")]
    public int fireballUnlockCost = 100;
    public int fireballUpgradeCost = 50;
    public TextMeshProUGUI fireballButtonText;

    // UI Panelini açmak için referans
    [Header("Skill UI Settings")]
    public GameObject fireballSkillUIPanel; 

    // --- YENİ: VORTEX (R) SHOP AYARLARI ---
    [Header("Vortex Shop Settings")]
    public int vortexUnlockCost = 150;
    public int vortexUpgradeCost = 75;
    public TextMeshProUGUI vortexButtonText;
    public GameObject vortexSkillUIPanel; 
    // --------------------------------------

    private void Start()
    {
        player = Player.Instance; 
        gunManager = FindObjectOfType<GunManager>();
        
        // Tüm arayüzü başlangıçta bir kez güncelle
        UpdateUI();
    }

    public void BuyMaxHealthButton()
    {
        if (player != null && player.gold >= maxHealthCost)
        {
            player.IncreaseMaxHealth(maxHealthAmount, maxHealthCost);
            maxHealthCost += maxHealthPriceIncrease;
            UpdateUI();
        }
    }

    public void BuyNewGunButton()
    {
        if (gunManager != null && gunManager.spawnedGuns >= 6) return;

        if (player != null && player.gold >= gunCost)
        {
            player.gold -= gunCost;
            gunManager.AddGun(); 
            player.UpdateGoldUI();
            gunCost += gunPriceIncrease;
            UpdateUI();
        }
    }

    public void BuyHealButton()
    {
        if (player != null)
        {
            player.Heal(healAmount, healCost);
            player.UpdateGoldUI();
        }
    }

    public void BuyOrUpgradeFireball()
    {
        if (player == null) return;

        // 1. EĞER HİÇ ALINMADIYSA (KİLİDİ AÇ)
        if (!player.hasFireballSkill)
        {
            if (player.gold >= fireballUnlockCost)
            {
                player.gold -= fireballUnlockCost;
                player.hasFireballSkill = true;

                if (fireballSkillUIPanel != null)
                {
                    fireballSkillUIPanel.SetActive(true);
                }

                player.UpdateGoldUI();
                UpdateUI();
                Debug.Log("Alev Topu Yeteneği Satın Alındı!");
            }
        }
        // 2. EĞER ALINDIysa (GELİŞTİR)
        else
        {
            if (player.gold >= fireballUpgradeCost)
            {
                player.gold -= fireballUpgradeCost;
                
                player.fireballManager.fireballCount++;
                player.fireballManager.rotationSpeed += 50f;
                
                fireballUpgradeCost += 50; 
                player.UpdateGoldUI();
                UpdateUI();
                Debug.Log("Alev Topu Geliştirildi!");
            }
        }
    }

    // --- YENİ: VORTEX (R) SATIN ALMA/GELİŞTİRME FONKSİYONU ---
    public void BuyOrUpgradeVortex()
    {
        if (player == null) return;

        if (!player.hasVortexSkill)
        {
            if (player.gold >= vortexUnlockCost)
            {
                player.gold -= vortexUnlockCost;
                player.hasVortexSkill = true;

                if (vortexSkillUIPanel != null)
                {
                    vortexSkillUIPanel.SetActive(true);
                }

                player.UpdateGoldUI();
                UpdateUI();
                Debug.Log("Vakum Yeteneği Açıldı!");
            }
        }
        else
        {
            if (player.gold >= vortexUpgradeCost)
            {
                player.gold -= vortexUpgradeCost;
                
                // Prefab üzerindeki değerleri güncelle
                VortexSkill vScript = player.vortexPrefab.GetComponent<VortexSkill>();
                if (vScript != null)
                {
                    vScript.radius += 0.5f;
                    vScript.duration += 0.5f;
                }

                vortexUpgradeCost += 50;
                player.UpdateGoldUI();
                UpdateUI();
                Debug.Log("Vakum Geliştirildi!");
            }
        }
    }
    // --------------------------------------------------------

    // Tüm yazıları güncelleyen tek bir fonksiyon
    public void UpdateUI()
    {
        // Max Can Yazısı
        if (maxHealthText != null)
            maxHealthText.text = "Max Can + " + maxHealthAmount + "\n(" + maxHealthCost + " Altın)";
            
        // Silah Yazısı
        if (gunPriceText != null)
        {
            if (gunManager != null && gunManager.spawnedGuns < 6)
                gunPriceText.text = "Yeni Silah Al\n(" + gunCost + " Altın)";
            else
                gunPriceText.text = "MAX SİLAH\n(Daha fazla alamazsın)";
        }

        // Alev Topu Yazısı
        if (fireballButtonText != null)
        {
            if (!player.hasFireballSkill)
                fireballButtonText.text = "Alev Topu Aç\n(" + fireballUnlockCost + " Altın)";
            else
                fireballButtonText.text = "Alev Topu Geliştir\n(" + fireballUpgradeCost + " Altın)";
        }

        // --- YENİ: VORTEX YAZISI GÜNCELLEME ---
        if (vortexButtonText != null)
        {
            if (!player.hasVortexSkill)
                vortexButtonText.text = "Vakum Bombası Aç\n(" + vortexUnlockCost + " Altın)";
            else
                vortexButtonText.text = "Vakum Menzili Artır\n(" + vortexUpgradeCost + " Altın)";
        }
        // -------------------------------------
    }

    public void CloseShopAndNextWave()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
}