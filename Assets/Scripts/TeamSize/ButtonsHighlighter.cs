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
        //Clearing residual event listeners if any
        toggle.onValueChanged.RemoveAllListeners();
        
        //Add event listener to all three team size buttons
        toggle.onValueChanged.AddListener(
            delegate
            {
                SwitchToggle(toggle);
            });
        
        //Call first event in the Start to activate the default state
        SwitchToggle(toggle);
    }

    private void SwitchToggle(Toggle change)
    {
        //Changing the button sprite and text color depending of the status of the toggle button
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
