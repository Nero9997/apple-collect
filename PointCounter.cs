using Godot;
using System;

public partial class PointCounter : Control
{
	Label Counter;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Counter = FindChild("Label") as Label;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Counter.Text = PointsSystem.Instance.ReturnPoints();
	}
	

}
