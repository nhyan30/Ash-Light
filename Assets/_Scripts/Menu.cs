using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public void clickStartButton()
    {
        PlayerPrefs.SetString("Level", "Spawn");
        SceneManager.LoadScene(PlayerPrefs.GetString("Level"));
    }

    public void clickLoadButton()
    {
        SceneManager.LoadScene("LoadMenu");
    }

    public void clickQuitButton()
    {
        Application.Quit();
    }


}
