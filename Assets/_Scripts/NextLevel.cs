using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public float shadeDelay;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject != GlobalController.Instance.player)
            return;

        GameObject showTimeObj = GameObject.Find("ShowTime");
        if (showTimeObj != null)
        {
            Text textTime = showTimeObj.GetComponent<Text>();
            PlayerPrefs.SetString("time", textTime.text);
        }

        PlayerPrefs.SetString("level", SceneManager.GetActiveScene().name);

        StartCoroutine(shadeCoroutine());
    }

    private IEnumerator shadeCoroutine()
    {
        Image shadePanalImage = GameObject.Find("ShadePanel").GetComponent<Image>();

        while (shadeDelay > 0)
        {
            shadeDelay -= Time.deltaTime;

            if (shadePanalImage.color.a < 1)
            {
                Color newColor = shadePanalImage.color;
                newColor.a += Time.deltaTime / shadeDelay;
                shadePanalImage.color = newColor;
                yield return null;
            }
        }

        // PlayerPrefs.SetString("Milestone", GlobalController.Instance.nextScene);
        SceneManager.LoadScene(GlobalController.Instance.nextScene);


    }
}
