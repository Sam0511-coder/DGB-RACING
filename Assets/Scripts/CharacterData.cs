
using System;

[Serializable]
public class CharacterData
{
    public string playerName;
    public string region;
    public float height;
    public string description;

    public CharacterData(
        string name,
        string map,
        float playerHeight,
        string info)
    {
        playerName = name;
        region = map;
        height = playerHeight;
        description = info;
    }
}
