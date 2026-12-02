using UnityEngine;

public class NextLevel : MonoBehaviour
{
    public string nextlevelname;
    public void LoadNextLevel()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(nextlevelname);
        Time.timeScale = 1f;
    }
}
