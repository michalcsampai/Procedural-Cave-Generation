using Godot;
using System;


public partial class SignalBus : Node2D
{
    private static SignalBus _instance;
    public static SignalBus Instance => _instance;

    [Signal]
    public delegate void GunInEventHandler(string gunName,string action);
    [Signal]
    public delegate void GunOutEventHandler();


    public override void _Ready()
    {
        _instance = this;
    }
}
