using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleScreen : MonoBehaviour
{
    public void Play()
    {
        SceneManager.LoadScene("game_scene");
    }

    public void Quit()
    {
        Application.Quit();
    }
}
