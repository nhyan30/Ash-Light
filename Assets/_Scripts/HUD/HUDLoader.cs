using UnityEngine;
using UnityEngine.SceneManagement;

public class HUDLoader : MonoBehaviour
{
    void Awake()
    {
        SceneManager.LoadScene("HUD", LoadSceneMode.Additive);
    }
}
