using UnityEngine;

public class StoreCleaningManager : MonoBehaviour
{   
    [Header("References")]
    public CustomerSpawner spawner;

    [Header("Audio")]
    public AudioSource cleaningAudio;
    public AudioClip sweepSound;

    public bool hasBroom = false;

    private int trashRemaining;

    void Start()
    {
        //find every trash tag gameobject
        trashRemaining = GameObject.FindGameObjectsWithTag("Trash").Length;
        Debug.Log("Opening time ! Trash remaining : " + trashRemaining);

        if (trashRemaining <= 0)
        {
            StartShift();
        }
    }

    public void PickUpBroom()
    {
        ObjectiveManager manager = FindObjectOfType<ObjectiveManager>();
        if (manager.currentStep == 1)
        {
        hasBroom = true;
        Debug.Log("Broom picked up ! now we can clean");
            
        }
    }

    public void CleanPieceOfTrash()
    {
        trashRemaining--;

        //play audio
        /*if (cleaningAudio != null && sweepSound != null)
        {
            cleaningAudio.PlayOneShot(sweepSound);
        }*/

        Debug.Log("Trash Cleaned! Remaining : " + trashRemaining);

        //check if store is clean
        if (trashRemaining <= 0)
        {
            ObjectiveManager manager = FindObjectOfType<ObjectiveManager>();
            manager.CompleteObjective();
            StartShift();
        }
    }
    private void StartShift()
        {
            Debug.Log("The store is clean. Turning on the open sign..");

            if (spawner != null)
            {
                spawner.BeginShift();
            }
        }
}
