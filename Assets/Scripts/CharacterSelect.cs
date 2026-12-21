
using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
    public CharacterDatabase database;

    public string[] regions =
    {
        "NY-Ville",
        "Sahkar Desert",
        "Rainford",
        "Zimograd",
        "Navobod Hills"
    };

    public string selectedRegion;
    public CharacterData[] availableCharacters;
    public CharacterData selectedCharacter;

    private int selectedIndex;

    void Start()
    {
        SelectRegion("NY-Ville");
    }

    public void SelectRegion(string region)
    {
        if (database == null)
        {
            Debug.LogError("CharacterDatabase is not assigned!");
            return;
        }

        selectedRegion = region;
        availableCharacters =
            database.GetCharactersByRegion(region);

        selectedIndex = 0;
        SelectCharacter(0);
    }

    public void SelectCharacter(int index)
    {
        if (availableCharacters == null ||
            index < 0 ||
            index >= availableCharacters.Length)
            return;

        selectedIndex = index;
        selectedCharacter = availableCharacters[index];

        Debug.Log("Selected racer: " +
            selectedCharacter.playerName);
    }

    public void NextCharacter()
    {
        if (availableCharacters == null ||
            availableCharacters.Length == 0)
            return;

        selectedIndex =
            (selectedIndex + 1) % availableCharacters.Length;

        SelectCharacter(selectedIndex);
    }

    public void PreviousCharacter()
    {
        if (availableCharacters == null ||
            availableCharacters.Length == 0)
            return;

        selectedIndex =
            (selectedIndex - 1 + availableCharacters.Length)
            % availableCharacters.Length;

        SelectCharacter(selectedIndex);
    }
}
