using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using UnityEngine;
using UnityEngine.UI;

public class AvailableCryptoPetsManager : MonoBehaviour
{
    
    public GameObject availableCryptoPetsScreen;
    public GameObject cryptoPetsPrefab;
    public GameObject scrollViewContent;
    public Button availableContinue;
    public Button availableBack;
    
    
    private void OnEnable()
    {
        EventManager.SetupAvailableCryptoPetsScreen += SetupAvailableCryptoPetsScreen;
    }
    private void OnDisable()
    {
        EventManager.SetupAvailableCryptoPetsScreen -= SetupAvailableCryptoPetsScreen;
    }
    
    
    private void SetupAvailableCryptoPetsScreen()
    {
        availableCryptoPetsScreen.SetActive(true);
        
        foreach (var asset in _cryptoPetAssets)
        {
            LoadAssetsFromResources(asset);
        }
        foreach (var cryptoPet in _cryptoPetsLoaded)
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
        
        availableContinue.onClick.RemoveAllListeners();
        availableContinue.onClick.AddListener(delegate
        {
            
        });
        
        availableBack.onClick.RemoveAllListeners();
        availableBack.onClick.AddListener(delegate
        {
            availableCryptoPetsScreen.SetActive(false);
            EventManager.SetupTeamSizeScreen?.Invoke();
        });
    }
    
    private readonly List<string> _cryptoPetAssets = new List<string>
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

    private readonly Dictionary<string, Tuple<Sprite,CryptoPet>> _cryptoPetsLoaded = new Dictionary<string, Tuple<Sprite,CryptoPet>>();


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
        if (cryptoPetId == null) return;
        
        var cryptoPetJson = jsonFile[cryptoPetId];
        

        //Load Image for corresponding AssetId
        var imageFilePath = "Images/" + assetId + "Image";
        var cryptoPetImage = Resources.Load<Sprite>(imageFilePath);
        
        //Load cryptoPetId as key with image and json as values into a dictionary
        _cryptoPetsLoaded.Add(cryptoPetId, new Tuple<Sprite,CryptoPet>(cryptoPetImage,cryptoPetJson));
    }

}
