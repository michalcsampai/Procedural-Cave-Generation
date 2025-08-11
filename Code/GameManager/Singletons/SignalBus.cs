using Godot;
using System;


public partial class SignalBus : Node2D
{
    private static SignalBus _instance;
    public static SignalBus Instance => _instance;

    [Signal]
    public delegate void GunInEventHandler(string gunName, string action);
    [Signal]
    public delegate void GunOutEventHandler();

    [Signal]
    public delegate void InduceStressEventHandler(float stress);

    [Signal]
    public delegate void PlayerDeathEventHandler();


    public override void _Ready()
    {
        _instance = this;
    }

    public void FreeSignals()
    {
        
    }

}
