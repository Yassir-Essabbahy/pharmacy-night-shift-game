using UnityEngine;

public class DestroyOnEnter : MonoBehaviour
{
    public CustomerSpawner customer;
    [SerializeField] private GameObject targetToDestroy;
    [SerializeField] private string requiredTag = "Player";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(requiredTag))
        {
            Destroy(targetToDestroy);
            if (customer != null)
            {

            customer.BeginShift();
            }
        }
    }
}