using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;
using System.IO;

public class MenuManager : MonoBehaviour
{
    public GameObject settingsManager;
    public GameObject gameMenuManager;
    public GameObject mainMenuManager;
    private static bool isLoading = false;

    public void newGame()
    {
        SceneManager.LoadScene("Level1");
    }

    public void saveGame()
    {
        // Save game here
        SaveSystem.instance.saveInventory();
        SaveMarketSystem.instance.saveMarket();
        SavePlayerSystem.instance.savePlayer();
        SaveWorldSystem.instance.saveWorld();
        File.WriteAllText(SavePath.getPath("level.txt"), SceneManager.GetActiveScene().name);
    }

    public void loadGame()
    {
        string path = SavePath.getPath("level.txt");

        if (!File.Exists(path)) return;

        isLoading = true;
        Time.timeScale = 1f;
        SceneManager.LoadScene(File.ReadAllText(path));
    }

    public void returnMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("UI");
    }

   public void options()
    {
        if (gameMenuManager != null)
        {
            gameMenuManager.SetActive(false);
        }

        if (mainMenuManager != null)
        {
            mainMenuManager.SetActive(false);
        }

        settingsManager.SetActive(true);
    }

    public void backOptions()
    {
        settingsManager.SetActive(false);

        if (gameMenuManager != null)
        {
            gameMenuManager.SetActive(true);
        }

        if (mainMenuManager != null)
        {
            mainMenuManager.SetActive(true);
        }
    }

    public void resume()
    {
        gameMenuManager.SetActive(false);
        Time.timeScale = 1f;
    }

    public void exitGame()
    {
        Application.Quit();
    }

    public void pause()
    {
        gameMenuManager.SetActive(true);
        Time.timeScale = 0f;
    }

    public void OnGameMenu(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (settingsManager != null && settingsManager.activeSelf)
        {
            backOptions();
        }
        else if (gameMenuManager != null)
        {
            if (gameMenuManager.activeSelf)
            {
                resume();
            }
            else
            {
                pause();
            }
        }
    }

    private IEnumerator Start()
    {
        if (isLoading)
        {
            yield return null;
            isLoading = false;
            
            SaveSystem.instance.loadInventory();
            SaveMarketSystem.instance.loadMarket();
            SaveWorldSystem.instance.loadWorld();
            SavePlayerSystem.instance.loadPlayer();
        }
        else if (SaveWorldSystem.instance != null)
        {
            yield return null;

            SaveWorldSystem.instance.shuffleChests();
        }
    }
}
