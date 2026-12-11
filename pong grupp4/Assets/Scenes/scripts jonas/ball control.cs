

using Unity.VisualScripting;
using UnityEditor.Build;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.U2D;
using UnityEngine.UIElements;


public class ballcontrol : MonoBehaviour
{


    [SerializeField] Vector2 ballvector;

    [SerializeField] float movespeed;
    Rigidbody2D playerRB;

    [SerializeField] int ballangle;

   

    private void Start()
    {
        playerRB = GetComponent<Rigidbody2D>();

         
    }



    public void StartGame()
    {

        ballvector = new Vector2(Random.Range(1f, -1f), Random.Range(1f, -1f));

       

         //ballvector = new Vector2 = new((float)Math.Cos(angle), -(float)Math.Sin(angle));

        

        ballvector.Normalize();
        movespeed = 5;




        playerRB.linearVelocity = ballvector * movespeed;
        //transform.rotation = Random.Range(1f, 360f);
    }

    
    
    public void OnAttack(InputAction.CallbackContext context)
    {
       
    }




}   
