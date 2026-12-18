using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverMenu : MonoBehaviour
{
    public void Restart()
    {
        SceneManager.LoadScene("Game");
    }

    public void Title()
    {
        Debug.Log("Quit"); // does nothing in the editor
        Application.Quit();
    }
}
