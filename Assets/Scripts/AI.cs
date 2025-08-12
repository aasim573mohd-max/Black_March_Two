using System;
using System.Collections.Generic;
using UnityEngine;

public class AI : MonoBehaviour
{

    public GameObject startingTile;
    public GameObject selectedTile;
    public GridGenerator generator;
    public bool haveTarget;
    public bool foundPath;
    public bool gotFirstTarget;

    public int targetX;
    public int targetY;
    public float speed;
    public List<targetStruct> listOfTargetLists;
    public List<targetStruct> listOfTargetLists2;
    public List<GameObject> visitedTiles;
    bool foundAPath;

    public GameObject previousDestin;

    public List<GameObject> finalPath = new List<GameObject>();
    private void Start()
    {
        if (selectedTile != null)
        {
            targetX = selectedTile.GetComponent<ElementDetail>().valueX;
            targetY = selectedTile.GetComponent<ElementDetail>().valueY;
        }
        Invoke("GetStartingValues", 0.5f);
    }
    void GetStartingValues()
    {
        targetStruct a = new targetStruct();
        a.targetList = new List<GameObject>() { startingTile };
        listOfTargetLists = new List<targetStruct>();
        listOfTargetLists2 = new List<targetStruct>();
        listOfTargetLists.Add(a);
    }
    protected void CheckUpdate()
    {
        if (haveTarget && !foundPath)
        {
            if (previousDestin != null) // to unblock the last tile you ere standing on
                previousDestin.GetComponent<ElementDetail>().isBlocked = false;

            listOfTargetLists2 = new List<targetStruct>(listOfTargetLists);
            foreach (targetStruct pathListStruct in listOfTargetLists)
            {
                ElementDetail tileInfo = pathListStruct.targetList[pathListStruct.targetList.Count - 1]
                 .gameObject.GetComponent<ElementDetail>();

                #region Get available Surrounding Elements

                int[,] surroundingIndexes = new int[,]
                     { {tileInfo.valueX+1, tileInfo.valueY+0},{tileInfo.valueX+0, tileInfo.valueY+1},
                     {tileInfo.valueX-1, tileInfo.valueY+0}, {tileInfo.valueX+0, tileInfo.valueY-1}};

                for (int j = 0; j < 4; j++)
                {
                    int x = surroundingIndexes[j, 0];
                    int y = surroundingIndexes[j, 1];
                    if (x >= 0 && y >= 0 && x < 10 && y < 10)
                    {
                        if (generator.tiles[x, y] != null && !visitedTiles.Contains(generator.tiles[x, y]))
                        {
                            visitedTiles.Add(generator.tiles[x, y]);
                            if (!generator.tiles[x, y].GetComponent<ElementDetail>().isBlocked)
                            {
                                //here we have all elements above, below, left & right of the last tile of each possibl path

                                targetStruct tempTilesListData = new targetStruct
                                {
                                    targetList = new List<GameObject>(),
                                };
                                foreach (GameObject previousListTiles in pathListStruct.targetList)
                                {
                                    tempTilesListData.targetList.Add(previousListTiles);
                                }
                                tempTilesListData.targetList.Add(generator.tiles[x, y]);
                                listOfTargetLists2.Add(tempTilesListData);
                                if (generator.tiles[x, y] == selectedTile)
                                {
                                    if (TryGetComponent<EnemyAI>(out EnemyAI enemyObject))
                                    {
                                        if (enemyObject.paths.Count + enemyObject.notPossibleWay < 4)
                                        {
                                            enemyObject.paths.Add(new targetStruct { targetList = tempTilesListData.targetList });
                                            foundAPath = true;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        startingTile = generator.tiles[x, y];
                                        finalPath = tempTilesListData.targetList;
                                        haveTarget = false;
                                        foundPath = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    #endregion

                    listOfTargetLists2.Remove(pathListStruct);
                }
                if (foundPath) break;
                if (foundAPath)
                {
                    break;
                }

            }
            listOfTargetLists = listOfTargetLists2;

            if (!foundAPath && listOfTargetLists.Count == 0)
            {
                if (TryGetComponent<EnemyAI>(out EnemyAI enemyObjects))
                {
                    if (enemyObjects.notPossibleWay < 4)
                    {
                        Debug.Log("pathNotFound");
                        enemyObjects.notPossibleWay += 1;
                        foundAPath = false;
                        haveTarget = false;
                        GetStartingValues();
                        visitedTiles = new List<GameObject>();
                    }
                }
                else
                {
                    Debug.Log("pathNotFound");
                    foundAPath = false;
                    haveTarget = false;
                    GetStartingValues();
                    visitedTiles = new List<GameObject>();
                }
            }
            if (foundAPath)
            {
                foundAPath = false;
                haveTarget = false;
                GetStartingValues();
                visitedTiles = new List<GameObject>();
            }

            AssignFinalPath();

        }
        else if (foundPath)
        {
            GetStartingValues();
            visitedTiles = new List<GameObject>();
            if (finalPath.Count > 0)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    new Vector3(finalPath[0].transform.position.x, transform.position.y, finalPath[0].transform.position.z),
                    Time.deltaTime * speed);
                if (Vector3.Distance(transform.position,
                    new Vector3(finalPath[0].transform.position.x, transform.position.y, finalPath[0].transform.position.z)) <= 0.05f)
                {
                    previousDestin =
                       finalPath[0];
                    finalPath.RemoveAt(0);
                    if (finalPath.Count > 0)
                    {
                        Vector3 targetDir = finalPath[0].transform.position - transform.position;
                        targetDir.y = 0f;
                        transform.forward = targetDir.normalized;
                    }
                }
            }
            else
            {
                if (TryGetComponent<EnemyAI>(out EnemyAI enemyObjects))
                {
                    if (finalPath.Count == 0 && generator.playerScript.gotFirstTarget)
                    {
                        generator.playerScript.gotFirstTarget = false;
                        enemyObjects.canMoveToPlayer = false;
                        // enemyObject.notPossibleWay = 0;

                    }
                    enemyObjects.paths = new List<targetStruct>();
                    enemyObjects.shortestpath = new List<GameObject>();
                    enemyObjects.notPossibleWay = 0;
                }
                gotFirstTarget = true;
                foundPath = false;
                previousDestin.GetComponent<ElementDetail>().isBlocked = true;
            }
        }
    }
    public void AssignFinalPath()
    {
        if (TryGetComponent<EnemyAI>(out EnemyAI enemyScript))
        {
            if (enemyScript.paths.Count + enemyScript.notPossibleWay == 4)
            {
                Debug.Log("SD");
                foreach (targetStruct t in enemyScript.paths)
                {
                    Debug.Log("Found A Pathy");
                    if (enemyScript.shortestpath.Count == 0)
                        enemyScript.shortestpath = t.targetList;
                    else if (t.targetList != null && enemyScript.shortestpath != null &&
                        t.targetList.Count < enemyScript.shortestpath.Count && t.targetList.Count != 0)
                    {
                        enemyScript.shortestpath = new List<GameObject>(t.targetList);
                        foundAPath = true;
                    }
                }
                int disCheck = Mathf.Abs(generator.playerScript.targetX - previousDestin.GetComponent<ElementDetail>().valueX) +
                   Mathf.Abs(generator.playerScript.targetY - previousDestin.GetComponent<ElementDetail>().valueY);
                if (disCheck > 1)
                    finalPath = new List<GameObject>(enemyScript.shortestpath);
                else
                {
                    if (generator.playerScript.gotFirstTarget)
                        generator.playerScript.gotFirstTarget = false;

                    enemyScript.canMoveToPlayer = false;
                    enemyScript.paths = new List<targetStruct>();
                    enemyScript.shortestpath = new List<GameObject>();
                    enemyScript.notPossibleWay = 0;
                    gotFirstTarget = true;
                    foundPath = false;
                    previousDestin.GetComponent<ElementDetail>().isBlocked = true;

                    GetStartingValues();
                    visitedTiles = new List<GameObject>();
                }
                if (finalPath.Count > 0)
                    startingTile = finalPath[^1];
                haveTarget = false;
                Debug.Log("foundIt");

                foundPath = true;
            }
        }
    }
}
[Serializable]
public struct targetStruct
{
    [SerializeField]
    public List<GameObject> targetList;
}
