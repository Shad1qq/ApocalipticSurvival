using UnityEngine;

public class TestTrigger : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.TryGetComponent<PlayerStats>(out PlayerStats stats))
        {
            stats.ChangeDictionaryValue(StatisticKey.Thirst, -.25f);
        }
    }
}
