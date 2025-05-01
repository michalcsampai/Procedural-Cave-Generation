using Godot;
using System;
using System.Collections.Generic;


public partial class TriggerPosition : Area2D
{
    public Vector2 areaSize;
    private CollisionShape2D colShape;




    public override void _Ready()
	{
	}


    public void Initialize(Vector2 _pos, Vector2 _size)
    {
        areaSize = _size;
        colShape = FindChild("CollShape") as CollisionShape2D;
        RectangleShape2D s = colShape.Shape as RectangleShape2D;
        s.Size = areaSize;
        GlobalPosition = _pos;
    }



    public override void _Draw()
    {
        
        //DrawRect(new Rect2(Vector2.Zero-areaSize/2, areaSize),Colors.Red);

        QueueRedraw();
    }


    public bool IsPlayerIn()
    {

        if(GetOverlappingBodies().Count > 0) return true;
        return false;
    }
}