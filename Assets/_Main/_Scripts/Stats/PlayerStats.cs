using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [SerializeField]private Dictionary<StatisticKey, float> _stats = new();


    private void Start()
    {
        //Пофиксить апдейт баров в начале игры
    }

    public void ChangeDictionaryValue(StatisticKey key, float value)
    {
        if(_stats.TryGetValue(key, out float cValue))
        {
            if(_stats[key]+value > 1 || _stats[key]+value < -0.001f) return;
            _stats[key] += value;


            EventBus.Publish(new StatisticFieldChanged(key, _stats[key]));
        }
    }
}
