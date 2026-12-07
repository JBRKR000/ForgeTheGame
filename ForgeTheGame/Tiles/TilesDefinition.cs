using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace ForgeTheGame.Tiles;

public class TilesDefinition(int id, Texture2D texture, Vector2 anchor)
{
    int Id  { get; init; } = id;
    Texture2D Texture { get; init; } = texture;
    Vector2 Anchor { get; init; } = anchor;
}