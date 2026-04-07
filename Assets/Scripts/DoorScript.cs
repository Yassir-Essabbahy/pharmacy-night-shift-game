using UnityEngine;
using System.Collections;

public class DoorScript : MonoBehaviour
{
    [Header("Settings")]
    public float openAngle = 90f;
    public float speed = 2f;
    public float delayBeforeClose = 2f;
    public AudioSource doorSound;

    private Quaternion closedRotation;
    private Quaternion openRotation;
    private bool isTargetOpen = false;
    private bool isProcessing = false;

    void Start()
    {
        // Store the starting position and calculate the open position
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
    }

    void Update()
    {
        // Determine which rotation we are moving toward
        Quaternion target = isTargetOpen ? openRotation : closedRotation;
        
        // Smoothly rotate the door every frame
        transform.rotation = Quaternion.Slerp(transform.rotation, target, Time.deltaTime * speed);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Only trigger if it's a Player/NPC and the door isn't already busy
        if (other.CompareTag("Player") || other.CompareTag("Untagged") || other.CompareTag("InteractNPC"))
        {
            StartCoroutine(OpenAndCloseRoutine());
        }
    }

    IEnumerator OpenAndCloseRoutine()
    {
        isProcessing = true;
        
        // 1. Open the door
        isTargetOpen = true;
        if (doorSound != null) doorSound.Play();

        // 2. Wait for the specified seconds
        yield return new WaitForSeconds(delayBeforeClose);

        // 3. Close the door
        isTargetOpen = false;
        

        // Small extra wait so the door can finish physically moving before it can be triggered again
        yield return new WaitForSeconds(1f);
        isProcessing = false;
    }
}