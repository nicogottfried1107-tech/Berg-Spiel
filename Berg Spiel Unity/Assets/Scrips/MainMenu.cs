using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    public GameObject levelScreen;
    public GameObject leader;
    public LeaderboardUI leaderUI;
    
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
    public void openLeader()
    {
        leader.SetActive(true);
        leaderUI.Refresh("level1", Var.memberID);
    }

    public void closeLeader()
    {
        leader.SetActive(false);
    }

    public void changeLeaderLevel(string level)
    {
        leaderUI.Refresh(level, Var.memberID);
    }
}

