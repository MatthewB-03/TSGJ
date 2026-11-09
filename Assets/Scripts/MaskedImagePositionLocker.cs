using UnityEngine;

/// <summary>
/// Locks an image in place, preventing a parent mask from moving it
/// </summary>
public class MaskedImagePositionLocker : MonoBehaviour
{
    [SerializeField] RectTransform rectTransform;
    [SerializeField] RectTransform referenceRectTransform;

    // LateUpdate is called once per frame, after update
    void LateUpdate()
    {
        rectTransform.position = referenceRectTransform.position;
        rectTransform.rotation = referenceRectTransform.rotation;
    }
}
