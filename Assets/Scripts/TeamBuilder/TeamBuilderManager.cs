using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TeamBuilderManager : MonoBehaviour
{
    public CustomSlider attSlider;
    public CustomSlider defSlider;
    public CustomSlider dexSlider;
    public CustomSlider hpSlider;
    public CustomSlider spdSlider;
    public CustomSlider staSlider;

    public Image chosenPet;
    public GameObject teamBuilderScreen;
    public GameObject teamPrefab;
    public GameObject teamScrollViewContent;
    public Button teamBuilderBack;

    public ScrollRect tokenScrollViewContent;
    
    public List<DraggableComponent> tokens;
    public List<EquipmentSlot> tokenSlots;
    public Dictionary<string, Dictionary<DraggableComponent,EquipmentSlot>> cryptoPetsEquipedToken;


    private void OnEnable()
    {
        EventManager.SetupTeamBuilder += SetupTeamBuilderScreen;
        EventManager.AddedToken += OnItemDropped;
        EventManager.RemovedToken += OnItemRemoved;
    }
    private void OnDisable()
    {
        EventManager.SetupTeamBuilder -= SetupTeamBuilderScreen;
        EventManager.AddedToken -= OnItemDropped;
        EventManager.RemovedToken -= OnItemRemoved;
    }

    private string _currentSelectedCryptoPet;
    private void SetupTeamBuilderScreen(int limit, Dictionary<string, Tuple<Sprite, CryptoPet>> selectedCryptoPetz)
    {
        teamBuilderScreen.SetActive(true);
        _currentSelectedCryptoPet = null;
        
        tokenScrollViewContent.verticalNormalizedPosition = 1f;
        
        foreach (Transform child in teamScrollViewContent.transform) {
            Destroy(child.gameObject);
        }

        cryptoPetsEquipedToken = new Dictionary<string, Dictionary<DraggableComponent,EquipmentSlot>>();
        ResetTokens();
        
        foreach (var cryptoPet in selectedCryptoPetz)
        {
            var cryptoPetSpawned = Instantiate(teamPrefab, teamScrollViewContent.transform);
            cryptoPetSpawned.GetComponent<Image>().sprite = cryptoPet.Value.Item1;
            //Get the current attributes from the 
            cryptoPetsEquipedToken.Add(cryptoPet.Key, new Dictionary<DraggableComponent, EquipmentSlot>());
            
            cryptoPetSpawned.GetComponent<Button>().onClick.AddListener(delegate
            {
                if (_currentSelectedCryptoPet == cryptoPet.Key)
                {
                    return;
                }
                _currentSelectedCryptoPet = cryptoPet.Key;
               
                chosenPet.sprite = cryptoPet.Value.Item1;
                ResetTokenPositions();
                //Fill Att Slider
                SwitchSliderLoaded(attSlider);
                SetSliderValue(attSlider.slider, cryptoPet.Value.Item2.Attributes.Att);
                    
                SwitchSliderDynamic(attSlider);
                SetSliderValue(spdSlider.slider, cryptoPet.Value.Item2.Attributes.Att);

                //Fill def Slider
                SwitchSliderLoaded(defSlider);
                SetSliderValue(defSlider.slider, cryptoPet.Value.Item2.Attributes.Def);
                    
                SwitchSliderDynamic(defSlider);
                SetSliderValue(defSlider.slider, cryptoPet.Value.Item2.Attributes.Def);
                   

                //Fill dex Slider
                SwitchSliderLoaded(dexSlider);
                SetSliderValue(dexSlider.slider, cryptoPet.Value.Item2.Attributes.Dex);
                 
                SwitchSliderDynamic(dexSlider);
                SetSliderValue(dexSlider.slider, cryptoPet.Value.Item2.Attributes.Dex);
               

                //Fill hp Slider
                SwitchSliderLoaded(hpSlider);
                SetSliderValue(hpSlider.slider, cryptoPet.Value.Item2.Attributes.Hp);
                 
                SwitchSliderDynamic(hpSlider);
                SetSliderValue(hpSlider.slider, cryptoPet.Value.Item2.Attributes.Hp);
                  

                //Fill spd Slider
                SwitchSliderLoaded(spdSlider);
                SetSliderValue(spdSlider.slider, cryptoPet.Value.Item2.Attributes.Spd);
                    
                SwitchSliderDynamic(spdSlider);
                SetSliderValue(spdSlider.slider, cryptoPet.Value.Item2.Attributes.Spd);

                //Fill sta Slider
                SwitchSliderLoaded(staSlider);
                SetSliderValue(staSlider.slider, cryptoPet.Value.Item2.Attributes.Sta);
                    
                SwitchSliderDynamic(staSlider);
                SetSliderValue(staSlider.slider, cryptoPet.Value.Item2.Attributes.Sta);
                EquipTokens();
             
            });
            if (selectedCryptoPetz.First().Key == cryptoPet.Key)
            {
                cryptoPetSpawned.GetComponent<Button>().onClick.Invoke();
            }
        }
        
        teamBuilderBack.onClick.RemoveAllListeners();
        teamBuilderBack.onClick.AddListener(delegate
        {
            //Navigate back to Available Petz Screen
                
            //Turn off team builder screen
            teamBuilderScreen.SetActive(false);
                
            //Invoke event to navigate back to Available Petz Screen
            EventManager.SetupAvailableCryptoPetzScreen?.Invoke(limit);
        });
        
    }

    private static void SetSliderValue(Slider slider, float value)
    {
        slider.value = value;
    }
    private static float GetSliderValue(Slider slider)
    {
        return slider.value;
    }


    private readonly Dictionary<Tokens, int> _tokenValue = new Dictionary<Tokens, int>
    {
        {
            Tokens.Health, 10
        },

        {
            Tokens.AttackBronze, 12
        },
        {
            Tokens.AttackGold, 14
        },

        {
            Tokens.DefenseBronze, 16
        },
        {
            Tokens.DefenseSilver, 18
        },

        {
            Tokens.DexterityBronze, 20
        },

        {
            Tokens.SpeedBronze, 22
        },
        {
            Tokens.SpeedGold, 24
        },

        {
            Tokens.StaminaBronze, 26
        },
        {
            Tokens.StaminaSilver, 28
        }
        ,
        {
            Tokens.AttackSilver, 15
        }
        ,
        {
            Tokens.DefenseSilver2, 20
        }
        ,
        {
            Tokens.HealthSilver, 25
        },
        {
            Tokens.StaminaSilver2, 28
        }
    };
    private void OnItemRemoved(DraggableComponent obj)
    {
        if (cryptoPetsEquipedToken[_currentSelectedCryptoPet].ContainsKey(obj))
        {
            cryptoPetsEquipedToken[_currentSelectedCryptoPet].Remove(obj);
        }
        AddRemoveValuesFromSliders(obj.GetComponent<DraggableComponent>().tokenType, false);
    }

    private void OnItemDropped(DraggableComponent obj, EquipmentSlot slot)
    {
        if (!cryptoPetsEquipedToken[_currentSelectedCryptoPet].ContainsKey(obj))
        {
            cryptoPetsEquipedToken[_currentSelectedCryptoPet].Add(obj, slot);
        }
        AddRemoveValuesFromSliders(obj.GetComponent<DraggableComponent>().tokenType, true);
        
    }

    private void AddRemoveValuesFromSliders(Tokens tokenObj, bool addValue)
    {
        switch (tokenObj)
        {
            case Tokens.HealthSilver:
            case Tokens.Health:
                AddRemoveValues(hpSlider.slider, addValue);
                break;
            
            case Tokens.AttackSilver:
            case Tokens.AttackBronze:
            case Tokens.AttackGold:
                AddRemoveValues(attSlider.slider, addValue);
                break;
            
            case Tokens.DefenseSilver2:
            case Tokens.DefenseBronze:
            case Tokens.DefenseSilver:
                AddRemoveValues(defSlider.slider, addValue);
                break;
            
            case Tokens.DexterityBronze:
                AddRemoveValues(dexSlider.slider, addValue);
                break;
            
            case Tokens.SpeedBronze:
            case Tokens.SpeedGold:
                AddRemoveValues(spdSlider.slider, addValue);
                break;
            
            case Tokens.StaminaSilver2:
            case Tokens.StaminaBronze:
            case Tokens.StaminaSilver:
                AddRemoveValues(staSlider.slider, addValue);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(tokenObj), tokenObj, null);
        }
    }

    private void AddRemoveValues(Slider slider, bool addValue)
    {
        var currentValue = GetSliderValue(slider);
        
        if (addValue)
        {
            currentValue += _tokenValue[Tokens.Health];
        }
        else
        {
            currentValue -= _tokenValue[Tokens.Health];
        }

        SetSliderValue(slider, currentValue);
    }

    private void ResetTokenPositions()
    {
        ResetTokens();

        foreach (var obj in tokens)
        {
            foreach (var keyValuePair in cryptoPetsEquipedToken)
            {
                if (keyValuePair.Key != _currentSelectedCryptoPet)
                {
                    if (keyValuePair.Value.ContainsKey(obj))
                    {
                        obj.currentSlot.currentItem = null;
                        obj.gameObject.SetActive(false);
                    }
                }
            }
            
        }
    }

    private void ResetTokens()
    {
        foreach (var obj in tokens)
        {
            obj.GetComponent<RectTransform>().localPosition = new Vector3(0, 0, 0);
        }
        EventManager.ResetTokensAndAttributeSlots?.Invoke();
        
        for (var i = 0; i < tokens.Count; i++)
        {
            tokens[i].currentSlot = tokenSlots[i];
        }
        for (var i = 0; i < tokenSlots.Count; i++)
        {
            tokenSlots[i].currentItem = tokens[i];
        }
        for (var i = 0; i < tokens.Count; i++)
        {
            tokens[i].transform.SetParent(tokenSlots[i].transform);
        }

        foreach (var obj in tokens)
        {
            obj.gameObject.SetActive(true);
        }

    }
    private void EquipTokens()
    {
        var dict = cryptoPetsEquipedToken[_currentSelectedCryptoPet].
            ToDictionary( t => t.Key, t => t.Value );
       
        EventManager.FillIntoAttributeSlots?.Invoke(dict);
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
    public enum SlotType 
    {    
        TokenSlot = 0, 
        AttributeSlot = 1
    }

    public enum AttributeSlots
    {
        AttSlot0 = 0,
        AttSlot1 = 1,
        AttSlot2 = 2,
        AttSlot3 = 3,
        AttSlot4 = 4,
        AttSlot5 = 5,
        AttSlot6 = 6
    }
    public enum Tokens{
        
        Health,
        StaminaSilver,
        DefenseSilver,
        AttackGold,
        SpeedGold,
        AttackBronze,
        SpeedBronze,
        StaminaBronze,
        DefenseBronze,
        DexterityBronze,
        AttackSilver,
        DefenseSilver2,
        HealthSilver,
        StaminaSilver2
    }
    
    
    public TMP_InputField inputField;
    public bool showTilesWhenNoTagFound;
    public Button searchButton;
    public TextMeshProUGUI noTokenFound;
    private void Start ()
    {
        inputField.onEndEdit.AddListener(Search);
        searchButton.onClick.AddListener(()=>
        {
            Search(inputField.text);
        });
        noTokenFound.gameObject.SetActive(false);
    }

    private void Search(string inputFieldString)
    {
        GridReset(tokenSlots,true);
        
        //For Tags linked with Game Objects
        RearrangeGrid(inputFieldString.ToLower());
    }

    private static void GridReset(IEnumerable<EquipmentSlot> tileList, bool state)
    {
        foreach (var tile in tileList)
        {
            tile.gameObject.SetActive(state);
        }
    }

    private void RearrangeGrid(string searchTag)
    {
       // var visibleTiles = tokenSlots.Where(variable => searchTag == variable.currentItem.tokenType.ToString().ToLower()).ToList();
        var visibleTiles = new List<EquipmentSlot>();

        if (!string.IsNullOrEmpty(searchTag))
        {
            foreach (var variable in tokenSlots)
            {
                if (variable.currentItem != null && variable.currentItem.gameObject.name.ToLower().Contains(searchTag))
                    visibleTiles.Add(variable);
            }
        }
        else
        {
            visibleTiles = tokenSlots;
        }

        var tempTileList = visibleTiles.ToList();

        noTokenFound.gameObject.SetActive(tempTileList.Count <= 0);

        var hiddenTiles = tokenSlots.Except(tempTileList).ToList();
        if (!showTilesWhenNoTagFound)
        {
            GridReset(hiddenTiles,false);
        }
        foreach (var tile in tempTileList)
        {
            tile.transform.SetSiblingIndex(0);
        }
    }
}
