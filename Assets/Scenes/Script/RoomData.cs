using System.Collections.Generic;
using UnityEngine;


public enum doorDirEnum
{
    N,
    W,
    S,
    E
}
[System.Serializable]
public struct doorPosStruct
{
    public Vector2Int posOfDoor;
    public doorDirEnum doorDirection;
}

public class RoomData : MonoBehaviour
{
    public List<Vector2Int> occupancies;

    public List<doorPosStruct> doorPos;


}
