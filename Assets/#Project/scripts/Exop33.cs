using UnityEngine;
using UnityEngine.InputSystem;

public class Exop33 : MonoBehaviour
{   
    [SerializeField] private float speed = 0.1f;

    // // Start is called once before the first execution of Update after the MonoBehaviour is created
    // void Start()
    // {

    // }

    // Update is called once per frame
    void Update()
    {
        Keyboard keyboard = Keyboard.current; // Pas besoin de le mettre dans le start, vu que c'est quelque chose qui doit être écouté à chaque frame. 
        if (keyboard == null) return;

        if (keyboard.rightArrowKey.isPressed)
        {
            transform.position = transform.position + Vector3.right * speed;
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            transform.position = transform.position + Vector3.left * speed;
        }
    }
}
