using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="CardLibirarySO",menuName ="Card/CardLibirarySO")]
public class CardLibirarySO : ScriptableObject
{
    public List<CardlibraryEntry> cardLibraryList;
}

[System.Serializable]

public struct CardlibraryEntry
{
    public CardDataSO cardData;

    public int amount;
}
