using System;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    //Action Event to show Wallet screen
    public static Action SetupWalletScreen;
    
    //Action Event to show Team Size screen
    public static Action SetupTeamSizeScreen;
    
    //Action Event to pass the selected number of size to available crypto pets screen
    public static Action<int> SetupAvailableCryptoPetzScreen;
    
    //Action Event to  pass the selected pets to team builder screen 
    public static Action<int, Dictionary<string, Tuple<Sprite, CryptoPet>>> SetupTeamBuilder;
    
    //Action Event to notify that a token is added
    public static Action<DraggableComponent, EquipmentSlot> AddedToken;
    
    //Action Event to notify that a token is removed
    public static Action<DraggableComponent> RemovedToken;
    
    //Action Event to reset tokens
    public static Action<Dictionary<DraggableComponent,EquipmentSlot>> FillIntoAttributeSlots;

    public static Action ResetTokensAndAttributeSlots;

    public static Action<DraggableComponent> AddTokenToAttributes;
}
