using System;
using UnityEngine;

public class RadiationZone : MonoBehaviour
{
    [SerializeField]private float _radius;
    [SerializeField]private float _zonePower;

    [SerializeField]private float _cooldownRadiationAttack;
    private float _startCooldownRadiationAttack;

    [SerializeField]private LayerMask _layerMask;

    private void Start()
    {
        _startCooldownRadiationAttack = _cooldownRadiationAttack;
    }

    private void Update()
    {
        var colliders = Physics.OverlapSphere(transform.position, _radius, _layerMask);

        foreach(var collider in colliders)
        {
            if(collider.TryGetComponent<PlayerStats>(out PlayerStats stats))
            {
                if(_cooldownRadiationAttack <= 0)
                {
                    stats.ChangeDictionaryValue(StatisticKey.Radiation, _zonePower);
                    _cooldownRadiationAttack = _startCooldownRadiationAttack;
                }
                    
            }
        }
        _cooldownRadiationAttack -= Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(transform.position,_radius);
    }
}
