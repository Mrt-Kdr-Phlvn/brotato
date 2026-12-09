using System;
using TMPro;
using UnityEngine;
using System.Collections;

public class WaveManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timeText;
    [SerializeField] TextMeshProUGUI waveText;
    [SerializeField] GameObject shopPanel;

    public static WaveManager Instance;

    bool waveRunning = true;
    int currentWave = 0;
    int currentWaveTime;

    private void Awake()
    {
        if (Instance == null) Instance = this;
    }

    private void Start()
    {
        StartNewWave();
        timeText.text = "30";
        waveText.text = "Wave: 1";
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
            StartNewWave();
    }

    public bool WaveRunning() => waveRunning;

    private void StartNewWave()
    {
        StopAllCoroutines();
        timeText.color = Color.white;
        currentWave++;
        waveRunning = true;
        currentWaveTime = 30;
        waveText.text = "Wave: " + currentWave;
        StartCoroutine(WaveTimer());
    }

    IEnumerator WaveTimer()
    {
        while (waveRunning)
        {
            yield return new WaitForSeconds(1f);
            currentWaveTime--;

            timeText.text = currentWaveTime.ToString();

            if (currentWaveTime <= 0)
                WaveComplete();
        }

        yield return null;
    }

    public int GetCurrentWave()
    {
        return currentWave;
    }

    private void WaveComplete()
{
    StopAllCoroutines();
    
    CollectAllCoinsOnGround();

    EnemyManager.Instance.DestroyAllEnemies();
    waveRunning = false;
    
    if (shopPanel != null) shopPanel.SetActive(true);
}

    private void CollectAllCoinsOnGround()
    {
        Coin[] coins = FindObjectsOfType<Coin>();
        Player player = FindObjectOfType<Player>();

        if (player == null) return;

        foreach (Coin coin in coins)
        {
            player.gold += coin.deger;
        
            Destroy(coin.gameObject);
        }

        player.UpdateGoldUI();
    
        Debug.Log(coins.Length + " adet altın otomatik toplandı!");
    }

    public void MarketiKapatVeDevamEt()
    {
        shopPanel.SetActive(false);
        Time.timeScale = 1f;
        
        StartNewWave();
    }
}