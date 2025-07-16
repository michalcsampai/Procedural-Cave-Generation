using Godot;
using System;
using System.Collections.Generic;




public abstract partial class Container : StaticBody2D
{
    [Export]
    public string[] containerContents;

    [Export]
    public int contentValue;
    [Export]
    public Vector2I size;
    public AnimationPlayer animationPlayer;

    public bool isOpen;


    public override void _Ready()
    {

        animationPlayer = (AnimationPlayer)FindChild("AnimationPlayer");
    }
}