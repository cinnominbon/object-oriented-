using UnityEngine;

public class HazardObstacle : MonoBehaviour
{
    [SerializeField] private int energyLoss = 25;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            // First subtract the energy (the Energy property clamps it safely)
            player.Energy -= energyLoss;

            // Then read player.Energy so it prints the exact amount left AFTER taking damage
            Debug.Log("Hit an obstacle! Lost " + energyLoss + " energy. Energy left: " + player.Energy);
        }
    }
}