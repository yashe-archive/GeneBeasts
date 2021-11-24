using System;
using UnityEngine;
using UnityEngine.UI;

public class CustomSlider : MonoBehaviour
{
    public Slider slider;
    public RectTransform loadedAttributes;
    public RectTransform dynamicAttributes;
    public Image dynamicAttributeFillerImage;

    private void Awake()
    {
        slider.maxValue = 180;
        slider.minValue = 0;
    }
}
