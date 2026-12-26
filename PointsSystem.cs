using Godot;
using System;

public partial class PointsSystem : Node
{
	public static PointsSystem Instance {get; set;}
	private int points {get; set;}
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Instance = this;
		points = 0;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void AddPoint()
	{
		points += 1;
		GD.Print(points);
	}

	public string ReturnPoints()
	{
		return points.ToString(); 
		
	}
}
