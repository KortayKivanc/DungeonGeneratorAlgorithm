using System.Collections.Generic;
using UnityEngine;

public class DoorHandler : MonoBehaviour
{
    private int indexOfDoor;
    public List<DoorConnection> OpenDoorConnections;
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

    private void Awake()
    {
        OpenDoorConnections = new List<DoorConnection>();
    }

    public DoorConnection GetRandomDoor()
    {

        return OpenDoorConnections[Random.Range(0, OpenDoorConnections.Count)];
    }

    public void GetDoorIntoList(Vector2Int posOfDoor, doorDirEnum doorDir)
    {
        Vector2Int posOfNextDoor = posOfDoor + ReturnPosOfNextDoor(doorDir);

        OpenDoorConnections.Add(new DoorConnection(posOfDoor, posOfNextDoor, doorDir));

    }

    public void RemoveDoorFromTheList(DoorConnection door)
    {
        OpenDoorConnections.Remove(door);
    }

    public void TryRemoveDoorWithPos(Vector2Int temp_pos)
    {
        OpenDoorConnections.RemoveAll(x => x.posOfDoor == temp_pos);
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