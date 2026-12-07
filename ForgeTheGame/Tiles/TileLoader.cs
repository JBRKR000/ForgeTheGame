using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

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

    public static List<TilesDTO> DeserializeTiles()
    {
        var candidate = ReadTile();
        var deserializeOptons = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true
        };
        var result = JsonSerializer.Deserialize<List<TilesDTO>>(candidate,  deserializeOptons);

        foreach (var tile in result)
        {
            Console.WriteLine(tile.Texture);
        }
        
        return result;
    }
}