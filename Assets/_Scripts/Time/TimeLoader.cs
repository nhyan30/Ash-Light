using UnityEngine;
using UnityEngine.SceneManagement;

public class TimeLoader : MonoBehaviour
{
    void Start()
    {
        SceneManager.LoadScene("Time", LoadSceneMode.Additive);
    }
}
