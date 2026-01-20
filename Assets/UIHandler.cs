using UnityEngine;
using UnityEngine.UI;

public class UIHandler : MonoBehaviour
{
    [SerializeField] private GameOfLife gameOfLife;
    [SerializeField] private Image pauseButtonImage;
    [SerializeField] private Sprite pauseButtonSprite, playButtonSprite;

    public void TogglePauseGame()
    {
        gameOfLife.Paused = !gameOfLife.Paused;
        pauseButtonImage.sprite = gameOfLife.Paused ? pauseButtonSprite : playButtonSprite;
    }
}
