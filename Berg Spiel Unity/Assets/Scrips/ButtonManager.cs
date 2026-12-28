using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public void switchScene(string SceneName)
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(SceneName);
    }


    
}
