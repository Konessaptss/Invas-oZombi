using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GeradorInimigos : MonoBehaviour
{
    public GameObject inimigoPrefab;
    public float intervalo = 3f;
    public float limiteX = 12f;
    public float limiteY = 8f;
    public float velocidade = 3f;
    public float margemDestruicao = 2f;
    public Vector2 direcaoMovimento = new Vector2(-1f, -1f).normalized;

    [Header("Perseguição")]
    public Transform jogador;

    [Header("Tempo de vida fora da câmera e longe do jogador")]
    public float tempoVidaForaCamera = 5f;
    public float distanciaMinimaJogador = 10f;
    public Camera cameraJogo;

    void Start()
    {
        if (cameraJogo == null)
            cameraJogo = Camera.main;

        InvokeRepeating("GerarInimigo", 0f, intervalo);
    }

    void GerarInimigo()
    {
        Vector2 posicaoSpawn = CalcularPontoSpawn();
        GameObject inimigo = Instantiate(inimigoPrefab, posicaoSpawn, Quaternion.identity);
        StartCoroutine(MoverInimigo(inimigo));
        StartCoroutine(ContarTempoForaCameraEJogador(inimigo));
    }

    Vector2 CalcularPontoSpawn()
    {
        Vector2 perpendicular = new Vector2(-direcaoMovimento.y, direcaoMovimento.x);
        float offset = Random.Range(-limiteY, limiteY);
        Vector2 baseSpawn = -direcaoMovimento * limiteX;

        return (Vector2)transform.position + baseSpawn + perpendicular * offset;
    }

    IEnumerator MoverInimigo(GameObject inimigo)
    {
        Rigidbody2D rb = inimigo.GetComponent<Rigidbody2D>();
        Animator animator = inimigo.GetComponent<Animator>();

        if (rb == null)
        {
            Debug.LogWarning("O prefab do inimigo não tem Rigidbody2D!");
            yield break;
        }

        if (animator == null)
            Debug.LogWarning("O prefab do inimigo não tem Animator! A animação não vai funcionar.");

        Vector2 posicaoAnterior = rb.position;

        while (inimigo != null)
        {
            if (jogador != null)
            {
                // Calcula a direção até o jogador
                Vector2 direcao = ((Vector2)jogador.position - rb.position).normalized;

                // Move o inimigo
                rb.MovePosition(rb.position + direcao * velocidade * Time.fixedDeltaTime);

                // Calcula a velocidade real com base no deslocamento
                Vector2 deslocamento = rb.position - posicaoAnterior;
                Vector2 velocidadeReal = deslocamento / Time.fixedDeltaTime;
                posicaoAnterior = rb.position;

                // Envia para o Animator (se existir)
                if (animator != null)
                {
                    Vector2 moveDir = velocidadeReal.normalized;
                    animator.SetFloat("Horizontal", moveDir.x);
                    animator.SetFloat("Vertical", moveDir.y);
                    animator.SetFloat("Speed", velocidadeReal.magnitude);
                }
            }

            yield return new WaitForFixedUpdate();
        }
    }

    IEnumerator ContarTempoForaCameraEJogador(GameObject inimigo)
    {
        float tempoAcumulado = 0f;

        while (inimigo != null)
        {
            bool foraDaCamera = !EstaVisivel(inimigo);
            bool longeDoJogador = true;

            if (jogador != null)
            {
                float distancia = Vector2.Distance(inimigo.transform.position, jogador.position);
                longeDoJogador = distancia > distanciaMinimaJogador;
            }

            if (foraDaCamera && longeDoJogador)
            {
                tempoAcumulado += Time.deltaTime;

                if (tempoAcumulado >= tempoVidaForaCamera)
                {
                    Destroy(inimigo);
                    yield break;
                }
            }
            else
            {
                tempoAcumulado = 0f;
            }

            yield return null;
        }
    }

    bool EstaVisivel(GameObject obj)
    {
        if (cameraJogo == null) return true;

        Renderer[] renderers = obj.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0) return false;

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
            bounds.Encapsulate(renderers[i].bounds);

        Plane[] planos = GeometryUtility.CalculateFrustumPlanes(cameraJogo);
        return GeometryUtility.TestPlanesAABB(planos, bounds);
    }
}