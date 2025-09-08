using Godot;
using System;
using System.Globalization;




public partial class GameState : Node2D
{
    private static GameState _instance;
    public static GameState Instance => _instance;

    public int spiritNumber;
    public int machineNumber;


    public override void _Ready()
    {
        _instance = this;
    }
    
}   