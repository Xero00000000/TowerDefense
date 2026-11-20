using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject _loadingBarObject;
    [SerializeField] private Image _loadingBarImage;
    [SerializeField] private GameObject[] _objectsToHide;

    [Header("ScenesToLoad")]
    [SerializeField] private SceneField _persistentGameplay;
    [SerializeField] private SceneField _levelScene;

    [Space]
    [SerializeField] private SceneField _temporarySceneReference; //delete when I figure out how to apply saves and test scene for _levelScene

    private List<AsyncOperation> _scenesToLoad = new List<AsyncOperation>();

    private void Awake()
    {
        _loadingBarObject.SetActive(false);
    }


    public void EnterGame()
    {
        HideMenu();
        _loadingBarObject.SetActive(true);

        SceneManager.LoadSceneAsync(_persistentGameplay);
        SceneManager.LoadSceneAsync(_levelScene, LoadSceneMode.Additive);

        StartCoroutine(ProgressLoadingBar());
    }

    public void TemporaryEnterTest()
    {
        HideMenu();
        _loadingBarObject.SetActive(true);

        SceneManager.LoadSceneAsync(_persistentGameplay);
        SceneManager.LoadSceneAsync(_temporarySceneReference, LoadSceneMode.Additive);

        StartCoroutine(ProgressLoadingBar());
    }//delete when I figure out how to apply saves and test scene for _levelScene

    public void QuitGame()
    {
        Application.Quit();
    }

    private void HideMenu()
    {
        for (int i = 0; i < _objectsToHide.Length; i++)
        {
            _objectsToHide[i].SetActive(false);
        }
    }

    private IEnumerator ProgressLoadingBar()
    {
        float LoadProgress = 0f;
        for (int i = 0; i < _scenesToLoad.Count; i++)
        {
            while (!_scenesToLoad[i].isDone)
            {
                LoadProgress += _scenesToLoad[i].progress;
                _loadingBarImage.fillAmount = LoadProgress / _scenesToLoad.Count;
                yield return null;
            }
        }
    }
}
