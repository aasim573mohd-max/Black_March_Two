using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Grid/ObstacleMap")]
public class ObstacleMap : ScriptableObject
{
    public int width = 10;
    public int height = 10;
    public bool[] tilesBlocked = new bool[100];
    public bool[] obstacleGenerated = new bool[100];


    public GameObject[,] generatedObs;

    
    public bool isBlocked(int x, int y)
    {
        return tilesBlocked[y * width + x];
    }
    public bool isObstacleGenerated(int x, int y)
    {
        return obstacleGenerated[y * width + x]; 
    }
    public void toggleTile(int x, int y)
    {
        tilesBlocked[y * width + x] = !isBlocked(x, y);
    }
}
