using UnityEngine;

public class PlayerController : MonoBehaviour
{
    // [SerializeField] lets you see and edit private variables in the Unity Inspector
    // without breaking the "no public fields" rule.
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private int maxEnergy = 100;

    // This is the hidden private field that actually stores the player's energy.
    private int currentEnergy;

    // PROTECTED PROPERTY WITH A GUARD:
    // Whenever any script reads or changes 'player.Energy', it goes through here.
    public int Energy
    {
        get { return currentEnergy; }
        set
        {
            // Mathf.Clamp forces 'value' to stay between 0 (minimum) and maxEnergy (maximum).
            currentEnergy = Mathf.Clamp(value, 0, maxEnergy);
            Debug.Log("Current Energy: " + currentEnergy + " / " + maxEnergy);

            if (IsExhausted)
            {
                Debug.Log("Player ran out of energy!");
            }
        }
    }

    // CALCULATED PROPERTY (GET ONLY):
    // There is no 'set'. It automatically calculates true or false based on currentEnergy.
    public bool IsExhausted
    {
        get { return currentEnergy <= 0; }
    }

    // Start() runs once when you press Play. (We use Start instead of a constructor in MonoBehaviour).
    private void Start()
    {
        currentEnergy = maxEnergy;
        Debug.Log("Game Started! Energy: " + Energy);
    }

    // Update() runs every single frame to check keyboard input.
    private void Update()
    {
        if (IsExhausted) return;

        float moveX = Input.GetAxisRaw("Horizontal");
        float moveZ = Input.GetAxisRaw("Vertical");

        // Moves along X (left/right) and Z (forward/back) on the 3D floor
        Vector3 movement = new Vector3(moveX, 0f, moveZ).normalized;
        transform.position += movement * moveSpeed * Time.deltaTime;
    }
}