using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : MonoBehaviour
{
    public Slider healthSlider;

    public void SetHealth(float current, float max)
    {
        healthSlider.maxValue = max;
        healthSlider.value = current;
    }
}
