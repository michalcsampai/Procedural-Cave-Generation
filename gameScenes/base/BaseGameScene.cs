using Godot;
using System;

public partial class BaseGameScene : Node2D
{
    public PlayerControler player;
    public CameraScript camera;

    public UI_Manager uiManager;


    public override void _Ready()
    {
        player = FindChild("Player") as PlayerControler;
        camera = FindChild("CameraAnchor") as CameraScript;
        uiManager = FindChild("UI") as UI_Manager;

        camera.target = player;
        if(uiManager != null)uiManager.Inicialize(player);

    }

    public void ActivateScene()
    {
        player.active = true;
        camera.status = GameStatus.OnePlayer;
        camera.active = true;

        uiManager.PlayAnimation("fade_out");
    }
}
