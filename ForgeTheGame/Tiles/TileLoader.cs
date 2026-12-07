using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace ForgeTheGame.Tiles;

public static class TileLoader
{
    private const string JsonFilePath = "Content/tiles.json";
    
    private static string ReadTile()
    {
        string tileFile;
        try
        {
            tileFile = File.ReadAllText(JsonFilePath);
        }
        catch (IOException e)
        {
            throw new IOException("Could not load tile file: " + JsonFilePath  + e);
        }
        return tileFile;
    }

    private static List<TilesDTO> DeserializeTiles()
    {
        var candidate = ReadTile();
        var deserializeOptons = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };
        var result = JsonSerializer.Deserialize<List<TilesDTO>>(candidate,  deserializeOptons);
        
        return result;
    }

    public static Dictionary<int, TilesDefinition> LoadTexture(ContentManager contentManager)
    {
        var tilesAvailable = DeserializeTiles();
        Dictionary<int, TilesDefinition> tilesDictionairy = new Dictionary<int, TilesDefinition>();
        
        foreach (var tile in tilesAvailable)
        {
            try
            {
                 Texture2D tileTexture = contentManager.Load<Texture2D>(tile.Texture);
                 Vector2 tileAnchor = new Vector2(tile.Anchor[0], tile.Anchor[1]);
                 TilesDefinition tilesDefinition = new TilesDefinition(tile.Id, tileTexture, tileAnchor);
                 tilesDictionairy.Add(tile.Id, tilesDefinition);
                 
            }catch(ArgumentNullException  e)
            {
                throw new ArgumentNullException("Could not load texture: " + tile.Texture + " Check if it's null");
            }
        }

        return tilesDictionairy;
    }
}