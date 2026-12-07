namespace ForgeTheGame.Tiles;

public class TilesDTO
{
    public int Id { get; set; }
    public string Texture { get; set; }
    public int[] Anchor { get; set;}
    
    public TilesDTO(int id, string texture, int[] anchor)
    {
        Id = id;
        Texture = texture;
        Anchor = anchor;
    }
}