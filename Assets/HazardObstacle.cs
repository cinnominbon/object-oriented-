using UnityEngine;

public class HazardObstacle : MonoBehaviour
{
    [SerializeField] private int energyLoss = 25;

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            
            player.Energy -= energyLoss;

            
            Debug.Log("Hit an obstacle! Lost " + energyLoss + " energy. Energy left: " + player.Energy);
        }
    }
}