using UnityEngine;
using UnityEngine.InputSystem;

public class Exop33 : MonoBehaviour
{   
    [SerializeField] private float speed = 0.1f;

    // Update is called once per frame
    void Update()
    {

        Keyboard keyboard = Keyboard.current; // Pas besoin de le mettre dans le start, vu que c'est quelque chose qui doit être écouté à chaque frame. 
        if (keyboard == null) return;

        // Ma version. 
        if (keyboard.rightArrowKey.isPressed)
        {
            transform.position = transform.position + Vector3.right * speed;
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            transform.position = transform.position + Vector3.left * speed;
        }


        // // Une façon de faire, écrite par Bastien.
        // float movement = 0f;

        // if (keyboard.rightArrowKey.isPressed)
        // {
        //     movement += 1;
        // }

        // if (keyboard.leftArrowKey.isPressed)
        // {
        //     movement -= 1;
        // }

        // transform.position += Vector3.right * movement * speed * Time.deltaTime;
    }
}
