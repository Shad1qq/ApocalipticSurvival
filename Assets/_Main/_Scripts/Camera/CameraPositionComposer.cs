using UnityEngine;

public class CameraPositionComposer : MonoBehaviour
{
    [SerializeField]private CameraData _cameraData;
    
    [SerializeField]private Transform _parent;
    private Vector2 _mouseInput;

    private float _xRotation;

    private void Update()
    {
        _mouseInput = InputHandler._actions.Player.Look.ReadValue<Vector2>();
    }

    private void LateUpdate()
    {
        _xRotation -= _mouseInput.y*_cameraData.Sensitivity.y*Time.deltaTime;
        _xRotation = Mathf.Clamp(_xRotation, -90, 90);   

        transform.localRotation =  Quaternion.Euler(_xRotation, 0, 0);

        _parent.Rotate(Vector3.up*_mouseInput.x*_cameraData.Sensitivity.x*Time.deltaTime);
    }
}
