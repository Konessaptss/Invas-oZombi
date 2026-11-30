using UnityEngine;
using UnityEngine.SceneManagement;

public class VictoryZone : MonoBehaviour
{
    [Header("Configuração")]
    public string tagJogador = "Player"; // tag do player
    public GameObject painelVitoria;     // arraste o painel de UI de vitória (opcional)
    public bool pararTempo = true;       // se true, Time.timeScale = 0

    private bool vitoriaAtivada = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (vitoriaAtivada) return;
        if (!other.CompareTag(tagJogador)) return;

        vitoriaAtivada = true;
        AtivarVitoria();
    }

    void AtivarVitoria()
    {
        // Para o jogo (pausa a física e o tempo)
        if (pararTempo)
            Time.timeScale = 0f;

        // Mostra o painel de vitória, se atribuído
        if (painelVitoria != null)
            painelVitoria.SetActive(true);

        // Opcional: travar o movimento do player
        // (o PlayerController não tem verificação de pausa, então
        //  se Time.timeScale = 0, o FixedUpdate para, mas o Update
        //  continua rodando. Veja observação abaixo.)

        Debug.Log("Vitória!");
    }

    // Método público para o botão "Reiniciar" ou "Menu" do painel
    public void ReiniciarJogo()
    {
        Time.timeScale = 1f; // restaura o tempo antes de recarregar
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}