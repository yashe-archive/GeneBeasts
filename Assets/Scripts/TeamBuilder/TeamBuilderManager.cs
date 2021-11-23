using UnityEngine;

public class TeamBuilderManager : MonoBehaviour
{
    public CustomSlider attSlider;
    public CustomSlider defSlider;
    public CustomSlider dexSlider;
    public CustomSlider hpSlider;
    public CustomSlider spdSlider;
    public CustomSlider staSlider;
    

    private static void SwitchSliderDynamic(CustomSlider customSlider)
    {
        customSlider.slider.fillRect = customSlider.dynamicAttributes;
        customSlider.dynamicAttributeFillerImage.color = new Color(0, 251, 255, 255);
    }

    private static void SwitchSliderLoaded(CustomSlider customSlider)
    {
        customSlider.slider.fillRect = customSlider.loadedAttributes;
    }
}
