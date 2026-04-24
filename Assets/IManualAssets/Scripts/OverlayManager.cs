using UnityEngine;

public class OverlayManager : MonoBehaviour
{
    public static OverlayManager Instance;

    private OverlayController currentOverlay;

    void Awake()
    {
        Instance = this;
    }

    public void RegisterOverlay(OverlayController overlay)
    {
        currentOverlay = overlay;
    }

    public void Next()
    {
        if (currentOverlay != null)
        {
            currentOverlay.NextImage();
        }
    }
}