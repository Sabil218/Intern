using UnityEngine;

public class InputManager : MonoBehaviour
{
    private static InputManager instance;

    private void Awake()
    {
        instance = this;
    }

    public static InputManager GetInstance()
    {
        return instance;
    }

    public bool GetSubmitPressed()
    {
        return Input.GetKeyDown(KeyCode.Space);
    }

    public bool GetInteractPressed()
    {
        return Input.GetKeyDown(KeyCode.E);
    }
}