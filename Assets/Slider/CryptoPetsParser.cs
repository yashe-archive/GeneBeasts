using Newtonsoft.Json;

public class CryptoPetsParser
{
    [JsonProperty("CryptoPet")]
    public CryptoPet CryptoPet{ get; set; }
}
    
public class CryptoPet
{
    [JsonProperty("ability_slots")]
    public long AbilitySlots { get; set; }

    [JsonProperty("attribute_slots")]
    public long AttributeSlots { get; set; }

    [JsonProperty("attributes")]
    public Attributes Attributes { get; set; }

    [JsonProperty("epoch")]
    public long Epoch { get; set; }

    [JsonProperty("generation")]
    public long Generation { get; set; }

    [JsonProperty("image")]
    public string Image { get; set; }

    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("special_attack_slots")]
    public long SpecialAttackSlots { get; set; }

    [JsonProperty("species_rarity")]
    public string SpeciesRarity { get; set; }

    [JsonProperty("traits")]
    public Traits Traits { get; set; }

    [JsonProperty("types")]
    public string Types { get; set; }
}

public class Attributes
{
    [JsonProperty("ATT")]
    public long Att { get; set; }

    [JsonProperty("DEF")]
    public long Def { get; set; }

    [JsonProperty("DEX")]
    public long Dex { get; set; }

    [JsonProperty("HP")]
    public long Hp { get; set; }

    [JsonProperty("SPD")]
    public long Spd { get; set; }

    [JsonProperty("STA")]
    public long Sta { get; set; }
}

public class Traits
{
    [JsonProperty("background")]
    public string Background { get; set; }

    [JsonProperty("crypto_logos")]
    public string CryptoLogos { get; set; }

    [JsonProperty("egg_shell")]
    public string EggShell { get; set; }
}