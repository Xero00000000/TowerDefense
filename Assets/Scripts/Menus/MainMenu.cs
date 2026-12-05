using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenu : MonoBehaviour
{

    [SerializeField] private SceneField _levelScene;

    [SerializeField] private GameObject gameMenu;
    [SerializeField] private GameObject options;
    [SerializeField] private GameObject store;
    [SerializeField] private GameObject credits;

    [SerializeField] private TMP_Text coins;
    [SerializeField] private GameObject towerButton;
    [SerializeField] private int towerCost;
    [SerializeField] private int healthCost;
    [SerializeField] private float healthMod;

    private void Start()
    {
        coins.text = "Coins: " + PlayerPrefs.GetInt("Coins").ToString();
        if(PlayerPrefs.GetInt("TowerBought") == 1)
        {
            towerButton.SetActive(false);
        }
    }

    public void BuyTower()
    {
        if (PlayerPrefs.GetInt("Coins") >= towerCost)
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - towerCost);
            coins.text = "Coins: " + PlayerPrefs.GetInt("Coins").ToString();
            PlayerPrefs.SetInt("TowerBought", 1);
            towerButton.SetActive(false);
        }
    }

    public void BuyHealth()
    {
        if (PlayerPrefs.GetInt("Coins") >= healthCost)
        {
            PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins") - healthCost);
            coins.text = "Coins: " + PlayerPrefs.GetInt("Coins").ToString();
            PlayerPrefs.SetFloat("HealthMod", PlayerPrefs.GetFloat("HealthMod") + healthMod);
        }
    }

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
        store.SetActive(false);
        credits.SetActive(false);
    }

    public void OptionsMenu()
    {
        gameMenu.SetActive(false);
        options.SetActive(true);
        store.SetActive(false);
        credits.SetActive(false);
    }

    public void StoreMenu()
    {
        gameMenu.SetActive(false);
        options.SetActive(false);
        store.SetActive(true);
        credits.SetActive(false);
        if (PlayerPrefs.GetInt("TowerBought") == 1)
        {
            towerButton.SetActive(false);
        }
        coins.text = "Coins: " + PlayerPrefs.GetInt("Coins").ToString();
    }

    public void CreditsMenu()
    {
        gameMenu.SetActive(false);
        options.SetActive(false);
        store.SetActive(false);
        credits.SetActive(true);
    }

    public void DeleteData()
    {
        PlayerPrefs.DeleteAll();
    }
}
