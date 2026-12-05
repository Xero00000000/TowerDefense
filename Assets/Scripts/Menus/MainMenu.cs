using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    //[SerializeField] private GameObject _loadingBarObject;
    //[SerializeField] private Image _loadingBarImage;
    //[SerializeField] private GameObject[] _objectsToHide;

    [SerializeField] private SceneField _levelScene;

    [SerializeField] private GameObject gameMenu;
    [SerializeField] private GameObject options;
    [SerializeField] private GameObject credits;

    public void EnterGame()
    {
        SceneManager.LoadScene(_levelScene);
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    public void GameMenu()
    {
        gameMenu.SetActive(true);
        options.SetActive(false);
        credits.SetActive(false);
    }

    public void OptionsMenu()
    {
        gameMenu.SetActive(false);
        options.SetActive(true);
        credits.SetActive(false);
    }

    public void CreditsMenu()
    {
        gameMenu.SetActive(false);
        options.SetActive(false);
        credits.SetActive(true);
    }
}
