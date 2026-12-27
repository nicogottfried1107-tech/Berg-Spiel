using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public GameObject levelScreen;
    public void StartGame()
    {
        SceneManager.LoadScene("Level01");
    }

    public void openLevelscreen()
    {

        levelScreen.SetActive(true);


    }
    public void closeLevelscreen()
    {
        levelScreen.SetActive(false);
    }
}

