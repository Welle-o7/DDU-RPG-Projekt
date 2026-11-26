using Godot;
using System;

public partial class MainMenu : Control
{
	public void OnStartPressed()
	{
		GD.Print("Start was pressed");
        GetTree().ChangeSceneToFile("res://Scenes/world.tscn");

    }
    public void OnExitPressed()
    {
        GD.Print("Exit was pressed");
        GetTree().Quit();
    }
}
