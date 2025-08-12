using System.Collections.Generic;
using UnityEngine;

public class EnemyAI : AI
{
    public int[,] targetXY;
    public int notPossibleWay;
    public bool canMoveToPlayer;
    public List<GameObject> shortestpath= new List<GameObject>();
    public List<targetStruct> paths = new List<targetStruct>();
    private void Update()
    {
        if(!haveTarget && canMoveToPlayer)
        {
            targetXY = new int[,] { { targetX+1 , targetY}, { targetX - 1, targetY }, { targetX, targetY+1 }, { targetX, targetY-1} };
            if (paths.Count + notPossibleWay < 4)
            {
                int i = paths.Count + notPossibleWay;

                if (targetXY[i, 0] >= 0 && targetXY[i, 1] >= 0 && targetXY[i, 0] < 10 && targetXY[i, 1] < 10)
                {
                    if (!generator.tiles[targetXY[i, 0], targetXY[i, 1]].GetComponent<ElementDetail>().isBlocked)
                    {
                        targetX = targetXY[i, 0];
                        targetY = targetXY[i, 1];
                        selectedTile = generator.tiles[targetXY[i, 0], targetXY[i, 1]];
                        if (!foundPath)
                            haveTarget = true;
                    }
                    else
                    {
                        notPossibleWay += 1;
                        AssignFinalPath();
                    }
                }
                else
                {

                    notPossibleWay += 1;
                    AssignFinalPath();
                }
            }
        }
        
        base.CheckUpdate();
    }
    
}
