using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class HUD : MonoBehaviour
{
    public GameObject pauseMenu;
    public float shadeDelay;

    private InputAction pauseAction;

    private void Start()
    {
        pauseAction = new InputAction("Pause", binding: "<Keyboard>/escape");
        pauseAction.AddBinding("<Gamepad>/start");
        pauseAction.Enable();

        StartCoroutine(shadeCoroutine());
    }

    private IEnumerator shadeCoroutine()
    {
        Image shadePanalImage = GameObject.Find("ShadePanel").GetComponent<Image>();

        while (shadeDelay > 0)
        {
            shadeDelay -= Time.deltaTime;

            if (shadePanalImage.color.a > 0)
            {
                Color newColor = shadePanalImage.color;
                newColor.a -= Time.deltaTime / shadeDelay;
                shadePanalImage.color = newColor;
                yield return null;
            }
        }
    }

    void Update()
    {
        if (pauseAction.WasPressedThisFrame())
        {
            pauseMenu.SetActive(!pauseMenu.activeSelf);
            Time.timeScale = pauseMenu.activeSelf ? 0 : 1;
        }
    }

    public void resumeGame()
    {
        pauseMenu.SetActive(!pauseMenu.activeSelf);
        Time.timeScale = pauseMenu.activeSelf ? 0 : 1;
    }

    public void loadMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Menu");
    }
}