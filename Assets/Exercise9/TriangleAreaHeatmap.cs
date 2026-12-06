using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class TriangleAreaHeatmap : MonoBehaviour
{
    void Start()
    {
        Mesh originalMesh = GetComponent<MeshFilter>().sharedMesh;

        Vector3[] vertices = originalMesh.vertices;
        int[] triangles = originalMesh.triangles;

        int triangleCount = triangles.Length / 3;

        float[] areas = new float[triangleCount];

        float minArea = float.MaxValue;
        float maxArea = 0f;

        // Calculate the area of each triangle
        for (int i = 0; i < triangleCount; i++)
        {
            Vector3 a = vertices[triangles[i * 3]];
            Vector3 b = vertices[triangles[i * 3 + 1]];
            Vector3 c = vertices[triangles[i * 3 + 2]];

            float area = Vector3.Cross(b - a, c - a).magnitude / 2f;

            areas[i] = area;

            minArea = Mathf.Min(minArea, area);
            maxArea = Mathf.Max(maxArea, area);
        }

        // Create separate vertices for each triangle
        Vector3[] newVertices = new Vector3[triangles.Length];
        Color[] colors = new Color[triangles.Length];
        int[] newTriangles = new int[triangles.Length];

        for (int i = 0; i < triangleCount; i++)
        {
            float normalizedArea = Mathf.InverseLerp(
                minArea, maxArea, areas[i]);

            normalizedArea = Mathf.Pow(normalizedArea, 0.2f);

            Color color = normalizedArea < 0.5f
                ? Color.Lerp(Color.blue, Color.green, normalizedArea * 2f)
                : Color.Lerp(Color.green, Color.red, (normalizedArea - 0.5f) * 2f);

            for (int j = 0; j < 3; j++)
            {
                int index = i * 3 + j;

                newVertices[index] = vertices[triangles[index]];
                colors[index] = color;
                newTriangles[index] = index;
            }
        }

        Mesh heatmapMesh = new Mesh();

        heatmapMesh.indexFormat =
            UnityEngine.Rendering.IndexFormat.UInt32;

        heatmapMesh.vertices = newVertices;
        heatmapMesh.triangles = newTriangles;
        heatmapMesh.colors = colors;

        heatmapMesh.RecalculateNormals();
        heatmapMesh.RecalculateBounds();

        GetComponent<MeshFilter>().mesh = heatmapMesh;

        Debug.Log($"Triangles: {triangleCount}");
        Debug.Log($"Minimum area: {minArea}");
        Debug.Log($"Maximum area: {maxArea}");
    }
}