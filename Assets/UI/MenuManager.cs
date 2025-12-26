using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject mainMenuPanel;
    public GameObject creditPanel;
    public GameObject optionPanel;

    private void Start()
    {
        ShowMainMenu();
    }

    public void ShowMainMenu()
    {
        mainMenuPanel.SetActive(true);
        creditPanel.SetActive(false);
        optionPanel.SetActive(false);
    }

    public void ShowCredit()
    {
        mainMenuPanel.SetActive(false);
        creditPanel.SetActive(true);
        optionPanel.SetActive(false);
    }

    public void ShowOption()
    {
        mainMenuPanel.SetActive(false);
        creditPanel.SetActive(false);
        optionPanel.SetActive(true);
    }

    public void PlayGame()
    {
        LevelLoader.LoadLevel("Isometric");
    }

    public void QuitGame()
    {
        Debug.Log("Quit Game...");
        Application.Quit();
    }
}
