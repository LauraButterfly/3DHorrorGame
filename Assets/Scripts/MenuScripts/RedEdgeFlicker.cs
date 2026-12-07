using UnityEngine;
using UnityEngine.UI;

// Full-screen red vignette that flickers like a dying light.
// Put this on a RawImage that stretches over the whole Canvas.
// The vignette texture is generated in code, so no image asset is needed.
[RequireComponent(typeof(RawImage))]
public class RedEdgeFlicker : MonoBehaviour
{
    [Header("Look")]
    public Color edgeColor = new Color(0.6f, 0f, 0f, 1f);
    [Range(0f, 1f)] public float innerRadius = 0.15f; // Where the red starts fading in (lower = longer, smoother fade)
    [Range(1f, 5f)] public float falloff = 2.5f;      // Higher = softer start, red stays closer to the edges

    [Header("Flicker")]
    [Range(0f, 1f)] public float baseIntensity = 0.55f;
    [Range(0f, 1f)] public float pulseAmount = 0.15f;  // Slow breathing
    public float pulseSpeed = 0.8f;
    [Range(0f, 1f)] public float noiseAmount = 0.15f;  // Constant small jitter
    public float noiseSpeed = 6f;

    [Header("Sudden flickers")]
    public float minTimeBetweenFlickers = 2f;
    public float maxTimeBetweenFlickers = 6f;
    public float flickerDuration = 0.25f;

    private RawImage image;
    private Texture2D vignette;
    private float nextFlickerTime;
    private float flickerEndTime;
    private float noiseSeed;

    private void Awake()
    {
        image = GetComponent<RawImage>();
        image.raycastTarget = false; // Never block clicks on the buttons

        vignette = CreateVignetteTexture(512);
        image.texture = vignette;

        noiseSeed = Random.value * 100f;
        ScheduleNextFlicker();
    }

    private void Update()
    {
        float t = Time.unscaledTime;

        float pulse = Mathf.Sin(t * pulseSpeed) * pulseAmount;
        float noise = (Mathf.PerlinNoise(noiseSeed, t * noiseSpeed) - 0.5f) * 2f * noiseAmount;
        float intensity = baseIntensity + pulse + noise;

        // Occasionally the light stutters: quick drops to almost dark
        if (t >= nextFlickerTime)
        {
            flickerEndTime = t + flickerDuration;
            ScheduleNextFlicker();
        }
        if (t < flickerEndTime && Random.value < 0.5f)
        {
            intensity *= Random.Range(0.05f, 0.4f);
        }

        Color c = edgeColor;
        c.a = Mathf.Clamp01(intensity);
        image.color = c;
    }

    private void ScheduleNextFlicker()
    {
        nextFlickerTime = Time.unscaledTime + Random.Range(minTimeBetweenFlickers, maxTimeBetweenFlickers);
    }

    private Texture2D CreateVignetteTexture(int size)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;

        float maxDist = Mathf.Sqrt(2f); // Distance from center to a corner (in -1..1 space)

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float u = (x / (size - 1f)) * 2f - 1f;
                float v = (y / (size - 1f)) * 2f - 1f;
                float dist = Mathf.Sqrt(u * u + v * v) / maxDist; // 0 center, 1 corner

                // Smoothstep removes the hard "start line" of the gradient,
                // the power curve keeps it very faint for a long time before it gets strong
                float a = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(innerRadius, 1f, dist));
                a = Mathf.Pow(a, falloff);

                // White texture; the RawImage color tints it red and sets the strength
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        }

        tex.Apply();
        return tex;
    }

    private void OnDestroy()
    {
        if (vignette != null)
            Destroy(vignette);
    }
}
