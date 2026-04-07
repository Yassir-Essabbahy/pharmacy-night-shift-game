using UnityEngine;
using UnityEngine.SceneManagement; // needed for scene loading

public class MainMenu : MonoBehaviour
{
    // Call this from the Play button
    public void PlayGame()
    {
        // Replace "GameScene" with your scene name
        SceneManager.LoadScene("Playable1");
    }

    // Call this from the Exit button
    public void ExitGame()
    {
        Debug.Log("Quit Game"); // works in editor
        Application.Quit(); // works in build
    }
}