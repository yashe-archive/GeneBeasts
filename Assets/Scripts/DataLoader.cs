using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DataLoader : MonoBehaviour
{
    [Header("Wallet Address Screen")]
    public TMP_InputField walletAddress;
    public Button walletContinue;
    public Button walletBack;
    public TextMeshProUGUI walletWarning;
    
    [Header("Team Size Screen")]
    public Toggle threePets;
    public Toggle sixPets;
    public Toggle ninePets;
    public Button teamSizeContinue;
    public Button teamSizeBack;
    
    [Header("Available CryptoPets Screen")]
    // Start is called before the first frame update
    public GameObject cryptoPetsPrefab;
    public GameObject scrollViewContent;
    public Button availableContinue;
    public Button availableBack;
    
    [Header("CryptoPets Data Screen")]
    public CustomSlider attSlider;
    public CustomSlider defSlider;
    public CustomSlider dexSlider;
    public CustomSlider hpSlider;
    public CustomSlider spdSlider;
    public CustomSlider staSlider;
    
    

    private void SetupWalletScreen()
    {
        walletAddress.text = "";
        
        walletContinue.onClick.RemoveAllListeners();
        walletContinue.onClick.AddListener(delegate
        {
            
        });
        
        walletBack.onClick.RemoveAllListeners();
        walletBack.onClick.AddListener(delegate
        {
            
        });
    }
    
    private void SetupTeamSize()
    {
        teamSizeContinue.onClick.RemoveAllListeners();
        teamSizeContinue.onClick.AddListener(delegate
        {
            
        });
        
        teamSizeBack.onClick.RemoveAllListeners();
        teamSizeBack.onClick.AddListener(delegate
        {
            
        });
    }
    
    private void SetupAvailableCryptoPetsScreen()
    {
        availableContinue.onClick.RemoveAllListeners();
        availableContinue.onClick.AddListener(delegate
        {
            
        });
        
        availableBack.onClick.RemoveAllListeners();
        availableBack.onClick.AddListener(delegate
        {
            
        });
    }

    private void Start()
    {
        foreach (var asset in cryptoPetAssets)
        {
            LoadAssetsFromResources(asset);
        }

        foreach (var cryptoPet in CryptoPetsLoaded)
        {
            var cryptoPetSpawned = Instantiate(cryptoPetsPrefab, scrollViewContent.transform);
            cryptoPetSpawned.GetComponent<Image>().sprite = cryptoPet.Value.Item1;

           
            
            //Get the current attributes from the 
            //const float maxFillAmount = 360f;
            // cryptoPetSpawned.GetComponent<Button>().onClick.AddListener(delegate
            // {
            //     SwitchSliderLoaded(attSlider);
            //     SwitchSliderLoaded(defSlider);
            //     SwitchSliderLoaded(dexSlider);
            //     SwitchSliderLoaded(hpSlider);
            //     SwitchSliderLoaded(spdSlider);
            //     SwitchSliderLoaded(staSlider);
            //     
            //     
            //     attSlider.slider.value = cryptoPet.Value.Item2.Attributes.Att/maxFillAmount;
            //     SwitchSliderDynamic(attSlider);
            //     attSlider.slider.value = cryptoPet.Value.Item2.Attributes.Att/maxFillAmount;
            //     
            //     defSlider.slider.value = cryptoPet.Value.Item2.Attributes.Def/maxFillAmount;
            //     SwitchSliderDynamic(defSlider);
            //     dexSlider.slider.value = cryptoPet.Value.Item2.Attributes.Dex/maxFillAmount;
            //     SwitchSliderDynamic(dexSlider);
            //     hpSlider.slider.value = cryptoPet.Value.Item2.Attributes.Hp/maxFillAmount;
            //     SwitchSliderDynamic(hpSlider);
            //     spdSlider.slider.value = cryptoPet.Value.Item2.Attributes.Spd/maxFillAmount;
            //     SwitchSliderDynamic(spdSlider);
            //     staSlider.slider.value = cryptoPet.Value.Item2.Attributes.Sta/maxFillAmount;
            //     SwitchSliderDynamic(staSlider);
            // });
            
        }

    }

    private static void SwitchSliderDynamic(CustomSlider customSlider)
    {
        customSlider.slider.fillRect = customSlider.dynamicAttributes;
        customSlider.dynamicAttributeFillerImage.color = new Color(0, 251, 255, 255);
    }

    private static void SwitchSliderLoaded(CustomSlider customSlider)
    {
        customSlider.slider.fillRect = customSlider.loadedAttributes;
    }
    
    private List<string> cryptoPetAssets = new List<string>
    {
        "CryptoPet1",
        "CryptoPet2",
        "CryptoPet3",
        "CryptoPet4",
        "CryptoPet5",
        "CryptoPet6",
        "CryptoPet7",
        "CryptoPet8",
        "CryptoPet9",
        "CryptoPet10",
        "CryptoPet11",
        "CryptoPet12",
        "CryptoPet13",
        "CryptoPet14"
    };

    private Dictionary<string, Tuple<Sprite,CryptoPet>> CryptoPetsLoaded = new Dictionary<string, Tuple<Sprite,CryptoPet>>();


    //Loading CryptoPets Json From Unity Resource Folder 
    private void LoadAssetsFromResources(string assetId)
    {
        //Load CryptoPet json from resources
        var jsonFilePath = "Jsons/" + assetId + "Json";
        var loadedJsonFile = Resources.Load<TextAsset>(jsonFilePath);
        
       
        //Converting CryptoPet Json with #Identifier as a key-pair object
        var jsonFile = JsonConvert.DeserializeObject<Dictionary<string,CryptoPet>>(loadedJsonFile.ToString());
     
        //Using #Identifier key to parse the result into user defined class
        var cryptoPetId = jsonFile.Keys.FirstOrDefault();
        var cryptoPetJson = jsonFile[cryptoPetId];
        

        //Load Image for corresponding AssetId
        var imageFilePath = "Images/" + assetId + "Image";
        var cryptoPetImage = Resources.Load<Sprite>(imageFilePath);
        
        //Load cryptoPetId as key with image and json as values into a dictionary
        CryptoPetsLoaded.Add(cryptoPetId, new Tuple<Sprite,CryptoPet>(cryptoPetImage,cryptoPetJson));
    }
}
