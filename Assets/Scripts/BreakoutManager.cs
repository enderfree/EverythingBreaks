using System.Collections.Generic;
using UnityEngine;

public class BreakoutManager : MonoBehaviour
{
    // Fields
    [SerializeField] private Transform rowSpawn;
    [SerializeField] private Vector3 rowMovement;
    [SerializeField] private GameObject breakoutRowPrefab;

    /// <summary>
    /// Actually needs to not be a prefab otherwise the shards loose their renderer
    /// </summary>
    [SerializeField] private List<GameObject> brickPrefabs;

    private List<GameObject> rowInstances;

    // MonoBehavior
    private void Awake()
    {
        rowInstances = new List<GameObject>();
    }

    // my methods
    private IEnumerable<Transform> GetRowSpots(GameObject row)
    {
        foreach (Transform spot in row.transform)
        {
            yield return spot;
        }
    }

    public void AddNewRow()
    {
        foreach (GameObject rowInstance in rowInstances)
        {
            rowInstance.transform.position -= rowMovement;
        }

        GameObject row = Instantiate(breakoutRowPrefab, rowSpawn);
        rowInstances.Add(row);

        IEnumerable<Transform> spots = GetRowSpots(row);
        List<Transform> availableSpots = new List<Transform>(spots);

        for (int i = 0; i <= Random.Range(0, row.transform.childCount); ++i)
        {
            int spotI = Random.Range(0, availableSpots.Count);
            Instantiate(brickPrefabs[Random.Range(0, brickPrefabs.Count)], availableSpots[spotI].transform.position, availableSpots[spotI].transform.rotation); // brick instance (in case we need a variable later)
            availableSpots.RemoveAt(spotI);
        }
    }
}