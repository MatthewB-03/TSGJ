using UnityEngine;


/// <summary>
/// Approximation of an on overlay submesh that can be safely
/// used in edit mode. Does not exist in play mode.
/// 
/// Avoids mesh processing due to performance limitations of
/// accessing sharedMesh, and memory leaks when accessing 
/// instanced mesh in edit mode.
/// </summary>
[ExecuteInEditMode]
public class MeshFilterOverlayPreview : MonoBehaviour
{
    [HideInInspector] public MeshFilterOverlay overlay;
    Material overlayPreviewMat;
    MeshRenderer renderer;
    [SerializeField] bool update;
    [SerializeField] float previewScaleMultiplier = 1.0f;
    static bool oneUpdatedThisFrame;

    // Start is called before the first frame update
    private void Start()
    {
        // Destroy the preview in play mode
        if (Application.isEditor)
        {
            if (Application.isPlaying)
            {
                Destroy(gameObject);
                return;
            }
        }
        tag = "EditorOnly";
        name = "EditModePreview";

        if (overlay != null)
            update = true;
    }

    // Called once per frame, after Update()
    private void LateUpdate()
    {
        oneUpdatedThisFrame = false;
    }

    // Update is called once per frame
    private void Update()
    {
        if (overlay != null)
        {
            // Scale mesh to preview the overlay
            transform.SetParent(null);
            transform.localScale = overlay.transform.lossyScale + Vector3.one * overlay.overlayOffset * previewScaleMultiplier;

            // Snap the preview to the mesh position
            transform.parent = overlay.transform;
            transform.localPosition = Vector3.zero;
            transform.localEulerAngles = Vector3.zero;

            // Stagger updating of previews
            if (update && !oneUpdatedThisFrame)
            {
                // Get mesh renderer
                if (!gameObject.TryGetComponent<MeshRenderer>(out renderer))
                    renderer = gameObject.AddComponent<MeshRenderer>();

                // Create material instance
                overlayPreviewMat = new Material(overlay.overlayMaterial);

                // Flip render face to simulate flipped winding order
                if (overlay.inverted)
                {
                    if (overlayPreviewMat.GetFloat("_Cull") == 1)
                        overlayPreviewMat.SetFloat("_Cull", 2);
                    else if (overlayPreviewMat.GetFloat("_Cull") == 2)
                        overlayPreviewMat.SetFloat("_Cull", 1);
                }

                // Assign materials
                Material[] materials = overlay.renderer.sharedMaterials;

                for (int i = 0; i < materials.Length; i++)
                    materials[i] = overlayPreviewMat;

                renderer.materials = materials;

                // This preview no longer needs updating
                update = false;
                oneUpdatedThisFrame = true;
            }
        }
    }
}
