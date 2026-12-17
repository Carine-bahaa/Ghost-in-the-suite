using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Small shared state surface for the player and AI systems.
/// Keep field names stable so other role branches can read them.
/// </summary>
[DisallowMultipleComponent]
public sealed class PlayerState : MonoBehaviour
{
    [Header("Shared gameplay state")]
    public bool isHidden;
    public float noiseRadius;
    public bool isCaught;

    [Header("Inventory")]
    public List<string> inventory = new List<string>();

    public bool HasItem(string itemId)
    {
        return !string.IsNullOrWhiteSpace(itemId) && inventory.Contains(itemId);
    }

    public void AddItem(string itemId)
    {
        if (!string.IsNullOrWhiteSpace(itemId) && !inventory.Contains(itemId))
        {
            inventory.Add(itemId);
        }
    }

    public bool RemoveItem(string itemId)
    {
        return !string.IsNullOrWhiteSpace(itemId) && inventory.Remove(itemId);
    }
}

