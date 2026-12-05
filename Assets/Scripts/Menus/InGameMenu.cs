using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class InGameMenu : MonoBehaviour
{
    [SerializeField] private float basePlayerHealth;
    [SerializeField] private float maxPlayerHealth;
    [SerializeField] private float currentPlayerHealth;

    [SerializeField] GameObject pauseMenu;
    [SerializeField] GameObject gameView;
    public static bool GameIsPaused = false;
    public static bool GameIsOver = false;
    [SerializeField] private SceneField mainMenu;
    [SerializeField] private bool turnAdvancing;
    [SerializeField] private int turnSpeed;

    [SerializeField] private VoidEventChannel _newTurn;
    [SerializeField] private int turnsPassed = 0;

    [SerializeField] private TMP_Text turnViewer;
    [SerializeField] private TMP_Text healthViewer;

    [SerializeField] private GameObject enemy1;
    [SerializeField] private GameObject enemy2;
    [SerializeField] private GameObject enemy3;

    private void Start()
    {
        maxPlayerHealth = basePlayerHealth + PlayerPrefs.GetFloat("HealthMod");
        currentPlayerHealth = maxPlayerHealth;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Pause();
        }
    }

    public void SpawnEnemyRandom()
    {
        switch (turnsPassed)
        {
            case <= 15:
                switch (turnsPassed)
                {
                    case 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 3 == 0:
                        Instantiate(enemy2, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 5 == 0:
                        Instantiate(enemy3, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 7 == 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                }
                break;
            case <= 30 and > 15:
                switch (turnsPassed)
                {
                    case 17 or 19:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 7 == 0:
                        Instantiate(enemy2, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 5 == 0:
                        Instantiate(enemy3, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 4 == 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                }
                break;
            case <= 60 and > 30:
                switch (turnsPassed)
                {
                    case 43 or 46:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 5 == 0:
                        Instantiate(enemy2, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 4 == 0:
                        Instantiate(enemy3, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 10 == 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                }
                break;
            case <= 120 and > 60:
                switch (turnsPassed)
                {
                    case 119 or 89:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 6 == 0:
                        Instantiate(enemy2, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 7 == 0:
                        Instantiate(enemy3, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 3 == 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                }
                break;
            case > 120:
                switch (turnsPassed)
                {
                    case int n when n % 4 == 0:
                        Instantiate(enemy2, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 3 == 0:
                        Instantiate(enemy3, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 2 == 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                    case int n when n % 5 == 0:
                        Instantiate(enemy1, transform.position, Quaternion.identity);
                        break;
                }
                break;
        }
    }

    public void SwitchTurnSpeed(int newSpeed)
    {
        turnSpeed = newSpeed;
        if (!turnAdvancing)
        {
            turnAdvancing = true;
            StartCoroutine(AdvanceTurn());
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
                    Debug.Log("Turns Stopped");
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
        turnsPassed += 1;
        SpawnEnemyRandom();
        _newTurn.Raise(this);
        Debug.Log("Turn Passed");
    }

    public void TakeDamage(object sender, float damage)
    {
        currentPlayerHealth = currentPlayerHealth - damage;
        if (currentPlayerHealth <= 0)
        {
            EndGame();
        }
    }

    public void EndGame()
    {
        PlayerPrefs.SetInt("Coins", turnsPassed);
        Home();
    }

    public void Pause()
    {
        if (!pauseMenu.activeSelf)
        {
            Time.timeScale = 0f;
            pauseMenu.SetActive(true);
            gameView.SetActive(false);
            turnViewer.text = "Turns: " + turnsPassed;
        }
        else
        {
            gameView.SetActive(true);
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

