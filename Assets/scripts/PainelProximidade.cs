using UnityEngine;

public class PainelProximidade : MonoBehaviour
{
    [Tooltip("Arraste o Canvas da estátua para cá")]
    public GameObject balaoDeInformacao;

    // referência do Animator
    private Animator animatorBalao;

    void Start()
    {
        if (balaoDeInformacao != null)
        {
            // ligando o objeto (vai ficar invisível até ser acionado)
            balaoDeInformacao.SetActive(true);
            
            // puxando animator para o canva
            animatorBalao = balaoDeInformacao.GetComponent<Animator>();
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // if jogador play entra no trigger do balão
        if (other.CompareTag("Player") && animatorBalao != null)
        {
            // condição aberto é true (toca o PopUp)
            animatorBalao.SetBool("Aberto", true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && animatorBalao != null)
        {
            // condição aberto é false(toca o PopUp)
            animatorBalao.SetBool("Aberto", false);
        }
    }
}