using UnityEngine;
using System.Collections.Generic;

public class FireballManager : MonoBehaviour
{
    public GameObject fireballPrefab;
    public int fireballCount = 2;
    public float rotationSpeed = 150f;

    [Header("Genişleme Ayarları")]
    public float minRadius = 1.5f;   // En dar hali (Yakındaki düşmanlar için)
    public float maxRadius = 4f;     // En geniş hali
    public float pulseSpeed = 2f;    // Genişleyip daralma hızı

    private List<GameObject> spawnedFireballs = new List<GameObject>();
    private bool isActive = false;
    private float currentRadius;

    void Update()
    {
        if (!isActive) return;

        // Oyuncuyu takip et ve dön
        transform.position = Player.Instance.transform.position;
        transform.Rotate(Vector3.forward * rotationSpeed * Time.deltaTime);

        // Sinüs dalgası kullanarak radius'u (çapı) sürekli değiştiriyoruz
        // Bu matematiksel formül radius'un min ve max arasında gidip gelmesini sağlar
        currentRadius = Mathf.Lerp(minRadius, maxRadius, (Mathf.Sin(Time.time * pulseSpeed) + 1f) / 2f);

        // Her bir alev topunun pozisyonunu yeni radius'a göre güncelle
        for (int i = 0; i < spawnedFireballs.Count; i++)
        {
            if (spawnedFireballs[i] != null)
            {
                float angle = i * Mathf.PI * 2 / fireballCount;
                Vector3 newPos = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0) * currentRadius;
                spawnedFireballs[i].transform.localPosition = newPos;
            }
        }
    }

    public void SetupAndActivate()
    {
        foreach (GameObject f in spawnedFireballs) if(f != null) Destroy(f);
        spawnedFireballs.Clear();

        for (int i = 0; i < fireballCount; i++)
        {
            // İlk açılışta topları oluşturuyoruz
            GameObject f = Instantiate(fireballPrefab, transform.position, Quaternion.identity);
            f.transform.SetParent(transform);
            spawnedFireballs.Add(f);
        }

        isActive = true;
        gameObject.SetActive(true);
    }

    public void Deactivate()
    {
        isActive = false;
        gameObject.SetActive(false);
    }
}