
using System;
using UnityEngine;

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

public class CharacterDatabase : MonoBehaviour
{
    public CharacterData[] characters;

    private void Awake()
    {
        characters = new CharacterData[]
        {
            // NY-Ville
            new CharacterData("Mike Carter", "NY-Ville", 1.80f, "New York racer"),
            new CharacterData("Jayden Brooks", "NY-Ville", 1.78f, "Street racer"),
            new CharacterData("Alex Rivera", "NY-Ville", 1.75f, "Urban racer"),
            new CharacterData("Chris Walker", "NY-Ville", 1.82f, "Night racer"),

            // Sahkar Desert
            new CharacterData("Amir Rahmon", "Sahkar Desert", 1.77f, "Desert racer"),
            new CharacterData("Farid Nazar", "Sahkar Desert", 1.73f, "Desert racer"),
            new CharacterData("Karim Said", "Sahkar Desert", 1.79f, "Desert racer"),
            new CharacterData("Rustam Bek", "Sahkar Desert", 1.81f, "Desert racer"),

            // Rainford
            new CharacterData("Oliver Blake", "Rainford", 1.80f, "London racer"),
            new CharacterData("Harry Collins", "Rainford", 1.76f, "London racer"),
            new CharacterData("Ethan Scott", "Rainford", 1.83f, "London racer"),
            new CharacterData("Daniel Reed", "Rainford", 1.78f, "London racer"),

            // Zimograd
            new CharacterData("Maksim Volkov", "Zimograd", 1.82f, "Winter racer"),
            new CharacterData("Artem Sokolov", "Zimograd", 1.79f, "Winter racer"),
            new CharacterData("Nikita Orlov", "Zimograd", 1.75f, "Winter racer"),
            new CharacterData("Denis Morozov", "Zimograd", 1.81f, "Winter racer"),

            // Navobod Hills
            new CharacterData("Akbar Safarov", "Navobod Hills", 1.77f, "Mountain racer"),
            new CharacterData("Daler Karimov", "Navobod Hills", 1.75f, "Mountain racer"),
            new CharacterData("Firuz Sharifov", "Navobod Hills", 1.73f, "Mountain racer"),
            new CharacterData("Shokhrukh Nazarov", "Navobod Hills", 1.80f, "Mountain racer")
        };
    }

    public CharacterData[] GetCharactersByRegion(string region)
    {
        return Array.FindAll(
            characters,
            character => character.region == region
        );
    }
}
