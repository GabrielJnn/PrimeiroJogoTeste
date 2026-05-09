using Godot;
using System;

public partial class Alvo : Area2D
{
	private AudioStreamPlayer _audioPlayer;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_audioPlayer = new AudioStreamPlayer();
		_audioPlayer.Stream = GD.Load<AudioStream>("res://confirmation_003.ogg");
		AddChild(_audioPlayer);
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public override void _InputEvent(Viewport viewport, InputEvent @event, int shapeIdx)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.Pressed && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			_audioPlayer.Play();
			Vector2 screenSize = GetViewportRect().Size;
			float randomX = GD.Randf() * screenSize.X;
			float randomY = GD.Randf() * screenSize.Y;
			Position = new Vector2(randomX, randomY);
		}
	}
}
