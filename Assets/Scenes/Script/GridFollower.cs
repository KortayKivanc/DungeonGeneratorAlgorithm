using UnityEngine;
using System.Collections.Generic;
public class GridFollower : MonoBehaviour
{

    public List<Vector2Int> openList;
    private List<Vector2Int> closedList;
    private bool[,] occupied;
    public void initilizeArray(int width, int height)
    {
        occupied = new bool[width, height];
        openList = new List<Vector2Int>();
        closedList = new List<Vector2Int>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++)
            {
                openList.Add(new Vector2Int(i, j));
                occupied[i, j] = false;
            }
        }

    }
    // public void ResetLists(int width, int height)
    // {
    //     for (int i = 0; i < width; i++)
    //     {
    //         for (int j = 0; j < height; j++)
    //         {
    //             if(closedList.Exists(Vector2Int(width, height)))
    //             {
    //                 closedList.RemoveAll(Vector2Int);
    //             }
    //             openList.Add(new Vector2Int(i, j));
    //             occupied[i, j] = false;
    //         }
    //     }
    // }




    public bool IsOccupied(int x, int y)
    {

        return occupied[x, y];
    }
    public void SetOccupied(int x, int y, bool value)
    {
        occupied[x, y] = value;
        openList.Remove(new Vector2Int(x, y));
        closedList.Add(new Vector2Int(x, y));
    }


}
