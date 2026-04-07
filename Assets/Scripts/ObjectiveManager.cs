using UnityEngine;
using TMPro;

public class ObjectiveManager : MonoBehaviour
{
    public TextMeshProUGUI objectiveUI;

    public string[] objectives;

    public int currentStep = 0;

    public AudioSource audioSource;
    public AudioClip audioClip;

   public Story_Telling_Manager story;

 
    void Start()
    {
        UpdateUI();
    }

    public void CompleteObjective()
    {
        currentStep++;

        if (currentStep < objectives.Length)
        {
            UpdateUI();
            audioSource.PlayOneShot(audioClip);
        }
        else
        {
            objectiveUI.text = "GO HOME!!!";
        }

        if (currentStep == 4)
        {
            story.StartEnding();
        }

        
    }
    void UpdateUI()
    {
        objectiveUI.text = objectives[currentStep];
    }
}
