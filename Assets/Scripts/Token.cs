using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Token : MonoBehaviour
{
    public Tokens currentToken;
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
        DexterityBronze
    }
}
