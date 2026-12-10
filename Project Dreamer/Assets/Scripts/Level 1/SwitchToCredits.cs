using UnityEngine;
using UnityEngine.SceneManagement;

public class SwitchToCredits : MonoBehaviour
{
    public void SwitchToCreditScene()
    {
        SceneManager.LoadScene("Credits");
    }
}
