using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Earlier iteration of MeshFilterOverlay, that has no preview in edit mode
/// </summary>
public class MeshFilterOverlayBckp : MonoBehaviour
{
    [SerializeField] float overlayOffset = 0.01f;
    [SerializeField] Material overlayMaterial;
    [SerializeField] bool inverted;
    MeshFilter filter;
    MeshRenderer renderer;


    // Start is called before the first frame update
    void Start()
    {
        filter = GetComponent<MeshFilter>();
        renderer = GetComponent<MeshRenderer>();

        CreateOverlay();
    }

    void CreateOverlay()
    {
        filter = GetComponent<MeshFilter>();
        renderer = GetComponent<MeshRenderer>();

        // Cache mesh data
        Mesh mesh = filter.mesh;
        Vector3[] vertices = mesh.vertices;
        Vector3[] normals = mesh.normals;
        Vector2[] uvs = mesh.uv;
        int[] tris = mesh.triangles;
        int subMeshesCount = mesh.subMeshCount;

        // Add overlay submesh
        SubMeshDescriptor[] subMeshes = new SubMeshDescriptor[subMeshesCount + 1];
        for (int i = 0; i < subMeshesCount; i++)
            subMeshes[i] = mesh.GetSubMesh(i);
        subMeshes[subMeshesCount] = new SubMeshDescriptor();

        // Initialise new data
        List<Vector3> newVertices = new List<Vector3>();
        List<Vector3> newNormals = new List<Vector3>();
        List<Vector3> overlayOffsetNormals = new List<Vector3>();
        List<Vector2> newUvs = new List<Vector2>();
        List<int> overlayTris = new List<int>();
        List<int> newSubMeshIndices = new List<int>();


        // Replecate existing vertices
        for (int i = 0; i < vertices.Length; i++)
        {
            newVertices.Add(vertices[i]);
            newNormals.Add(normals[i]);
            newUvs.Add(uvs[i]);

            // Average normals so overlayed vertices will connect
            Vector3 normalAverage = new Vector3();
            int added = 0;
            for (int j = 0; j < vertices.Length; j++)
            {
                if (vertices[i].x == vertices[j].x && vertices[i].y == vertices[j].y && vertices[i].z == vertices[j].z)
                {
                    normalAverage += normals[j];
                    added++;
                }
            }
            normalAverage /= added;
            overlayOffsetNormals.Add(normalAverage);
        }

        // Add overlay vertices above original mesh
        float lossyScale = transform.lossyScale.magnitude;
        for (int i = 0; i < vertices.Length; i++)
        {
            newVertices.Add(vertices[i] + overlayOffsetNormals[i].normalized * overlayOffset / lossyScale);
            newNormals.Add(normals[i]);
            newUvs.Add(uvs[i]);
        }

        // Replecate existing tris
        List<int[]> newTris = new List<int[]>();
        for (int i = 0; i < subMeshesCount; i++)
            newTris.Add(mesh.GetTriangles(i));

        // Add overlay tris above original mesh
        for (int i = 0; i < tris.Length; i += 3)
        {
            if (inverted)
            {
                overlayTris.Add(tris[i + 2] + vertices.Length);
                overlayTris.Add(tris[i + 1] + vertices.Length);
                overlayTris.Add(tris[i] + vertices.Length);
            }
            else
            {
                overlayTris.Add(tris[i] + vertices.Length);
                overlayTris.Add(tris[i + 1] + vertices.Length);
                overlayTris.Add(tris[i + 2] + vertices.Length);
            }
        }
        newTris.Add(overlayTris.ToArray());

        // Apply new data
        mesh.SetVertices(newVertices.ToArray());
        mesh.normals = newNormals.ToArray();
        mesh.uv = newUvs.ToArray();
        mesh.subMeshCount = subMeshesCount;
        mesh.SetSubMeshes(subMeshes, 0, subMeshes.Length, MeshUpdateFlags.Default);
        for (int i = 0; i < newTris.Count; i++)
            mesh.SetTriangles(newTris[i], i);

        filter.mesh = mesh;

        // Add overlay material
        Material[] materials = renderer.materials;
        Material[] newMaterials = new Material[materials.Length + 1];

        for (int i = 0; i < materials.Length; i++)
        {
            newMaterials[i] = materials[i];
        }

        newMaterials[materials.Length] = overlayMaterial;
        renderer.materials = newMaterials;
    }
}
