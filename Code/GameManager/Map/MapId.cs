using Godot;
using System;
using System.Collections.Generic;



public enum TileType : int
{
    Empty = 0,
    WallNoCollision = 1,
    WallCollision = 2,
    Unknown = 3,

}

public static class TileDirection
{
    public static Vector2I Left = new Vector2I(0,1);
    public static Vector2I Right = new Vector2I(2,1);
    public static Vector2I UpLeft = new Vector2I(0,0);
    public static Vector2I UpRight = new Vector2I(0,2);
    public static Vector2I Up = new Vector2I(1,0);
    public static Vector2I Down = new Vector2I(1,2);
    public static Vector2I DownLeft = new Vector2I(2,0);
    public static Vector2I DownRight = new Vector2I(2,2);



    public static Vector2I AloneLeft = new Vector2I(3,1);
    public static Vector2I AloneRight = new Vector2I(5,1);
    public static Vector2I AloneUp = new Vector2I(4,0);
    public static Vector2I AloneDown = new Vector2I(4,2);
    
    public static Vector2I None = new Vector2I(1, 1);
}


public class TileTypeClass
{
    public bool collision = false;
    public bool seen = false;
    public Vector2I vecDirection;
    public TileType type;
    public int biome = 0;

    public int decor;

    public int djikstraValue = 0;

    public float noiseValue;

}