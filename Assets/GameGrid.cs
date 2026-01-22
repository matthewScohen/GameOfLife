using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GameGrid", menuName = "Scriptable Objects/GameGrid")]
public class GameGrid : ScriptableObject
{
    public List<Vector2Int> locations = new();
}
