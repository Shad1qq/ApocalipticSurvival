using UnityEngine;

public static class InputHandler
{
    public static InputSystem _actions;

    private static bool _isInitialized = false;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Initialize()
    {
        _actions = new InputSystem();
        _actions.Enable();

        _isInitialized = true;

        Debug.Log($"INPUT INITIALIZE STATUS: {_isInitialized}");
    }

    public static Vector3 ReadDirectionValue()
    {
        return _actions.Player.Move.ReadValue<Vector3>();
    }
}