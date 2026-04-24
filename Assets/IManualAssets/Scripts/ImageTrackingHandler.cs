using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;

public class ImageTrackingHandler : MonoBehaviour
{
    public ARTrackedImageManager manager;
    public GameObject overlayPrefab;

    private GameObject currentOverlay;

    void OnEnable()
    {
        manager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        manager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        // When image detected first time
        foreach (var img in args.added)
        {
            if (currentOverlay == null)
            {
                currentOverlay = Instantiate(overlayPrefab, img.transform);

                currentOverlay.transform.localPosition = new Vector3(0, 0.001f, 0);
                currentOverlay.transform.localRotation = Quaternion.identity;

                // Register overlay for UI control
                OverlayManager.Instance.RegisterOverlay(
                    currentOverlay.GetComponent<OverlayController>()
                );
            }
        }

        // When tracking updates
        foreach (var img in args.updated)
        {
            if (currentOverlay != null)
            {
                currentOverlay.SetActive(img.trackingState == TrackingState.Tracking);
            }
        }
    }
}