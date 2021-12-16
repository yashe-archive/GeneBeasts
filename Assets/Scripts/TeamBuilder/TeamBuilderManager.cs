using System;
using System.Collections.Generic;
using System.Linq;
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
    public GameObject scrollViewContent;
    public Button teamBuilderBack;
    

    public List<RectTransform> tokens = new List<RectTransform>();
   
    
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
        
        foreach (Transform child in scrollViewContent.transform) {
            Destroy(child.gameObject);
        }
        foreach (var cryptoPet in selectedCryptoPetz)
        {
            var cryptoPetSpawned = Instantiate(teamPrefab, scrollViewContent.transform);
            cryptoPetSpawned.GetComponent<Image>().sprite = cryptoPet.Value.Item1;
            //Get the current attributes from the 
          
            cryptoPetSpawned.GetComponent<Button>().onClick.AddListener(delegate
            {
                if (_currentSelectedCryptoPet == cryptoPet.Key) return;
                _currentSelectedCryptoPet = cryptoPet.Key;
                ResetTokenPositions();
                chosenPet.sprite = cryptoPet.Value.Item1;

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


    private readonly Dictionary<Token.Tokens, int> _tokenValue = new Dictionary<Token.Tokens, int>
    {
        {
            Token.Tokens.Health, 10
        },

        {
            Token.Tokens.AttackBronze, 12
        },
        {
            Token.Tokens.AttackGold, 14
        },

        {
            Token.Tokens.DefenseBronze, 16
        },
        {
            Token.Tokens.DefenseSilver, 18
        },

        {
            Token.Tokens.DexterityBronze, 20
        },

        {
            Token.Tokens.SpeedBronze, 22
        },
        {
            Token.Tokens.SpeedGold, 24
        },

        {
            Token.Tokens.StaminaBronze, 26
        },
        {
            Token.Tokens.StaminaSilver, 28
        }
    };
    private void OnItemRemoved(DraggableComponent obj)
    {
        AddRemoveValuesFromSliders(obj.GetComponent<Token>().currentToken, false);
    }

    private void OnItemDropped(DraggableComponent obj)
    {
        AddRemoveValuesFromSliders(obj.GetComponent<Token>().currentToken, true);
    }

    private void AddRemoveValuesFromSliders(Token.Tokens token, bool addValue)
    {
        switch (token)
        {
            case Token.Tokens.Health:
                AddRemoveValues(hpSlider.slider, addValue);
                break;
                
            case Token.Tokens.AttackBronze:
            case Token.Tokens.AttackGold:
                AddRemoveValues(attSlider.slider, addValue);
                break;
            
            case Token.Tokens.DefenseBronze:
            case Token.Tokens.DefenseSilver:
                AddRemoveValues(defSlider.slider, addValue);
                break;
            
            case Token.Tokens.DexterityBronze:
                AddRemoveValues(dexSlider.slider, addValue);
                break;
            
            case Token.Tokens.SpeedBronze:
            case Token.Tokens.SpeedGold:
                AddRemoveValues(spdSlider.slider, addValue);
                break;
            
            case Token.Tokens.StaminaBronze:
            case Token.Tokens.StaminaSilver:
                AddRemoveValues(staSlider.slider, addValue);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(token), token, null);
        }
    }

    private void AddRemoveValues(Slider slider, bool addValue)
    {
        var currentValue = GetSliderValue(slider);
        
        if (addValue)
        {
            currentValue += _tokenValue[Token.Tokens.Health];
        }
        else
        {
            currentValue -= _tokenValue[Token.Tokens.Health];
        }

        SetSliderValue(slider, currentValue);
    }

    private void ResetTokenPositions()
    {
        foreach (var token in tokens)
        {
            token.localPosition = new Vector3(0, 0, 0);
        }
        EventManager.ResetTokenHandlers?.Invoke();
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
}
