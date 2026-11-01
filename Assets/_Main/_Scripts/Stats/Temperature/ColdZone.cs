using UnityEngine;


//Потом обобщить зоны чтобы не копипастить
public class ColdZone : MonoBehaviour
{
    [SerializeField]private float _radius;
    [SerializeField]private float _zonePower;
    [SerializeField]private float _cooldownTemperatureAttack;
    private float _startCooldownTemperatureAttack;

    [SerializeField]private LayerMask _layerMask;

    private void Start()
    {
        _startCooldownTemperatureAttack = _cooldownTemperatureAttack;
    }

    private void Update()
    {
        var colliders = Physics.OverlapSphere(transform.position, _radius, _layerMask);

        foreach(var collider in colliders)
        {
            if(collider.TryGetComponent<PlayerStats>(out PlayerStats stats))
            {
                if(_cooldownTemperatureAttack <= 0)
                {
                    stats.ChangeDictionaryValue(StatisticKey.Temperature, _zonePower);
                    _cooldownTemperatureAttack = _startCooldownTemperatureAttack;
                }
                    
            }
        }
        _cooldownTemperatureAttack -= Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position,_radius);
    }
}
