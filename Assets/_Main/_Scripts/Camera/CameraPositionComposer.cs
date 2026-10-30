using UnityEngine;
public class CameraPositionComposer : MonoBehaviour
{
    [SerializeField]private CameraData _cameraData;
    
    [SerializeField]private Transform _parent;
    private Vector2 _mouseInput;
    private CameraSwaying _swaying;

    private float _xRotation;
    private float _currentBobbingStep;
    private float _bobbingVelocity;

    private void Start()
    {
        _currentBobbingStep = _cameraData.IdleBobbingStep;
        _swaying = new CameraSwaying(_cameraData);
    }

    private void Update()
    {
        _mouseInput = InputHandler.Actions.Player.Look.ReadValue<Vector2>();
        var _moveInput = InputHandler.ReadDirectionValue();
        
        if(_moveInput.sqrMagnitude > 0.1f)
            _currentBobbingStep = Mathf.SmoothDamp(_currentBobbingStep , _cameraData.WalkBobbingStep, ref _bobbingVelocity, 0.3f);  
        
        else
            _currentBobbingStep = Mathf.SmoothDamp(_currentBobbingStep , _cameraData.IdleBobbingStep, ref _bobbingVelocity, 0.3f); 
        
         
        //Debug.Log(_currentBobbingStep);
    }

    private void LateUpdate()
    {
        Rotate();
        _swaying.Swaying(_currentBobbingStep);
    }

    private void Rotate()
    {
        _xRotation -= _mouseInput.y * _cameraData.Sensitivity.y * Time.deltaTime;
        _xRotation = Mathf.Clamp(_xRotation, -90, 90);
        transform.localRotation = Quaternion.Euler(_xRotation, 0, 0);
        _parent.Rotate(Vector3.up * _mouseInput.x * _cameraData.Sensitivity.x * Time.deltaTime);
    }
}