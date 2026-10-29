using UnityEngine;

public class CameraSwaying
{

    private Camera _mainCamera;

    private float _timer;
    private float _offset;


    public CameraSwaying(CameraData data)
    {
        _mainCamera = Camera.main;

        _offset = data.OffsetYCamera;
    }

    public void Swaying(float currentBobbingStep)
    {
        _timer += Time.deltaTime;
        float newY = Mathf.Sin(_timer * 2)*currentBobbingStep + _offset;
        float newX = -(Mathf.Sin(_timer)*currentBobbingStep);

        _mainCamera.transform.localPosition = new Vector3(newX, newY, _mainCamera.transform.localPosition.z);
    }
}
