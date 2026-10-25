using UnityEngine;
using UnityEngine.UI;

public class SlidersData : MonoBehaviour
{
    [field: SerializeField]public Slider HungrySlider {get; private set; }
    [field: SerializeField]public Slider ThirstSlider {get; private set; }
    [field: SerializeField]public Slider RadiationSlider {get; private set; }

}
