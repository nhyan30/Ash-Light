using UnityEngine;

[ExecuteInEditMode]
public class BackgroundFitter : MonoBehaviour
{
    [Header("References")]
    public Camera targetCamera;

    [Header("Parallax")]
    [Tooltip("1 = Follow camera exactly. 0.5 = Half-speed parallax.")]
    [Range(0f, 1f)]
    public float parallaxFactor = 1f;

    [Header("Scale")]
    public float extraScaleX = 1.25f;
    public float extraScaleY = 1f;

    [Header("Layout")]
    public bool autoArrangeChildren = true;
    public bool flipAlternatingSprites = false;

    private SpriteRenderer[] _sprites;

    private float _initialCameraSize;
    private float _initialAspect;

    private void Start()
    {
        Initialize();
        FitToScreen();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!Application.isPlaying)
        {
            Initialize();
            FitToScreen();
        }
    }
#endif

    private void Initialize()
    {
        if (targetCamera == null)
            targetCamera = Camera.main;

        _sprites = GetComponentsInChildren<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if (targetCamera == null)
            return;

        // Parallax movement
        Vector3 camPos = targetCamera.transform.position;

        transform.position = new Vector3(
            camPos.x * parallaxFactor,
            camPos.y * parallaxFactor,
            transform.position.z
        );

        // Detect hierarchy changes (sprites added/removed)
        if (_sprites == null || _sprites.Length != GetComponentsInChildren<SpriteRenderer>().Length)
        {
            Initialize();
            FitToScreen();
            return;
        }

        // Detect camera resize
        if (_initialCameraSize != targetCamera.orthographicSize ||
            _initialAspect != targetCamera.aspect)
        {
            FitToScreen();
        }
    }

    private void FitToScreen()
    {
        if (_sprites == null || _sprites.Length == 0)
            return;

        // Reset scale for accurate calculations
        transform.localScale = Vector3.one;

        // -------------------------------------------------
        // Arrange sprites
        // -------------------------------------------------

        if (autoArrangeChildren)
        {
            float currentX = 0f;

            for (int i = 0; i < _sprites.Length; i++)
            {
                SpriteRenderer sr = _sprites[i];

                if (sr.sprite == null)
                    continue;

                float width = sr.sprite.bounds.size.x;

                sr.transform.localPosition = new Vector3(
                    currentX + width * 0.5f,
                    0f,
                    sr.transform.localPosition.z
                );

                if (flipAlternatingSprites)
                    sr.flipX = (i % 2 == 1);

                currentX += width;
            }
        }

        // -------------------------------------------------
        // Calculate total bounds
        // -------------------------------------------------

        Bounds bounds = _sprites[0].bounds;

        for (int i = 1; i < _sprites.Length; i++)
        {
            bounds.Encapsulate(_sprites[i].bounds);
        }

        float totalWidth = bounds.size.x;
        float totalHeight = bounds.size.y;

        // -------------------------------------------------
        // Fit to camera
        // -------------------------------------------------

        float cameraHeight = targetCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * targetCamera.aspect;

        float scaleX = cameraWidth / totalWidth;
        float scaleY = cameraHeight / totalHeight;

        float finalScale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(
            finalScale * extraScaleX,
            finalScale * extraScaleY,
            1f
        );

        _initialCameraSize = targetCamera.orthographicSize;
        _initialAspect = targetCamera.aspect;
    }
}