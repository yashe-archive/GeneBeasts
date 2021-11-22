using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LinkValidator : MonoBehaviour
{
    public TMP_InputField textEntered;
    public TextMeshProUGUI toastText;
    public string str = "admin";
    

    public void Validate()
    {
        string str2 = textEntered.text;
        toastText.text = str == str2 ? "Success!" : "Wrong Address";
    }
    
}
