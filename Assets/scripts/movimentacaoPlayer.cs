using UnityEngine;

public class MovimentacaoJogador : MonoBehaviour 
{     
    // variáveis publicas     
    public float velocidade = 5f;     
    public float gravidade = -9.81f;         
    
    // eferências privadas     
    private CharacterController controller;     
    private Vector3 velocidadeVertical;         
    
    void Start()     
    {         
        // referenciar o componente CharacterController
        controller = GetComponent<CharacterController>();     
    }         
    
    void Update()     
    {         
        // movimentação        
        Mover();         
        AplicarGravidade();     
    }         
    
    void Mover()     
    {         
        // Captura input do teclado (WASD ou setas)         
        float horizontal = Input.GetAxis("Horizontal");        
        float vertical = Input.GetAxis("Vertical");                    
        
        // direção do movimento        
        Vector3 direcao = transform.right * horizontal + transform.forward * vertical;                 
        
        // move o personagem         
        controller.Move(direcao * velocidade * Time.deltaTime);     
    }         
    
    void AplicarGravidade()     
    {         
        // verifica se está no chão         
        if (controller.isGrounded && velocidadeVertical.y < 0)         
        {             
            velocidadeVertical.y = -2f; // manter no chão       
        }                 
        
        // Aplica gravidade         
        velocidadeVertical.y += gravidade * Time.deltaTime;         
        controller.Move(velocidadeVertical * Time.deltaTime);     
    } 
}