using Godot;
using System;
using static Godot.ResourceLoader;

public partial class StageManager : CanvasLayer
{

    private static StageManager _instance;
    public static StageManager Instance => _instance;

    private AnimationPlayer animPlayer;
    private bool isLoading;
    private Node currLodedNode;
    private string currPath;



    public override void _Ready()
    {
        isLoading = false;
        animPlayer = FindChild("AnimationPlayer") as AnimationPlayer;
        _instance = this;
        Visible = false;
        currLodedNode = GetTree().Root.GetChild(2);
    }

    public override void _Process(double delta)
    {
        if (!isLoading || currPath == "") return;

        ThreadLoadStatus status = LoadThreadedGetStatus(currPath);

        if (status == ThreadLoadStatus.Loaded)
        {
            Instantiate();
        }
        
    }


    public void LoadStage(string path)
    {
        if (isLoading || path == "") return;

        Visible = true;
        isLoading = true;
        animPlayer.Play("loading");
        currPath = path;
        LoadThreadedRequest(currPath,"", true);

        if (currLodedNode == null) return;
        currLodedNode.QueueFree();
 
    }

    public void Instantiate()
    {
        PackedScene stage = LoadThreadedGet(currPath) as PackedScene;
        currLodedNode = stage.Instantiate();
        GetTree().Root.AddChild(currLodedNode);
        isLoading = false;
        Visible = false;
    }
}
