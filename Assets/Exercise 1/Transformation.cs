using UnityEngine;

public class Transformations : MonoBehaviour
{
    CreateGrid createGrid;

    Vector3[] startPos;
    Vector3 startScale;

    [Header("Movement Controls")]
    public float moveFrequency = 2f;
    public float moveAmplitude = 5f;
    public float moveOffset = 0f;

    [Header("Scale Controls")]
    public float scaleFrequency = 2f;
    public float scaleAmplitude = 0.25f;
    public float scaleOffset = 1f;

    [Header("Rotation Controls")]
    public float rotationSpeed = 1f;

    void Start()
    {
        createGrid = GetComponent<CreateGrid>();
        startPos = createGrid.startPos;
        startScale = createGrid.grid[0].localScale;
    }

    void Update()
    {
        for (int i = 0; i < createGrid.grid.Length; i++)
        {
            createGrid.grid[i].localPosition =
                startPos[i] + Vector3.up *
                Mathf.Sin(Time.time * moveFrequency + moveOffset)
                * moveAmplitude;

            createGrid.grid[i].localScale =
                startScale * Mathf.Max(0.01f,
                Mathf.Sin(Time.time * scaleFrequency)
                * scaleAmplitude + scaleOffset);

            createGrid.grid[i].Rotate(
                Vector3.forward * Time.deltaTime * rotationSpeed
            );
        }
    }
}