using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonsHighlighter : MonoBehaviour
{
    public Toggle toggle;
    public Sprite selected;
    public Sprite unselected;
    public Image toggleImage;
    public TextMeshProUGUI text;
    
    private void Start()
    {
        toggle.onValueChanged.AddListener(delegate { SwitchToggle(toggle); });
        SwitchToggle(toggle);
    }

    private void SwitchToggle(Toggle change)
    {
        if (change.isOn)
        {
            toggleImage.sprite = selected;
            text.color = new Color32(150, 75, 0, 255);
        }
        else
        {
            toggleImage.sprite = unselected;
            text.color = new Color32(255, 255, 255, 255);
        }
    }
}
