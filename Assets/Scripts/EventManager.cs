using System;
using System.Collections.Generic;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static Action SetupWalletScreen;
    public static Action SetupTeamSizeScreen;
    public static Action<int> SetupAvailableCryptoPetsScreen;
    public static Action<Dictionary<string, Tuple<Sprite, CryptoPet>>> SetupTeamBuilder;
    public static Action<DraggableComponent> AddedToken;
    public static Action<DraggableComponent> RemovedToken;
    public static Action ResetTokenHandlers;

}
