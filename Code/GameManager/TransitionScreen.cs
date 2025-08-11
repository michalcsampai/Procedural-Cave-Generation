using Godot;
using System;

public partial class TransitionScreen : CanvasLayer
{

    private string message;

    private Button tryAgainButton;
    private Button quitToMenuButton;
    private Button quitGameButton;



    public override void _Ready()
    {
        tryAgainButton = FindChild("PlayButton") as Button;
        quitToMenuButton = FindChild("MainMenuButton") as Button;
        quitGameButton = FindChild("QuitButton") as Button;

        tryAgainButton.Pressed += TryAgain;
        quitToMenuButton.Pressed += QuitToMenu;
        quitGameButton.Pressed += QuitGame;

    }

    public void TryAgain()
    {
        StageManager.Instance.LoadStage("res://Scenes/Stages/world.tscn");
    }

    public void QuitToMenu()
    {
        StageManager.Instance.LoadStage("res://Scenes/Stages/main_menu.tscn");
    }

    public void QuitGame()
    {
        GetTree().Quit();
    }

}