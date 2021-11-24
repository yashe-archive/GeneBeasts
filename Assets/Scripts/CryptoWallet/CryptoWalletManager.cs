using TMPro;
using UnityEngine;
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
        walletScreen.SetActive(true);
        walletAddress.text = "";
        walletWarning.text = "";
        
        walletContinue.onClick.RemoveAllListeners();
        walletContinue.onClick.AddListener(delegate
        {
            if (walletAddress.text == "admin")
            {
                walletScreen.SetActive(false);
                walletWarning.text = "Logging you in!";
                EventManager.SetupTeamSizeScreen?.Invoke();
            }
            else
            {
                walletWarning.text = "InValid Address";
            }
        });
        
        walletBack.onClick.RemoveAllListeners();
        walletBack.onClick.AddListener(delegate
        {
            //TODO Wallet back is home screen
        });
    }
}
