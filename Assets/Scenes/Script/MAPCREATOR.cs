using System;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
public class MAPCREATOR : MonoBehaviour
{
    // obj ref
    [SerializeField]
    private GameObject tileobj;
    [SerializeField]
    public List<RoomSO> sizeCategories;

    private GameObject dungeonHolder;

    // script ref
    private GridFollower gridFollower;
    private DoorHandler doorHandler;


    // ----------------- basic settings ----------
    public int sqrSize = 50;
    public int toPlace = 150;
    public List<Vector2Int> occupancies;
    public RoomData roomData;
    public int attempt = 150;

    // control numbers
    private bool dungeon_exists = false;

    // color play
    [SerializeField]
    private Color tileColor = new Color();
    [SerializeField]
    private Color tileColorTwo = new Color();

    private float posX;
    private float posY;
    private float startposY;

    // private int tries = 0;

    private void Awake()
    {
        int sqrArea = sqrSize * sqrSize;
        GameObject TileHolder = new GameObject("TileHolder");
        gridFollower = GetComponent<GridFollower>();
        doorHandler = GetComponent<DoorHandler>();
        startposY = tileobj.transform.position.y;
        posX = tileobj.transform.position.x;
        posY = tileobj.transform.position.y;
        Vector3 posTile = new Vector3(posX, posY, 1);
        for (int i = 0; i < sqrSize; i++)
        {
            for (int j = 0; j < sqrSize; j++)
            {
                posTile.x = j + 0.5f;
                posTile.y = i + 0.5f;
                GameObject newTile =
                  Instantiate(tileobj, posTile, Quaternion.identity);
                newTile.transform.SetParent(TileHolder.transform);
                SpriteRenderer tile_sprite =
                  newTile.GetComponentInChildren<SpriteRenderer>();
                if ((j + i) % 2 == 0)
                {
                    tile_sprite.color = tileColor;
                }
                else
                {
                    tile_sprite.color = tileColorTwo;
                }
            }
        }
        gridFollower.initilizeArray(sqrSize, sqrSize);
    }

    public void CreateDungeon()
    {
        if (!dungeon_exists)
        {
            dungeonHolder = new GameObject("DungeonHolder");
            int attempt = 0;
            bool first_room_placed_down = false;
            Vector2Int choosenPos = new Vector2Int(sqrSize / 2, sqrSize / 10);
            while (toPlace > 0)
            {
                attempt++;
                RoomSO randomCategory = sizeCategories[UnityEngine.Random.Range(
                  0, sizeCategories.Count)];
                GameObject randomPrefab = randomCategory.GetRandomPrefab();
                roomData = randomPrefab.GetComponent<RoomData>();
                occupancies = roomData.occupancies;

                if (gridFollower.openList.Count > 0)
                {
                    bool fits = true;
                    if (first_room_placed_down)
                    {
                        choosenPos =
                          gridFollower.openList[UnityEngine.Random.Range(
                            0, gridFollower.openList.Count)];
                    }
                    else
                    {
                        first_room_placed_down = true;
                    }

                    Vector3 posObj = new Vector3(choosenPos.x, choosenPos.y);
                    fits = CheckCollision(choosenPos, posObj);
                    if (fits)
                    {
                        PlaceRoom(randomPrefab, posObj);
                    }
                }
                else
                {
                    Debug.Log("No free space left!");
                }
                if (attempt >= 125)
                {
                    Debug.Log($"Attempt {attempt} reached!");
                    break;
                }
            }

            dungeon_exists = true;
        }
    }
    public void PlaceRoom(GameObject randomPrefab, Vector3 posObj)
    {
        // Debug.Log($"placing a room at {posObj} where it is
        // {gridFollower.IsOccupied((int)posObj.x, (int)posObj.y)}");
        GameObject roomObject =
          Instantiate(randomPrefab, posObj, Quaternion.identity);
        roomObject.transform.SetParent(dungeonHolder.transform);
        toPlace--;
        foreach (Vector2Int occupancy in occupancies)
        {
            gridFollower.SetOccupied(
              (int)posObj.x + occupancy.x, (int)posObj.y + occupancy.y, true);

        }
        foreach (doorPosStruct door in roomData.doorPos)
        {
            Vector2Int door_map_pos = new Vector2Int(door.posOfDoor.x + (int)posObj.x, door.posOfDoor.y + (int)posObj.y);
            doorHandler.GetDoorIntoList(door_map_pos, door.doorDirection);
            Debug.Log(door_map_pos);
        }
        // Debug.Log($"x:{posObj.x} y:{posObj.y}");
    }
    public bool CheckCollision(Vector2Int choosenPos, Vector3 posObj)
    {
        bool fits = true;
        foreach (Vector2Int occupancy in occupancies)
        {

            // Debug.Log($"checking for {choosenPos.x + occupancy.x} and
            // {choosenPos.y + occupancy.y}");
            if ((int)posObj.x + occupancy.x >= sqrSize ||
                (int)posObj.y + occupancy.y >= sqrSize)
            {
                fits = false;
                return fits;
            }
            fits = !gridFollower.IsOccupied((int)posObj.x + occupancy.x,
                                            (int)posObj.y + occupancy.y);
            if (fits == false)
            {
                return fits;
            }
            // Debug.Log(fits);
        }
        return fits;
    }
    public void ClearDungeon()
    {
        Destroy(dungeonHolder);
        gridFollower.initilizeArray(sqrSize, sqrSize);
        dungeon_exists = false;
        toPlace = 250;
        CreateDungeon();
    }
}

//     foreach (Vector2Int occupancy in occupancies)
//     {

//         Debug.Log($"checking for {choosenPos.x + occupancy.x} and
//         {choosenPos.y + occupancy.y}"); if ((int)posObj.x + occupancy.x >=
//         sqrSize || (int)posObj.y + occupancy.y >= sqrSize)
//         {
//             fits = false;
//             break;
//         }
//         fits = !gridFollower.IsOccupied((int)posObj.x + occupancy.x,
//         (int)posObj.y + occupancy.y); if (fits == false)
//         {
//             break;
//         }
//         //Debug.Log(fits);
//     }

//     if (fits)
//     {

//         //Debug.Log($"placing a room at {posObj} where it is
//         {gridFollower.IsOccupied((int)posObj.x, (int)posObj.y)}"); GameObject
//         roomObject = Instantiate(randomPrefab, posObj, Quaternion.identity);
//         roomObject.transform.SetParent(dungeonHolder.transform);
//         toPlace--;
//         foreach (Vector2Int occupancy in occupancies)
//         {
//             gridFollower.SetOccupied((int)posObj.x + occupancy.x,
//             (int)posObj.y + occupancy.y, true); Debug.Log($"{(int)posObj.x +
//             occupancy.x} x {(int)posObj.y + occupancy.y} is set occupied");
//             Debug.Log(gridFollower.IsOccupied((int)posObj.x + occupancy.x,
//             (int)posObj.y + occupancy.y));
//         }

//         //Debug.Log($"x:{posObj.x} y:{posObj.y}");
//         attempt = 0;
//     }