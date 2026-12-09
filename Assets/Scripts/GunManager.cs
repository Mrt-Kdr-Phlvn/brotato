using System.Collections.Generic;
using UnityEngine;

public class GunManager : MonoBehaviour
{
    [SerializeField] GameObject gunPrefab;
    [SerializeField] int gunCost = 50;

    List<Vector2> gunPositions = new List<Vector2>();
    public int spawnedGuns = 0;

    private void Start()
    {
        gunPositions.Add(new Vector2(-1.2f, 1f));
        gunPositions.Add(new Vector2(1.2f, 1f));
        gunPositions.Add(new Vector2(-1.4f, 0.2f));
        gunPositions.Add(new Vector2(1.4f, 0.2f));
        gunPositions.Add(new Vector2(-1f, -0.5f));
        gunPositions.Add(new Vector2(1f, -0.5f));

        AddGun();
        AddGun();
    }

    public void BuyNewGun()
    {
        Player player = FindObjectOfType<Player>();

        if (player == null) return;

        if (player.gold >= gunCost)
        {
            player.gold -= gunCost; 
            AddGun(); 
            
            // İŞTE BURASI: Oyuncuya "ekranı yenile" diyoruz
            player.UpdateGoldUI(); 
            
            Debug.Log("Silah satın alındı. Kalan: " + player.gold);
        }
        else
        {
            Debug.Log("Yetersiz altın!");
        }
    }

    public void AddGun()
    {
        if (spawnedGuns >= gunPositions.Count) return; 

        var pos = gunPositions[spawnedGuns];
        var newGun = Instantiate(gunPrefab, pos, Quaternion.identity);
        newGun.GetComponent<Gun>().SetOffset(pos);
        spawnedGuns++;
    }
}