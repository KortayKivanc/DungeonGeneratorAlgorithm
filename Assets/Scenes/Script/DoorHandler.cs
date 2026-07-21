using System.Collections.Generic;
using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    public List<DoorConnection> doorConnections;
    public struct DoorConnection
    {
        public Vector2Int posOfDoor;
        public Vector2Int posOfNextDoor;
        public doorDirEnum doorDir;
        public DoorConnection(Vector2Int posOfDoor, Vector2Int posOfNextDoor, doorDirEnum doorDir)
        {
            this.posOfDoor = posOfDoor;
            this.posOfNextDoor = posOfNextDoor;
            this.doorDir = doorDir;
        }
    }

    //add so it has a list of open slots and maybe closed slots too
    //add a way to pull info

    private void Awake()
    {
        doorConnections = new List<DoorConnection>();
    }

    public void GetDoorIntoList(Vector2Int posOfDoor, doorDirEnum doorDir)
    {
        Vector2Int posOfNextDoor = posOfDoor + ReturnPosOfNextDoor(doorDir);

        doorConnections.Add(new DoorConnection(posOfDoor, posOfNextDoor, doorDir));

    }

    public Vector2Int ReturnPosOfNextDoor(doorDirEnum doorDir)
    {
        Vector2Int temp = new Vector2Int(0, 0);
        if (doorDir == doorDirEnum.N)
        {
            temp = new Vector2Int(0, 1);
        }
        if (doorDir == doorDirEnum.S)
        {
            temp = new Vector2Int(0, -1);
        }
        if (doorDir == doorDirEnum.E)
        {
            temp = new Vector2Int(1, 0);
        }
        if (doorDir == doorDirEnum.W)
        {
            temp = new Vector2Int(-1, 0);
        }
        return temp;
    }
}