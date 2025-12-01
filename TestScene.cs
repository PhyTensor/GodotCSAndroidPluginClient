using Godot;
using System;

public partial class TestScene : Control
{
    [Export] public required Button SayButton;
    [Export] public required Button PrintButton;
    [Export] public required Label Info;

    public GodotObject plugin;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        if (Engine.HasSingleton("GodotAndroidPluginTemplate"))
        {
            plugin = Engine.GetSingleton("GodotAndroidPluginTemplate");
            GD.Print("GodotAndroidPluginTemplate is ready");

			plugin.Connect("userSayHello", new Callable(this, "_OnUserSayHello"));
			plugin.Connect("userPrintHello", new Callable(this, "_OnUserPrintHello"));

            SayButton.Pressed += SayButtonPressed;
            PrintButton.Pressed += PrintButtonPressed;
            Info.Text = "Started";
        }
        else
        {
            GD.PrintErr("GodotAndroidPluginTemplate is not ready");
        }
    }

    private void SayButtonPressed()
    {
        plugin.Call("sayHello");
    }

    private void PrintButtonPressed()
    {
        string a = (string) plugin.Call("printHello");
		GD.Print(a);
    }

	private void _OnUserSayHello(bool success)
	{
		Info.Text += "\n";
		Info.Text += success ? "Success Say Hello" : "Failed Say Hello";
	}

	private void _OnUserPrintHello(string message)
	{
		Info.Text += "\n";
		Info.Text += message;
	}
}
