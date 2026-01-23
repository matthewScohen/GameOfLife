using UnityEditor;
using UnityEditor.PackageManager.UI;
using UnityEngine;

public class GameGridMakerWindow : EditorWindow
{
    private GameGrid gameGrid;

    private const int CellSize = 25; // Size of each cell in pixels
    private const int OutlineWidth = 1; // Size of the outline around the cells in the grid in pixels
    private static readonly Vector2Int GridCenterOffset = new(14,11); // How far to offset (0,0) from the bottom left cell (e.g. an offset of (5,7) puts (0,0) 5 cells right and 7 cells down from the top left cell)
    private static readonly Vector2Int DefaultWindowSize = new(800,600); // Default size of the editor window in pixels

    [MenuItem("Tools/Level Map Editor")]
    public static void Open()
    {
       GameGridMakerWindow window = GetWindow<GameGridMakerWindow>("Game Grid Editor");
       window.position = new Rect(window.position.position, DefaultWindowSize);
    }

    private void OnGUI()
    {
        gameGrid = (GameGrid)EditorGUILayout.ObjectField("Game Grid", gameGrid, typeof(GameGrid), false);

        if (gameGrid == null)
        {
            EditorGUILayout.HelpBox("Select a Game Grid to edit", MessageType.Info);
            return;
        }

        DrawGrid();
    }

    private void DrawGrid()
    {
        Rect gridRegion = GUILayoutUtility.GetRect(0, 0, GUILayout.ExpandWidth(true), GUILayout.ExpandHeight(true));

        for (int x = 0; x < position.width / CellSize; x++)
            for (int y = 0; y < position.height / CellSize; y++)
            {
                Vector2Int location = new(x - GridCenterOffset.x, -y + GridCenterOffset.y); // y is negated and the offset is added to orient the tool so the positive y axis points up to match the actual game

                Rect cellRect = new(gridRegion.x + x * (CellSize + OutlineWidth), gridRegion.y + y * (CellSize + OutlineWidth), CellSize - OutlineWidth, CellSize - OutlineWidth);
                bool filled = gameGrid.locations.Contains(location);

                if(!filled && location == Vector2Int.zero) // Mark the center in blue if it's not filled
                    EditorGUI.DrawRect(cellRect, Color.blue);
                else
                    EditorGUI.DrawRect(cellRect, filled ? Color.green : Color.gray);
                    

                if (!(Event.current.type == EventType.MouseDown && cellRect.Contains(Event.current.mousePosition)))
                    continue;
                    
                ToggleCell(location);
                Event.current.Use(); // Event must be marked as used here to stop the event from propogating to future frames and constantly toggling the cell
            }
    }

    private void ToggleCell(Vector2Int location)
    {
        if (gameGrid.locations.Contains(location))
            gameGrid.locations.Remove(location);
        else
            gameGrid.locations.Add(location);

        EditorUtility.SetDirty(gameGrid); // This must be called to notify unity the asset has changed
    }
}
