using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void startgam()
    {
        SceneManager.LoadScene("Beginning");
    }
    public void quitgame()
    {
        Application.Quit();
    }
}
