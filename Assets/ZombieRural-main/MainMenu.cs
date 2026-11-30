using UnityEngine;
using UnityEngine.SceneManagement; 

public class MainMenu : MonoBehaviour
{
    
    public string Chapada = "MainScene"; 

    public void Jogar()
    {
        SceneManager.LoadScene(Chapada);
    }

    public void Sair()
    {
        Application.Quit();
        Debug.Log("Saiu do jogo"); 
    }
}