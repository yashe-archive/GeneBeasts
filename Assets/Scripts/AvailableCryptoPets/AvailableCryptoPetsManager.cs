using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AvailableCryptoPetsManager : MonoBehaviour
{
    
    public GameObject availableCryptoPetsScreen;
    public GameObject cryptoPetsPrefab;
    public GameObject scrollViewContent;
    public ScrollRect scrollViewRect;
    public Button availableContinue;
    public Button availableBack;
    public TextMeshProUGUI warningText;
    
    
    private void OnEnable()
    {
        EventManager.SetupAvailableCryptoPetzScreen += SetupAvailableCryptoPetsScreen;
    }
    private void OnDisable()
    {
        EventManager.SetupAvailableCryptoPetzScreen -= SetupAvailableCryptoPetsScreen;
    }
    

    private Dictionary<string, Tuple<Sprite,CryptoPet>> _cryptoPetsSelected = new Dictionary<string, Tuple<Sprite,CryptoPet>>();
    private void SetupAvailableCryptoPetsScreen(int limit)
    {
        availableCryptoPetsScreen.SetActive(true);
        _cryptoPetsLoaded = new Dictionary<string, Tuple<Sprite, CryptoPet>>();
        warningText.text = "";
        foreach (var asset in _cryptoPetAssets)
        {
            LoadAssetsFromResources(asset);
        }

        foreach (Transform child in scrollViewContent.transform) {
            Destroy(child.gameObject);
        }

        scrollViewRect.verticalNormalizedPosition = 1f;

        _cryptoPetsSelected = new Dictionary<string, Tuple<Sprite, CryptoPet>>();
        foreach (var cryptoPet in _cryptoPetsLoaded)
        {
            var cryptoPetSpawned = Instantiate(cryptoPetsPrefab, scrollViewContent.transform);
            cryptoPetSpawned.GetComponent<AvailableCryptoPet>().petImage.sprite = cryptoPet.Value.Item1;
            
            // cryptoPetSpawned.GetComponent<Button>().targetGraphic =
            //     cryptoPetSpawned.GetComponent<AvailableCryptoPet>().normalState;
            
            //Clearing residual event listeners if any
            cryptoPetSpawned.GetComponent<Button>().onClick.RemoveAllListeners();
            cryptoPetSpawned.GetComponent<Button>().onClick.AddListener(delegate
            {
                warningText.text = "";
                if (_cryptoPetsSelected.ContainsKey(cryptoPet.Key))
                {
                  
                    cryptoPetSpawned.GetComponent<AvailableCryptoPet>().selectedState.gameObject.SetActive(false);
                    cryptoPetSpawned.GetComponent<AvailableCryptoPet>().normalState.gameObject.SetActive(true);

                    // cryptoPetSpawned.GetComponent<Button>().targetGraphic =
                    //     cryptoPetSpawned.GetComponent<AvailableCryptoPet>().normalState;
                    
                    _cryptoPetsSelected.Remove(cryptoPet.Key);
                }
                else
                {
                    if (_cryptoPetsSelected.Count < limit)
                    {
                        cryptoPetSpawned.GetComponent<AvailableCryptoPet>().selectedState.gameObject.SetActive(true);
                        cryptoPetSpawned.GetComponent<AvailableCryptoPet>().normalState.gameObject.SetActive(false);
                        
                        // cryptoPetSpawned.GetComponent<Button>().targetGraphic =
                        //     cryptoPetSpawned.GetComponent<AvailableCryptoPet>().selectedState;
                        
                        _cryptoPetsSelected.Add(cryptoPet.Key, new Tuple<Sprite, CryptoPet>(cryptoPet.Value.Item1, cryptoPet.Value.Item2));
                    }
                    else
                    {
                        warningText.text = "Max Limit Reached";
                    }
                }
            });
        }
        
        //Clearing residual event listeners if any
        availableContinue.onClick.RemoveAllListeners();
        availableContinue.onClick.AddListener(delegate
        {
            if (_cryptoPetsSelected.Count == limit)
            {
                availableCryptoPetsScreen.SetActive(false);
                EventManager.SetupTeamBuilder?.Invoke(limit, _cryptoPetsSelected);
            }
            else
            {
                warningText.text = "Please select " + limit + " CryptoPetz to continue";
            }
            
        });
        
        //Clearing residual event listeners if any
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

    private Dictionary<string, Tuple<Sprite,CryptoPet>> _cryptoPetsLoaded = new Dictionary<string, Tuple<Sprite,CryptoPet>>();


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
