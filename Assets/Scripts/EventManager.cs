using System;
using UnityEngine;

public class EventManager : MonoBehaviour
{
    public static Action SetupWalletScreen;
    public static Action SetupTeamSizeScreen;
    public static Action<int> SetTeamSize;
    public static Action SetupAvailableCryptoPetsScreen;

}
