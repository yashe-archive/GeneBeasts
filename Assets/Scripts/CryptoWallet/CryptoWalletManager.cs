using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CryptoWalletManager : MonoBehaviour
{
    public GameObject walletScreen;
    public TMP_InputField walletAddress;
    public Button walletContinue;
    public Button walletBack;
    public TextMeshProUGUI walletWarning;

    private void OnEnable()
    {
        EventManager.SetupWalletScreen += SetupWalletScreen;
        SetupWalletScreen();
        
    }
    private void OnDisable()
    {
        EventManager.SetupWalletScreen -= SetupWalletScreen;
    }
    

    private void SetupWalletScreen()
    {
        //Clearing existing wallet address or warning text 
        //Turning on wallet screen
        walletScreen.SetActive(true);
        walletAddress.text = "";
        walletWarning.text = "";
        
        
        walletAddress.onSubmit.AddListener(CheckTheWalletAddress);
        
        //Clearing residual event listeners if any
        walletContinue.onClick.RemoveAllListeners();
        walletContinue.onClick.AddListener(delegate
        {
            //Wallet address entered by the user is Checked here
            //For the demo address "CRYPTOPETZ" non-case-sensitive is used
            CheckTheWalletAddress(walletAddress.text);
        });
        
        //Clearing residual event listeners if any
        walletBack.onClick.RemoveAllListeners();
        walletBack.onClick.AddListener(delegate
        {
            //Navigate back to home screen if back button is pressed
                
            //Turn off wallet screen
            walletScreen.SetActive(false);
                
            //Invoke event to navigate back to home screen
            SceneManager.LoadScene(0, LoadSceneMode.Single);
        });
        
    }

    private void CheckTheWalletAddress(string walletAddressEntered)
    {
        if (walletAddress.wasCanceled)
            return;
        
        if (string.Equals(walletAddress.text, "Cryptopetz", StringComparison.OrdinalIgnoreCase))
        {
            //Invoke event to setup team size screen
            walletScreen.SetActive(false);
            walletWarning.text = "Logging you in!";
            
            EventManager.SetupTeamSizeScreen?.Invoke();
        }
        else
        {
            //Display warning text that the address entered is invalid
                
            walletWarning.text = "InValid Address";
        }
    }
}
