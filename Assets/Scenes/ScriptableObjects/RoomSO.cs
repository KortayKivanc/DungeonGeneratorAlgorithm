using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEntityData", menuName = "Game/Entity Data")]
public class RoomSO : ScriptableObject
{
    public Vector2Int dimensions;
    public GameObject[] prefabs;


    public GameObject GetRandomPrefab()
    {
        if (prefabs.Length == 0) return null;

        return prefabs[Random.Range(0, prefabs.Length)];
    }
}
