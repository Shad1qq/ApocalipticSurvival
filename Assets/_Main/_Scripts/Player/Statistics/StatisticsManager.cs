using System.Collections.Generic;
using UnityEngine;

public class StatisticsManager : MonoBehaviour
{

    [SerializeField]private Dictionary<StatisticKey, float> _stats = new();
    private SlidersData _sliders;

    private void Start()
    {
        _sliders = GetComponent<SlidersData>();

        ChangeValueInDictionary(StatisticKey.Radiation, .75f);
    }

    private void Update()
    {
        _sliders.RadiationSlider.value = _stats[StatisticKey.Radiation];
        _sliders.ThirstSlider.value = _stats[StatisticKey.Thirst];
        _sliders.HungrySlider.value = _stats[StatisticKey.Hungry];
    }

    public void ChangeValueInDictionary(StatisticKey key, float value)
    {
        if(_stats.TryGetValue(key, out float dictionaryValue))
        {
            if(value > 1 || value < 0) return;
            _stats[key] = value;
        }
    }
}
