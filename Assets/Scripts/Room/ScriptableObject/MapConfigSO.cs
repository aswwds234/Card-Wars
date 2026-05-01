using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="MapConfigS0",menuName ="Map/MapConfigSO")]

public class MapConfigS0 : ScriptableObject
{
    public List<RoomBlueprint> roomBlueprints;
}

[System.Serializable]

public class RoomBlueprint
{
    public int min,max;
    public RoomType roomType;
}