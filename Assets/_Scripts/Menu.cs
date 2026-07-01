using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    public AudioClip buttonClickSFX;

    public void clickStartButton()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(buttonClickSFX);
        PlayerPrefs.SetString("Level", "Spawn");
        SceneManager.LoadScene(PlayerPrefs.GetString("Level"));
    }

    public void clickLoadButton()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(buttonClickSFX);
        SceneManager.LoadScene("LoadMenu");
    }

    public void clickQuitButton()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlaySFX(buttonClickSFX);
        Application.Quit();
    }
}