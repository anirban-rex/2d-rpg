using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum InteractinType
{
    Quest,
    Shop,
    Crafting
}

[CreateAssetMenu(menuName = "NPC Dialogue")]
public class NPCDialogue : ScriptableObject
{
    [Header("Info")]
    public string Name;
    public Sprite Icon;

    [Header("Interaction")]
    public bool HasInteraction;
    public InteractinType InteractinType;

    [Header("Dialogue")]
    public string Greeting;
    [TextArea] public string[] Dialogue;

}
