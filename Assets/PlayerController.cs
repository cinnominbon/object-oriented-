using UnityEngine;

public class PlayerController : MonoBehaviour
{
    
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxEnergy = 100;

   
    private int currentEnergy;

   
    public int Energy
    {
        get { return currentEnergy; }
        set
        {
            
            currentEnergy = Mathf.Clamp(value, 0, maxEnergy);
            Debug.Log("Current Energy: " + currentEnergy + " / " + maxEnergy);

            if (IsExhausted)
            {
                Debug.Log("Player ran out of energy!");
            }
        }
    }

    
    public bool IsExhausted
    {
        get { return currentEnergy <= 0; }
    }

    
    private void Start()
    {
        currentEnergy = maxEnergy;
        Debug.Log("Game Started! Energy: " + Energy);
    }

    
    private void Update()
    {
        if (IsExhausted) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        
        Vector3 movement = new Vector3(moveX, 0f, moveZ).normalized;
        transform.position += movement * moveSpeed * Time.deltaTime;
    }
}