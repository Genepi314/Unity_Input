using UnityEngine;
using UnityEngine.InputSystem;

public class InputMet2 : MonoBehaviour
{
    public InputAction jump;
    public InputAction move;

    public void OnEnable()
    {
        move.Enable();
        jump.Enable();
    }
    public void OnDisable()
    {
        move.Disable();
        jump.Disable();
    }
    void Start()
    {
        jump.performed += x => { OnJump(); }; // Petite fonction crée pour l'occasion, pour ne pas devoir mettre de paramètre dans notre fonction OnJump(). x est lui-même un CallbackContext! Et il sera pris automatiquement en paramètre quand on performera un saut.
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 movement = move.ReadValue<Vector2>();

        movement *= Time.deltaTime * 5f;
        transform.position += new Vector3(movement.x, 0, movement.y); // On doit traduire movement(Vector2) en Vector3.
    }
    

    public void OnJump() // Je ne vois pas encore ce que c'est que ce context...
    {
        Debug.Log("Jump!");
    }
}
