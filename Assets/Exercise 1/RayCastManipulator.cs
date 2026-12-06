using UnityEngine;
using System.Collections.Generic;

public class RayCastManipulator : MonoBehaviour
{
    public int numRaycasts = 10;

    CreateGrid createGrid;

    List<GameObject> hitCubes = new List<GameObject>();

    void Start()
    {
        createGrid = GetComponent<CreateGrid>();
    }

    void Update()
    {
        if (hitCubes.Count == createGrid.grid.Length)
        {
            foreach (GameObject cube in hitCubes)
            {
                cube.SetActive(true);
            }

            hitCubes.Clear();
        }

        Vector3 cubeCenter =
            (createGrid.grid[0].position +
            createGrid.grid[createGrid.grid.Length - 1].position)
            / 2f;

        Physics.SyncTransforms();

        for (int i = 0; i < numRaycasts; i++)
        {
            RaycastHit hit;

            if (Physics.Raycast(
                cubeCenter,
                Random.onUnitSphere,
                out hit,
                100f))
            {
                GameObject cube = hit.transform.gameObject;

                if (System.Array.IndexOf(
                    createGrid.grid, hit.transform) >= 0)
                {
                    cube.SetActive(false);
                    hitCubes.Add(cube);
                }
            }
        }
    }
}