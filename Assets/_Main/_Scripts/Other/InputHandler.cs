using UnityEngine;

public static class InputHandler
{
    public static InputSystem Actions;

    private static bool _isInitialized = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        Actions = new InputSystem();
        Actions.Enable();

        _isInitialized = true;

        Debug.Log($"INPUT INITIALIZE STATUS: {_isInitialized}");
    }

    public static Vector3 ReadDirectionValue()
    {
        return Actions.Player.Move.ReadValue<Vector3>();
    }
}