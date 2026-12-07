using Microsoft.Xna.Framework;

namespace ForgeTheGame.World;

public class TileMap(int[,]tileMap)
{
    private int[,] tileMap { get; } = tileMap;
    private Vector2[,] _isometricPositions { get; } = new Vector2[tileMap.GetLength(0), tileMap.GetLength(1)];

    public void CalculateIsometricPositions()
    {
        for (int i = 0; i < tileMap.GetLength(0); i++)
        {
            for (int j = 0; j < tileMap.GetLength(1); j++)
            {
                _isometricPositions[i, j] = new Vector2((j - i) * 32, (i + j) * 16);
            }
        }
        
    }
    
    
}