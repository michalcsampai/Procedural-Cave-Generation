using Godot;
using System;
using System.Collections.Generic;

public partial class MapChunk : Node2D
{

    public bool active;
    private int height;
    private int width;

    private Vector2I indexWorld;

    private int tileSize;
    private TileMapLayer coreLayer;
    private TileMapLayer backgroundLayer;
    private TileMapLayer decorLayer;

    private TileMapLayer djikstraLayer;

    private Sprite2D fogOfWar;
    private List<Node2D> chunkObjects;
    private List<Enemy> chunkEnemies;

    private RandomNumberGenerator rng = new RandomNumberGenerator();



    public override void _Process(double delta)
    {

    }

    public void CreateChunk(int _height, int _width, int _tileSize, Vector2I _pos, TileTypeClass[,] _map, List<MapObject> objects, int seed)
    {
        coreLayer = FindChild("CoreLayer") as TileMapLayer;
        decorLayer = FindChild("DecorLayer") as TileMapLayer;
        backgroundLayer = FindChild("BackgroundLayer") as TileMapLayer;
        djikstraLayer = FindChild("DjikstraMap") as TileMapLayer;
        fogOfWar = FindChild("SpriteFog2D") as Sprite2D;
        width = _width;
        height = _height;
        tileSize = _tileSize;
        indexWorld = _pos;
        rng.Seed = (ulong)seed;


        chunkObjects = new List<Node2D>();
        chunkEnemies = new List<Enemy>();

        CreateFogTextures();

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (_map[x, y].type == TileType.WallCollision)
                {
                    if (_map[x, y].vecDirection == TileDirection.AloneDown || _map[x, y].vecDirection == TileDirection.AloneUp ||
                        _map[x, y].vecDirection == TileDirection.AloneLeft || _map[x, y].vecDirection == TileDirection.AloneRight)
                    {
                        coreLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, _map[x, y].vecDirection);
                        backgroundLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, new Vector2I(0, 0));
                        continue;
                    }
                    int random = rng.RandiRange(0, 3);
                    int randomDecal = rng.RandiRange(0, 5);

                    if (random == 3) coreLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, new Vector2I(0, 3) + _map[x, y].vecDirection);
                    else if (random == 2) coreLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, new Vector2I(3, 3) + _map[x, y].vecDirection);
                    else coreLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, _map[x, y].vecDirection);

                    backgroundLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, new Vector2I(0, 0));

                    //Set Decal
                    if (_map[x, y].vecDirection == TileDirection.Up && random > 2)
                    {
                        decorLayer.SetCell(new Vector2I(x, y - 1), _map[x, y].biome, new Vector2I(randomDecal, 0));
                    }
                }
                else if (_map[x, y].type == TileType.WallNoCollision)
                    coreLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, new Vector2I(1, 1));
                else if (_map[x, y].type == TileType.Empty) //backgound
                {
                    backgroundLayer.SetCell(new Vector2I(x, y), _map[x, y].biome, new Vector2I(0, _map[x, y].decor));
                }


                if (_map[x, y].djikstraValue == 1)
                {
                    djikstraLayer.SetCell(new Vector2I(x, y), 2, new Vector2I(0, 0));
                }
                else if (_map[x, y].djikstraValue == 2)
                {
                    djikstraLayer.SetCell(new Vector2I(x, y), 2, new Vector2I(1, 0));
                }

            }
        }



        //Create Pnjects
        if (objects == null) return;
        foreach (MapObject obj in objects)
        {
            //GD.Print(obj.localPosition);
            if (!isInChunk(obj.localPosition * tileSize))
            {
                //GD.Print("Obj ErrorPos:" + obj.name);
                continue;
            }
            PackedScene ps = ItemManager.GetItemByName(obj.name);
            if (ps == null)
            {
                GD.Print("Obj ErrorName:" + obj.name);
                continue;
            }
            var instace = ps.Instantiate();

            Node2D item = (Node2D)instace;
            AddChild(item);
            item.GlobalPosition = obj.localPosition * tileSize;

            if (item is Enemy) chunkEnemies.Add(item as Enemy);
            else chunkObjects.Add(item);

        }
    }




    public bool InBounds(Vector2I node)
    {
        return node.X >= 0 && node.Y >= 0 && node.X < width && node.Y < height;
    }
    public Vector2 GetRealCenter()
    {
        return new Vector2(width, height) * tileSize * indexWorld + new Vector2(width, height) / 2 * tileSize;
    }


    public Vector2I GetFirstRealTile()
    {
        return new Vector2I(width, height) * indexWorld;
    }
    public Vector2I GetPosWorld()
    {
        return indexWorld;
    }

    public bool isInChunk(Vector2 pos)
    {
        Vector2 chunkStart = indexWorld * tileSize * new Vector2(width, height);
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
        fogOfWar.Visible = active;
        backgroundLayer.Enabled = active;
    }


    public void Print()
    {
        GD.Print("Chunk id:" + indexWorld.X + " " + indexWorld.Y + " : " + "status: " + coreLayer.Visible);
    }


    private void CreateFogTextures()
    {
        Image blackImage = Image.CreateEmpty(tileSize * width * 3, tileSize * height * 3, false, Image.Format.Rgba8);

        blackImage.Fill(Colors.Black);
        ImageTexture fogMask = ImageTexture.CreateFromImage(blackImage);
        fogOfWar.Texture = fogMask;
    }



    public void DisableFog()
    {
        fogOfWar.Visible = false;
    }
    public void ImageSampler(float[,] seenTiles)
    {
        //GD.Print("here");
        fogOfWar.Visible = true;
        //fogOfWar.Visible = false;

        Image image = Image.CreateEmpty(width * 3, height * 3, false, Image.Format.R8);

        for (int x = 0; x < width * 3; x++)
        {
            for (int y = 0; y < height * 3; y++)
            {
                float transparency = Mathf.Clamp(seenTiles[x, y], 0f, 1f);
                image.SetPixel(x, y, new Color(transparency, 0, 0));
            }
        }

        //image.GenerateMipmaps(); // Optional but good for scaling
        ImageTexture fogMask = ImageTexture.CreateFromImage(image);
        ((ShaderMaterial)fogOfWar.Material).SetShaderParameter("fog_mask", fogMask);
    }



}
