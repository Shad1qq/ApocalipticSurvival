using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlidersChanger : MonoBehaviour
{   
    [SerializeField]private Dictionary<StatisticKey, Slider> _sliders = new();

    private void Start()
    {
        EventBus.Subscribe<StatisticFieldChanged>(ChangeSliderValue);
    }

    private void ChangeSliderValue(StatisticFieldChanged @event)
    {
        // Debug.Log(@event.Value);
        // Debug.Log(@event.Key);
        _sliders[@event.Key].value = @event.Value;
    }

    private void OnDisable()
    {
        EventBus.Unsubcribe<StatisticFieldChanged>(ChangeSliderValue);
    }
}
