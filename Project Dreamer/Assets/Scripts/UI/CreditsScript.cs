using UnityEngine;
using UnityEngine.SceneManagement;

public class CreditsScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OpenMainMenu()
    {
        SceneManager.LoadScene("CoreLoopMenu");
    }
}
