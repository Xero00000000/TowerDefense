using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InGameMenu : MonoBehaviour
{
    [SerializeField] GameObject pauseMenu;
    public static bool GameIsPaused = false;
    public static bool GameIsOver = false;
    [SerializeField] private SceneField mainMenu;
    [SerializeField] private bool turnAdvancing;
    [SerializeField] private int turnSpeed;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
        }
    }

    public void SwitchTurnSpeed(int newSpeed)
    {
        turnSpeed = newSpeed;
        if (!turnAdvancing)
        {
            StartCoroutine(AdvanceTurn());
            turnAdvancing = true;
        }
    }

    private IEnumerator AdvanceTurn()
    {
        while (turnAdvancing)
        {
            switch (turnSpeed)
            {
                case <= 0:
                    turnAdvancing = false;
                    yield break;
                case > 0:
                    Turn();
                    yield return new WaitForSeconds(1f/turnSpeed);
                    break;
            }
        }
    }

    public void Turn()
    {
        Debug.Log("Turn Passed");
    }

    public void Pause()
    {
        if (!pauseMenu.activeSelf)
        {
            pauseMenu.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            pauseMenu.SetActive(false);
            Time.timeScale = 1f;
        }
    }

    public void Home()
    {
        SceneManager.LoadScene(mainMenu);
    }

    public void Exit()
    {
        Application.Quit();
    }
}

