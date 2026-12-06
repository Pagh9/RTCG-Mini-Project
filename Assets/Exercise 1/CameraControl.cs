using UnityEngine;

public class CameraControl : MonoBehaviour
{
    CreateGrid createGrid;

    public float distance = 20f;
    public float orbitSpeed = 20f;

    float angle = 0f;
    Vector3 offset;

    void Start()
    {
        createGrid = GetComponent<CreateGrid>();
        offset = new Vector3(distance, 0, 0);
    }

    void LateUpdate()
    {
        Vector3 cubeCenter =
            (createGrid.grid[0].position +
            createGrid.grid[createGrid.grid.Length - 1].position)
            / 2f;

        angle += orbitSpeed * Time.deltaTime;

        Vector3 newPosition =
            Quaternion.Euler(0, angle, 0)
            * offset + cubeCenter;

        Camera.main.transform.position = newPosition;
        Camera.main.transform.LookAt(cubeCenter);
    }
}