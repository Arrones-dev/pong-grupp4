using UnityEngine;
using UnityEngine.InputSystem;

public class pongwalls : MonoBehaviour
{
    [SerializeField] float movespeed;
    [SerializeField] Vector2 moveVector;
    Rigidbody2D WallsRb;
    private float vertical_input;
    public GameObject PlayerPrefab1;
    public GameObject PlayerPrefab2;

    public void OnMove(InputAction.CallbackContext context)
    {
        moveVector = context.ReadValue<Vector2>();
    }
    private void FixedUpdate()
    {
        WallsRb.linearVelocity = moveVector * movespeed;
    }
    void Update()
    {
        vertical_input = Input.GetAxis("Vertical");

    }

}
