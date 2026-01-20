using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

public class InputHandler : MonoBehaviour
{
    [Header("Camera Controls")]
    [SerializeField] [Tooltip("The maximum size of the camera to limit how far the user can zoom out")] private float maxCameraSize = 450;
    [SerializeField] [Tooltip("The minimum size of the camera to limit how far the user can zoom in")] private float minCameraSize = 75;
    [SerializeField] [Tooltip("How quickly the camera will zoom when scrolling")] private float zoomSensitivity = 2;

    [Header("Scene References")]
    [SerializeField] private Camera gameCamera;
    [SerializeField] private GameOfLife gameOfLife;

    private readonly float CellSize = 20.48f;

    public void OnMoveCamera(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        if(input.magnitude > 1 || input == Vector2.zero)
            return;

        input.x *= CellSize;
        input.y *= CellSize;
        gameCamera.transform.Translate(new Vector3(input.x, input.y, 0));
    }

    private void OnZoomCamera(InputValue value)
    {
        float zoomDirection = value.Get<float>();
        float newCameraSize = gameCamera.orthographicSize + (zoomDirection * zoomSensitivity);
        gameCamera.orthographicSize = Mathf.Clamp(newCameraSize, minCameraSize, maxCameraSize);
    }

    private void OnClick(InputValue value)
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;
            
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector3 clickWorldPoint = Camera.main.ScreenToWorldPoint(mouseScreenPos);
        Vector2Int cellSpawnLocation = WorldPointToGridPoint(clickWorldPoint);

        if(gameOfLife.CellIsAlive(cellSpawnLocation))
            gameOfLife.KillCell(cellSpawnLocation);
        else
            gameOfLife.SpawnCell(cellSpawnLocation);
    }

    private Vector2Int WorldPointToGridPoint(Vector3 worldPoint)
    {
        int gridX = Mathf.FloorToInt(worldPoint.x / CellSize);
        int gridY = Mathf.FloorToInt(worldPoint.y / CellSize);
        return new Vector2Int(gridX, gridY);
    }
}
