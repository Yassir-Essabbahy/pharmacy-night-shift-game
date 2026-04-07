using UnityEngine;

public class CustomerSpawner : MonoBehaviour
{
    [Header("Spawn Setting")]
    public GameObject[] customerPrefabs;
    public Transform spawnPoint;
    public Transform counterTarget;

    [Header("Player Reference")]
    [Tooltip("Drag the object you want the NPC to look at here (usually the Player's Main Camera)")]
    public Transform playerHead;

    private int currentCustomerIndex = 0;
    private GameObject currentActiveCustomer;
    
    // NEW: A simple lock to prevent spawning before the shift starts
    public bool isShiftActive = false;

    void Update()
    {
        // NEW: Every frame, check if the shift is active.
        // If it is, keep an eye out to see if we need a new customer!
        if (isShiftActive)
        {
            CheckForCustomer();
        }
    }

    void CheckForCustomer()
    {
        // 1. First, check if the store is completely empty
        if (currentActiveCustomer == null)
        {
            // 2. Are there still customers waiting in the array?
            if (currentCustomerIndex < customerPrefabs.Length)
            {
                SpawnNextCustomer();
            }
            // 3. The store is empty AND we are out of customers!
            else 
            {
                Debug.Log("No More Customers");
                FindObjectOfType<ObjectiveManager>().CompleteObjective();
                
                // IMPORTANT: Turn off the shift so this doesn't spam the console 60 times a second!
                isShiftActive = false; 
            }
        }
    }

    public void SpawnNextCustomer()
    {
        if (customerPrefabs.Length == 0 || spawnPoint == null || counterTarget == null)
        {
            Debug.LogWarning("Missing Reference CustomerSpawner");
            return;
        }

        if (currentCustomerIndex >= customerPrefabs.Length)
        {
            Debug.Log("No More Customers");
            FindObjectOfType<ObjectiveManager>().CompleteObjective();
            return;
        }

        // create the customer
        currentActiveCustomer = Instantiate(customerPrefabs[currentCustomerIndex], spawnPoint.position, spawnPoint.rotation);

        // set look at object
        LookAt npcLookAt = currentActiveCustomer.GetComponent<LookAt>();
        if (npcLookAt != null)
        {
            npcLookAt.LookAtObj = playerHead != null ? playerHead : Camera.main.transform;
        }

        // target destination set
        CustomerMovement movement = currentActiveCustomer.GetComponent<CustomerMovement>();
        if (movement != null)
        {
            movement.targetDestination = counterTarget;
        }
        
        currentCustomerIndex++;
    }

    public void BeginShift()
    {
        Debug.Log("Shift has started! Spawning first customer");
        
        // 1. Unlock the spawner so Update() starts doing its job
        isShiftActive = true; 
        
        // 2. Immediately spawn the very first customer
        SpawnNextCustomer(); 
    }
}