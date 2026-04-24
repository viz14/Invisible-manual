using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class OverlayAlignment : MonoBehaviour
{
    private ARTrackedImage trackedImage;

    void Start()
    {
        // Get the tracked image this overlay is attached to
        trackedImage = GetComponentInParent<ARTrackedImage>();

        AlignOverlay();
    }

    void AlignOverlay()
    {
        if (trackedImage == null) return;

        // 1. Reset position (center of detected image)
        transform.localPosition = new Vector3(0, 0.001f, 0); // small Y offset to avoid flicker

        // 2. Rotate to lie flat on image
        transform.localRotation = Quaternion.Euler(90f, 0f, 0f);

        // 3. Auto-scale based on real detected image size
        Vector2 size = trackedImage.size; // real-world size in meters

        transform.localScale = new Vector3(size.x, size.y, 1f);
    }
}