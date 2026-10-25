using UnityEngine;

public class BootstrapInitializer : MonoBehaviour
{
    private void Awake()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = false;
    }
}
