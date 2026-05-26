using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class InteracaoLivro : MonoBehaviour
{
    private Animator animator;
    private XRGrabInteractable grabInteractable;

    void Start()
    {
        // Pega o componente de Animação do livro
        animator = GetComponent<Animator>();
        // Pega o componente de VR do livro
        grabInteractable = GetComponent<XRGrabInteractable>();

        if (grabInteractable != null)
        {
            // Avisa o Unity: "Quando o jogador segurar o livro, rode a função IniciarAnimacao"
            grabInteractable.selectEntered.AddListener(IniciarAnimacao);
        }

        // Começa o jogo com a animação pausada
        if (animator != null)
        {
            animator.speed = 0;
        }
    }

    void IniciarAnimacao(SelectEnterEventArgs args)
    {
        // Ativa a animação fazendo ela rodar na velocidade normal!
        if (animator != null)
        {
            animator.speed = 1;
        }
    }
}
