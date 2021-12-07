using UnityEngine;

public class Token : MonoBehaviour
{
    //Attached to each of token object
    //Assign a token enum to the currentToken from the dropdown in the inspector
    public Tokens currentToken;
  
    //Token enums, to know which token is added/removed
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
