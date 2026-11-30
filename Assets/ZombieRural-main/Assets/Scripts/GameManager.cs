using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public int score = 0;
    public TextMeshProUGUI textoScore;

    public GameObject painelDerrota; // arraste o painel de Game Over
    public GameObject painelVitoria; // arraste o painel de vitória

    public bool jogoEncerrado = false;



    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void Defeat()
    {
        if (jogoEncerrado) return;
        jogoEncerrado = true;

        if (painelDerrota != null)
            painelDerrota.SetActive(true);

        Time.timeScale = 0f; // congela o jogo
        Debug.Log("Derrota!");
    }

    public void Victory()
    {
        if (jogoEncerrado) return;
        jogoEncerrado = true;

        if (painelVitoria != null)
            painelVitoria.SetActive(true);

            else
    {
        Debug.LogWarning("painelVitoria está NULL! Arraste o painel no Inspector.");
    }
    
        Time.timeScale = 0f; // congela o jogo
        Debug.Log("Vitória!");
    }

    public void AddScore(int amount)
    {
        if (jogoEncerrado) return;
        score += amount;
        AtualizarTextoScore();
    }

        void AtualizarTextoScore()
    {
        if (textoScore != null)
            textoScore.text = "PONTUAÇÃO: " + score;
    }

}