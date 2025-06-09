using Godot;
using System;
using System.Collections.Generic;

public partial class MapChunk : Node2D
{


    private int height;
    private int width;

    private Vector2I posWorld;


    private int tileSize;
    private TileMapLayer coreLayer;
    private TileMapLayer decorLayer;

    private List<Node2D> chunkObjects;
    private List<Enemy> chunkEnemies;

    public void CreateChunk(int _height, int _width, int _tileSize, Vector2I _pos, TileType[,] _map, List<MapObject> objects)
    {
        coreLayer = FindChild("CoreLayer") as TileMapLayer;
        decorLayer = FindChild("DecorLayer") as TileMapLayer;

        width = _width;
        height = _height;
        tileSize = _tileSize;
        posWorld = _pos;


        chunkObjects = new List<Node2D>();
        chunkEnemies = new List<Enemy>();




        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                switch (_map[x, y])
                {

                    case TileType.Empty:
                        coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 2));
                        break;
                    case TileType.WallNoCollision:
                        coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 1));
                        break;
                    case TileType.WallCollision:
                        coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 0));
                        break;
                    default:
                        coreLayer.SetCell(new Vector2I(x, y), 0, new Vector2I(0, 2));
                        break;
                }
            }
        }


        foreach (MapObject obj in objects)
        {
            //GD.Print(obj.localPosition);
            if (!isInChunk(obj.localPosition * tileSize)) continue;

            PackedScene ps = ItemManager.GetItemByName(obj.name);

            var instace = ps.Instantiate();

            Node2D item = (Node2D)instace;
            AddChild(item);
            item.GlobalPosition = obj.localPosition * tileSize;

            if (item is Enemy) chunkEnemies.Add(item as Enemy);
            else chunkObjects.Add(item);
        
        }
    }


    public Vector2 GetRealCenter()
    {
        return new Vector2(width, height) * tileSize * posWorld + new Vector2(width, height) / 2 * tileSize;
    }

    public Vector2I GetPosWorld()
    {
        return posWorld;
    }

    public bool isInChunk(Vector2 pos)
    {
        Vector2 chunkStart = posWorld * tileSize * new Vector2(width, height);
        Vector2 chunkEnd = chunkStart + new Vector2(width, height) * tileSize;

        return pos.X > chunkStart.X && pos.X < chunkEnd.X && pos.Y > chunkStart.Y && pos.Y < chunkEnd.Y;

    }
    public void SetActive(bool active)
    {
        foreach (Node2D item in chunkObjects)
        {
            item.Visible = active;
        }
        foreach (Enemy enemy in chunkEnemies)
        {
            enemy.SetActive(active);
        }

        coreLayer.Enabled = active;

        decorLayer.Enabled = active;
    }


    public void Print()
    {
        GD.Print("Chunk id:" + posWorld.X + " " + posWorld.Y + " : " + "status: " + coreLayer.Visible);
    }
}
