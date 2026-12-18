using System.Collections.Generic;
using UnityEngine;

public class MissionItemSpawner : MonoBehaviour
{
    [SerializeField] private SearchableSpot[] possibleSpots;
    [SerializeField] private ItemDefinition keycard;
    [SerializeField] private ItemDefinition clue;

    private void Start()
    {
        List<SearchableSpot> validSpots = new List<SearchableSpot>();

        foreach (SearchableSpot spot in possibleSpots)
        {
            if (spot != null && !validSpots.Contains(spot))
                validSpots.Add(spot);
        }

        if (validSpots.Count < 2)
        {
            Debug.LogError("MissionItemSpawner needs at least two different searchable spots.", this);
            return;
        }

        if (keycard == null || clue == null)
        {
            Debug.LogError("Assign both a keycard and a clue item.", this);
            return;
        }

        int keycardIndex = Random.Range(0, validSpots.Count);
        int clueIndex = Random.Range(0, validSpots.Count - 1);

        if (clueIndex >= keycardIndex)
            clueIndex++;

        validSpots[keycardIndex].AddMissionReward(keycard);
        validSpots[clueIndex].AddMissionReward(clue);

        Debug.Log($"Keycard placed at {validSpots[keycardIndex].SpotName}.");
        Debug.Log($"Clue placed at {validSpots[clueIndex].SpotName}.");
    }
}