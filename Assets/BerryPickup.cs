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
            // First add the energy (the Energy property clamps it safely at maxEnergy)
            player.Energy += itemData.EnergyRestore;

            // Then read player.Energy so it prints the exact amount you have AFTER restoring
            Debug.Log("Collected " + itemData.ItemName + " (+" + itemData.EnergyRestore + " energy). Energy left: " + player.Energy);

            Destroy(gameObject);
        }
    }
}