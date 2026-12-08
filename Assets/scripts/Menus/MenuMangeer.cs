using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuMangeer : MonoBehaviour
{
    
    void Start()
    {
        Time.timeScale = 1f;
    }

    public void NewGame()
    {
        SceneManager.LoadScene("Firstlevel");
    }

    public void QuitGame()
    {
        Application.Quit();
    }

}
