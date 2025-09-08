using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))] // On s'assure que le composant rigidb existe.

public class inputMethod1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody rb; // Il aime pas quand on lui écrit rigidbody en petit, parce qu'il pense qu'on veut dire Rigidbody avec un grand R...
    void Start()
    {
        rb = GetComponent<Rigidbody>(); // c'est le GetComponent qui fait qu'on sait de quel rigidbody on parle ! Implicitement, c'est comme s'il y avait un this.GetComponent.
    }

    // Update is called once per frame
    void Update()
    {
        Keyboard keyboard = Keyboard.current; // Pas besoin de le mettre dans le start, vu que c'est quelque chose qui doit être écouté à chaque frame. 
        if (keyboard == null) return;

        if (keyboard.downArrowKey.wasPressedThisFrame)
        {
            rb.useGravity = true;
        }
    }
}
