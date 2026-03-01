using UnityEngine;

[RequireComponent(typeof(Camera))]
public class WidthFitCamera : MonoBehaviour
{
    public float desiredWorldWidth = 500f;
    
    [Tooltip("Set this to the level height in blocks. LevelLoader sets this at runtime.")]
    public float levelHeight = 100f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void LateUpdate()
    {
        float aspect = (float)Screen.width / Screen.height;
        float orthographicHeight = desiredWorldWidth / (2f * aspect);
        cam.orthographicSize = orthographicHeight;

        Vector3 pos = cam.transform.position;
        // Horizontally: center the camera on the level width
        pos.x = desiredWorldWidth / 2f;
        // Vertically: center the camera on the EXACT middle of the level height
        // The level runs from Y=0 to Y=levelHeight, so the center is levelHeight/2
        pos.y = levelHeight / 2f;
        
        cam.transform.position = pos;
    }
}
