using UnityEngine;
using UnityEngine.InputSystem;

public class playerControllers : MonoBehaviour
{
    [SerializeField] Vector2 MoveVectorOne;
  
    [SerializeField] float moveSpeed1;
    
   [SerializeField] Rigidbody2D PlayerRb1;
   



    public void OnMove(InputAction.CallbackContext context)
    {
        
            MoveVectorOne = context.ReadValue<Vector2>();
        
    }
   


    private void FixedUpdate()
    {
        PlayerRb1.linearVelocity = MoveVectorOne * moveSpeed1;

     
    }
}
