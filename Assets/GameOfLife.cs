using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class GameOfLife : MonoBehaviour
{
    // Conway's Game of Life Rules https://en.wikipedia.org/wiki/Conway%27s_Game_of_Life#:~:text=Any%20live%20cell,if%20by%20reproduction.

    [SerializeField] private GameObject cellPrefab;
    [SerializeField] private Sprite cellSprite, deadCellSprite;
    [SerializeField] [Tooltip("Time in seconds between game updates")] private float updateRate = 1.0f;
    [SerializeField] [Tooltip("Preset levels to cycle through with the arrows")] private List<GameGrid> gameGrids;

    public bool Paused { get; set; } = true;

    private Dictionary<Vector2Int, GameObject> cells = new();
    private float updateTimer = 0.0f;
    private float gridUnitSize; // Size of the grid cells in pixels computed based on the size of the cell/dead sprite
    private int currentGameGridIndex = 0; // The index of the current game grid

    private void Awake()
    {
        Debug.Assert(cellSprite.rect.width == cellSprite.rect.height, "Cell sprite must be square");
        Debug.Assert(cellSprite.rect.width == deadCellSprite.rect.width, "Sprite for alive and dead cells must be the same size");
        gridUnitSize = cellSprite.rect.width / cellSprite.pixelsPerUnit;

        Debug.Assert(gameGrids.Count != 0, "Please add at least one game grid");
        SetGrid(currentGameGridIndex);
    }

    private void Update()
    {
        updateTimer += Time.deltaTime;

        if(Paused) return;
        if(updateTimer < updateRate) return;

        updateTimer = 0.0f;
        HashSet<Vector2Int> deadCellsWithLivingNeighbours = new();
        List<Vector2Int> locationsOfCellsToKill = new();
        List<Vector2Int> locationsOfCellsToSpawn = new();

        foreach(Vector2Int location in cells.Keys)
        {
            (int livingNeighbours, List<Vector2Int> deadNeighbours) = CheckNeighbours(location);
            deadCellsWithLivingNeighbours.UnionWith(deadNeighbours);
            if(livingNeighbours < 2 || livingNeighbours > 3) locationsOfCellsToKill.Add(location); // Rules 1, 2, 3
        }

        foreach(Vector2Int location in deadCellsWithLivingNeighbours)
        {
            (int livingNeighbours, var _) = CheckNeighbours(location);
            if(livingNeighbours == 3) locationsOfCellsToSpawn.Add(location);  // Rule 4
        }

        foreach(Vector2Int location in locationsOfCellsToKill)
        {
            KillCell(location); 
        }

        foreach(Vector2Int location in locationsOfCellsToSpawn)
        {
            SpawnCell(location);
        }
    }

    public void SpawnCell(Vector2Int location)
    {
        if(CellIsAlive(location)) return;

        Vector3 spawnPoint = GridPointToWorldPoint(location);
        GameObject cell = Instantiate(cellPrefab, spawnPoint, new Quaternion(0, 0, 0, 0));
        cells.Add(location, cell);
        Debug.Log(location);
    }

    public void KillCell(Vector2Int location)
    {
        if(!CellIsAlive(location)) return;

        Destroy(cells[location]);
        cells.Remove(location);
    }

    public bool CellIsAlive(Vector2Int location)
    {
        return cells.TryGetValue(location, out GameObject _);
    }

    public void SelectNextGrid()
    {
        int newGameGridIndex = (currentGameGridIndex + 1) % gameGrids.Count;
        SetGrid(newGameGridIndex);
    }

    public void SelectPreviousGrid()
    {
        int newGameGridIndex = (currentGameGridIndex - 1 + gameGrids.Count) % gameGrids.Count;
        SetGrid(newGameGridIndex);
    }

    // Returns the number of living neighbours and a list of locations of dead neighbours
    private (int, List<Vector2Int>) CheckNeighbours(Vector2Int location)
    {
        int numLivingNeighbours = 0;
        List<Vector2Int> deadNeighbours = new ();

        for(int i = -1; i < 2; i++)
            for(int j = -1; j < 2; j++)
            {
                if(i == 0 && j == 0) continue;

                Vector2Int currentLocation = new(location.x + i, location.y + j);
                if(CellIsAlive(currentLocation))
                    numLivingNeighbours++;
                else
                    deadNeighbours.Add(currentLocation);
            }

        return (numLivingNeighbours, deadNeighbours);
    }

    private void KillAllCells()
    {
        foreach(Vector2Int location in cells.Keys.ToList())
        {
            KillCell(location);
        }
    }

    // Sets the current cell layout to the grid at gridIndex in gameGrids
    private void SetGrid(int gridIndex)
    {
        Debug.Assert(gridIndex < gameGrids.Count, "Tried to set current game grid to invalid index");
        Debug.Assert(gameGrids[gridIndex] != null, $"Game grid at index {gridIndex} is null");

        currentGameGridIndex = gridIndex;
        KillAllCells();

        foreach(Vector2Int location in gameGrids[currentGameGridIndex].locations)
        {
            SpawnCell(location);
        }
    }

    private Vector3 GridPointToWorldPoint(Vector2Int gridPoint)
    {
        float worldX = gridPoint.x * gridUnitSize + (gridUnitSize / 2);
        float worldY = gridPoint.y * gridUnitSize + (gridUnitSize / 2);
        return new Vector3(worldX, worldY, 0);
    }
}