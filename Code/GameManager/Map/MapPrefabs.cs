using Godot;
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;




public class MapObject
{
    public int id;
    public string name;
    public Vector2I localPosition;
    public MapObject(Vector2I pos, int i, string newName)
    {
        localPosition = pos;
        id = i;
        name = newName;
    }

    public MapObject Clone()
    {
        return new MapObject(this.localPosition, this.id, this.name); // Copy constructor
    }
}

public class MapPrefab
{
    public int id;
    public int height;
    public int width;
    public float neededCorealtion = 0.99f;

    public TileType[,] prefabTiles;
    public MapObject[] prefabObjects;

    public MapPrefab(TileType[,] _map, MapObject[] _prefabObjects, int i)
    {
        id = i;
        prefabTiles = Rotate90Clockwise(_map);
        prefabObjects = _prefabObjects;
        width = prefabTiles.GetLength(0);
        height = prefabTiles.GetLength(1);
    }

    public MapPrefab(TileType[,] _map, MapObject[] _prefabObjects, int i, float correlation)
    {
        id = i;
        prefabTiles = _map;
        prefabObjects = _prefabObjects;
        width = prefabTiles.GetLength(0);
        height = prefabTiles.GetLength(1);
        neededCorealtion = correlation;
    }

    private TileType[,] Rotate90Clockwise(TileType[,] original)
    {
        int rows = original.GetLength(0);
        int cols = original.GetLength(1);
        TileType[,] rotated = new TileType[cols, rows];

        for (int x = 0; x < rows; x++)
        {
            for (int y = 0; y < cols; y++)
            {
                rotated[cols - 1 - y, x] = original[x, y];

            }
        }
        return rotated;
    }
}

public static class MapPrefabs
{



    public static readonly MapPrefab potCampLeft = new MapPrefab(
        new TileType[,]
        {
            { TileType.Empty,          TileType.Empty,           TileType.Empty,          TileType.Empty,          TileType.Unknown,         TileType.WallNoCollision},
            { TileType.Empty,          TileType.Empty,           TileType.Empty,          TileType.Empty,          TileType.Unknown,         TileType.WallNoCollision},
            { TileType.Empty,          TileType.Empty,           TileType.Empty,          TileType.Empty,          TileType.WallNoCollision, TileType.WallNoCollision},
            { TileType.WallNoCollision,TileType.WallNoCollision, TileType.WallNoCollision,TileType.WallNoCollision,TileType.WallNoCollision, TileType.WallNoCollision}
        },
        new MapObject[]
        {
            new MapObject(new Vector2I(2, 3), 0, "pot"),
            new MapObject(new Vector2I(4, 3), 0, "pot")
        },
    0
    );

    public static readonly MapPrefab potCampRight = new MapPrefab(
    new TileType[,]
    {
            { TileType.WallNoCollision,TileType.Unknown,                  TileType.Empty,           TileType.Empty,          TileType.Empty,          TileType.Empty},
            { TileType.WallNoCollision,TileType.Unknown,                  TileType.Empty,           TileType.Empty,          TileType.Empty,          TileType.Empty},
            { TileType.WallNoCollision,TileType.WallNoCollision,          TileType.Empty,           TileType.Empty,          TileType.Empty,          TileType.Empty},
            { TileType.WallNoCollision,TileType.WallNoCollision,          TileType.WallNoCollision, TileType.WallNoCollision,TileType.WallNoCollision,TileType.WallNoCollision }
    },
    new MapObject[]
    {
            new MapObject(new Vector2I(1, 3), 0,"box_1"),
            //new MapObject(new Vector2I(3, 3), 0,"pot")
    },
0
);


    public static readonly MapPrefab stalagUp = new MapPrefab(
    new TileType[,]
    {
            {TileType.Unknown,          TileType.WallNoCollision,   TileType.WallNoCollision,   TileType.Unknown,},
            {TileType.Empty,            TileType.WallNoCollision,   TileType.WallNoCollision,   TileType.Empty,},
            {TileType.Empty,            TileType.Empty,             TileType.Empty,             TileType.Empty,},
            {TileType.Empty,            TileType.Empty,             TileType.Empty,             TileType.Empty,},
            {TileType.Empty,            TileType.Empty,             TileType.Empty,             TileType.Empty}
    },
    new MapObject[]
    {
            new MapObject(new Vector2I(1, 2), 1,"stalagnate_up")
    },
    1
    );

    public static readonly MapPrefab stalagDown = new MapPrefab(
    new TileType[,]
    {
            { TileType.Empty,          TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.Empty,          TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.Empty,          TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.Empty,          TileType.WallNoCollision, TileType.WallNoCollision,TileType.Empty,          },
            { TileType.Unknown        ,TileType.WallNoCollision, TileType.WallNoCollision,TileType.Unknown }
    },
    new MapObject[]
    {
            new MapObject(new Vector2I(1, 3), 2,"stalagnate_down"),
    },
2
);



    public static readonly MapPrefab skeletonPlace = new MapPrefab(
    new TileType[,]
    {
            { TileType.Empty,          TileType.Empty,           TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.Empty,          TileType.Empty,           TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.Empty,          TileType.Empty,           TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.Empty,          TileType.Empty,           TileType.Empty,           TileType.Empty,          TileType.Empty,          },
            { TileType.WallNoCollision,TileType.WallNoCollision, TileType.WallNoCollision, TileType.WallNoCollision,TileType.WallNoCollision,},
            { TileType.WallNoCollision,TileType.WallNoCollision, TileType.WallNoCollision, TileType.WallNoCollision,TileType.WallNoCollision }
    },
    new MapObject[]
    {
            new MapObject(new Vector2I(1, 4), 2,"skeleton"),
    },
3
);
    public static readonly MapPrefab startPos = new MapPrefab(CreateStartPos(),new MapObject[] {},4, 0.99f);


    public static readonly List<MapPrefab> allPrefabs = new List<MapPrefab>
    {
        //startPos,
        potCampLeft,
        potCampRight,
        stalagUp,
        stalagDown,
        skeletonPlace

    };

    private static TileType[,] CreateStartPos()
    {
        TileType[,] map = new TileType[49, 5];
        
        for (int x = 0; x < 49; x++)
		{

            for (int y = 0; y < 5; y++)
            {
                if(x == 48)map[x, y] = TileType.WallNoCollision;
                else map[x, y] = TileType.Empty;
            }   
		}


        return map;
    }

}