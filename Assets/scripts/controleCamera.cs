using UnityEngine;

public class ControleCamera : MonoBehaviour 
{     
    public float sensibilidade = 2f;     
    public Transform corpoJogador;         
    private float rotacaoX = 0f;         
    
    void Start()     
    {         
        // travar o cursor no meio da tela         
        Cursor.lockState = CursorLockMode.Locked;         
        Cursor.visible = false;     
    }         
    
    void Update()     
    {         
        // pega input do mouse       
        float mouseX = Input.GetAxis("Mouse X") * sensibilidade;         
        float mouseY = Input.GetAxis("Mouse Y") * sensibilidade;                 
        
        // rotação vertical
        rotacaoX -= mouseY;         
        rotacaoX = Mathf.Clamp(rotacaoX, -90f, 90f); // limita a rotação vertical               
        
        transform.localRotation = Quaternion.Euler(rotacaoX, 0f, 0f);                 
        
        // Rotação horizontal        
        corpoJogador.Rotate(Vector3.up * mouseX);     
    }
}