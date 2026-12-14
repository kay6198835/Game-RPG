using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "TileData", menuName = "Data/Tile")]
public class TileSO : ScriptableObject
{
    public TileBase tile;
    public string id;
    // Set for spawn-marker tiles: at runtime LevelManager spawns this prefab from the pool instead of drawing the tile.
    public GameObject spawnPrefab;
}
