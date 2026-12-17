// TileSO.cs - chỉ lưu thông tin tile
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
// DungeonRoomSO.cs - chỉ lưu danh sách room
[CreateAssetMenu(fileName = "DungeonRoomPrefab", menuName = "Data/Dungeon Room")]
public class DungeonRoomSO : ScriptableObject
{
    public List<RoomFile> room = new List<RoomFile>();
}

[System.Serializable]
public class RoomFile
{
    public string roomName;
    public string filePath;
    public RoomType roomType;
    [Tooltip("Room JSON as a TextAsset. Required in a player build: Assets/Data/Json is not packaged, so filePath is readable in the Editor only.")]
    public TextAsset json;

    public string ReadJson()
    {
        if (json != null) return json.text;
#if UNITY_EDITOR
        string fullPath = Application.dataPath + filePath;
        if (System.IO.File.Exists(fullPath))
        {
            Debug.LogWarning($"RoomFile '{roomName}': no TextAsset assigned, reading {filePath} from disk (Editor only). Run LevelManager > Import Room Json Files to fix.");
            return System.IO.File.ReadAllText(fullPath);
        }
#endif
        Debug.LogError($"RoomFile '{roomName}': no TextAsset assigned, the room cannot load in a player build.");
        return null;
    }
}

public enum RoomType
{
    NormalRoom,
    StartRoom,
    BossRoom,
    CombatRoom,
    TreasureRoom,
    ShopRoom,
    RestRoom,
    PuzzleRoom,
    SecretRoom,
    ExitRoom
}