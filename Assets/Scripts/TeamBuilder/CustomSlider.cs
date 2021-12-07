using UnityEngine;
using UnityEngine.UI;

public class CustomSlider : MonoBehaviour
{
    public Slider slider;
    //Preloaded values from json are loaded first
    public RectTransform loadedAttributes;
    //User
    public RectTransform dynamicAttributes;
    public Image dynamicAttributeFillerImage;

    private void Awake()
    {
        
        //Set the minimum and maximum slider values for all sliders
        slider.maxValue = 180;
        slider.minValue = 0;
    }
}
