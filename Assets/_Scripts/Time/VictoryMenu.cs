using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryMenu : MonoBehaviour
{
    public void clickMemuButton()
    {
        PlayerPrefs.SetString("Milestone", "Spawn");
        // clickLoadButton();
        SceneManager.LoadScene("Menu");
    }

    public void clickRetryButton()
    {
        SceneManager.LoadScene(PlayerPrefs.GetString("level"));
    }

    public void clickNextButton()
    {
        SceneManager.LoadScene(PlayerPrefs.GetString("Milestone"));
    }
}
