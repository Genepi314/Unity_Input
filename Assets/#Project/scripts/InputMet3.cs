using UnityEngine;
using UnityEngine.InputSystem;

public class InputMet3 : MonoBehaviour
{
    public InputActionAsset actions;

    void OnEnable()
    {
        actions.FindActionMap("Player").Enable();
    }

    void Disable()
    {
        actions.FindActionMap("Player").Disable();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
