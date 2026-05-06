using UnityEngine;
using UnityEngine.UI;
using System;

public class Victory : MonoBehaviour
{
    private string timeSpent;
    public Text time;
    public Text[] ranking;
    private string defaultTime = "99:59:59.999";
    private string[] times;

    public void Start()
    {
        
        times = new string[6];
        if (PlayerPrefs.GetString("times").Length == 0)
        {
            for (int i = 0; i < 6; i++)
            {
                times[i] = defaultTime;
            }
            // PlayerPrefs.SetString("times", string.Join(",", times));
        }
        else
        {
            PlayerPrefs.GetString("times").Split(',').CopyTo(times, 0);
        }

        timeSpent = PlayerPrefs.GetString("time");
        
        times[5] = timeSpent;
        Array.Sort(times);

        PlayerPrefs.SetString("times", string.Join(",", times));

        time.text = timeSpent;
        for (int i = 0; i < ranking.Length; i++)
        {
            ranking[i].text = times[i];
        }

        PlayerPrefs.SetString("Milestone", GlobalController.Instance.nextScene);
        // SceneManager.LoadScene(GlobalController.Instance.nextScene);

        // PlayerPrefs.DeleteKey("time");
        // PlayerPrefs.DeleteKey("times");
    }
}
