using UnityEngine;
using UnityEngine.SceneManagement;

public class Brain_Menu : MonoBehaviour
{
    public GameObject StartMenu;
    public GameObject LoadMenu;
    public GameObject OptionMenu;
    public GameObject ConfigMenu;
    public GameObject ExitMenu;

    private void Start()
    {
        LoadMenu.SetActive(false);
    }
    public void EsconderCargar()
    {
        
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Game1");
    }
}
