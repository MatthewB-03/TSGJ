using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

/// <summary>
/// Adds a normal offset submesh that an overlay material
/// is assigned to.
/// 
/// Final overlay cannot be created performantly in edit mode,
/// an approximate preview is automatically created instead.
/// </summary>
[ExecuteInEditMode]
public class MeshFilterOverlay : MonoBehaviour
{
    public float overlayOffset = 0.01f;
    public Material overlayMaterial;
    public bool inverted;
    [HideInInspector] public MeshFilter filter;
    [HideInInspector] public MeshRenderer renderer;

    [HideInInspector] public MeshFilterOverlayPreview preview;


    // Update is called once per frame
    private void Update()
    {
        // If in edit mode
        if (Application.isEditor)
        {
            if (!Application.isPlaying)
            {
                // If the preview object hasn't been created yet
                if (preview == null && overlayMaterial != null)
                {
                    // Use the attached object as the template for the preview mesh
                    preview = Instantiate(gameObject, transform).AddComponent<MeshFilterOverlayPreview>();
                    preview.overlay = this;

                    // Destroy duplicate overlay scripts of the preview
                    while (preview.TryGetComponent<MeshFilterOverlay>(out MeshFilterOverlay overlay))
                        DestroyImmediate(overlay);

                    // Destroy duplicate child objects of the preview
                    while (preview.transform.childCount > 0)
                        DestroyImmediate(preview.transform.GetChild(0).gameObject);
                }
            }
        }
    }


    // Start is called before the first frame update
    void Start()
    {
        // Get mesh components
        filter = GetComponent<MeshFilter>();
        renderer = GetComponent<MeshRenderer>();

        // Avoid the mesh processing in edit mode
        if (Application.isEditor)
            if (!Application.isPlaying)
                return;

        // Assign the overlay material
        AssignOverlay();
    }

    // Assigns the overlay mesh & materials
    void AssignOverlay()
    {
        CreateOverlay(out Mesh overlayMesh, out Material[] overlayMaterials);

        filter.mesh = overlayMesh;
        renderer.materials = overlayMaterials;
    }

    // Creates and outputs the overlay mesh and materials
    void CreateOverlay(out Mesh overlayMesh, out Material[] overlayMaterials)
    {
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


        // Existing vertices
        for (int i = 0; i < vertices.Length; i++)
        {
            newVertices.Add(vertices[i]);
            newNormals.Add(normals[i]);
            newUvs.Add(uvs[i]);

            // Get vertex normals, average them so overlayed vertices will connect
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
        Vector3[] vertPos = new Vector3[vertices.Length];
        Vector3[] offset = new Vector3[vertices.Length];
        for (int i = 0; i < vertices.Length; i++)
        {
            vertPos[i] = vertices[i];
            offset[i] = overlayOffsetNormals[i].normalized * overlayOffset / lossyScale;
            newNormals.Add(normals[i]);
            newUvs.Add(uvs[i]);
        }

        Vector3[] addedVerts = ParallelAddVectors.Execute(vertPos, offset);
        for (int i = 0; i < addedVerts.Length; i++)
            newVertices.Add(addedVerts[i]);

        // Replecate existing tris
        List<int[]> newTris = new List<int[]>();
        for (int i = 0; i < subMeshesCount; i++)
            newTris.Add(mesh.GetTriangles(i));

        // Add overlay tris above original mesh
        List<int> overlayTris = new List<int>();
        for (int i = 0; i < tris.Length; i += 3)
        {
            // Flip winding order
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
        mesh.Clear();

        mesh.SetVertices(newVertices.ToArray());
        mesh.normals = newNormals.ToArray();
        mesh.uv = newUvs.ToArray();
        mesh.subMeshCount = subMeshes.Length;
        for (int i = 0; i < newTris.Count; i++)
            mesh.SetTriangles(newTris[i], i);

        overlayMesh = mesh;

        // Add overlay material
        Material[] materials = renderer.sharedMaterials;
        Material[] newMaterials = new Material[materials.Length + 1];

        for (int i = 0; i < materials.Length; i++)
        {
            newMaterials[i] = materials[i];
        }

        newMaterials[materials.Length] = overlayMaterial;
        overlayMaterials = newMaterials;
    }
}
