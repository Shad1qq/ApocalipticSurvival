using UnityEngine.UI;
using UnityEngine;

public class ChangeSliderColorByValue : MonoBehaviour
{
    [SerializeField] private Gradient _gradient;


    [SerializeField] private Image _imageToColor;

    private Slider _slider;

    private void Start()
    {
        _slider=GetComponent<Slider>();
        _slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float value)
    {
        _imageToColor.color = _gradient.Evaluate(value);
    }
    private void OnDisable()
    {
        _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }
}
