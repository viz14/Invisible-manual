using UnityEngine;

public class OverlayController : MonoBehaviour
{
    public Texture[] instructionImages;
    private int currentIndex = 0;

    private Renderer rend;

    void Awake()
    {
        rend = GetComponent<Renderer>();
    }

    void Start()
    {
        UpdateImage();
    }

    public void NextImage()
    {
        currentIndex = (currentIndex + 1) % instructionImages.Length;
        UpdateImage();
    }

    void UpdateImage()
    {
        rend.material.mainTexture = instructionImages[currentIndex];
    }
}