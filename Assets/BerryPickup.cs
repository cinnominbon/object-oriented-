using UnityEngine;

public class BerryPickup : MonoBehaviour
{
    [SerializeField] private string berryName = "Sunberry";
    [SerializeField] private int restoreAmount = 25;

    private ForageItem itemData;

    private void Start()
    {
        itemData = new ForageItem(berryName, restoreAmount);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            
            player.Energy += itemData.EnergyRestore;

            
            Debug.Log("Collected " + itemData.ItemName + " (+" + itemData.EnergyRestore + " energy). Energy left: " + player.Energy);

            Destroy(gameObject);
        }
    }
}