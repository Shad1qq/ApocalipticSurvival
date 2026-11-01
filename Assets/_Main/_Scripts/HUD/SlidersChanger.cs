using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;

public class SlidersChanger : MonoBehaviour
{   
    [SerializeField]private Dictionary<StatisticKey, Slider> _sliders = new();
    [SerializeField] [Range(0f, 1f)]private float _timeStep; 

    private void Start()
    {
        EventBus.Subscribe<StatisticFieldChanged>(ChangeSliderValue);
    }

    private async void ChangeSliderValue(StatisticFieldChanged @event)
    {
        await ChangeAsyncSliderValue(@event);
    }
    private async UniTask ChangeAsyncSliderValue(StatisticFieldChanged @event)
    {
        var slider = _sliders[@event.Key];
        var velocity = 0f;
        while (Mathf.Abs(slider.value - @event.Value) > 0.01f)
        {
            slider.value = Mathf.SmoothDamp(slider.value, @event.Value, ref velocity, _timeStep); 
            await UniTask.Yield(PlayerLoopTiming.Update);
        }       

        //_sliders[@event.Key].value = @event.Value; 
    } 

    private void OnDisable()
    {
        EventBus.Unsubscribe<StatisticFieldChanged>(ChangeSliderValue);
    }
}
