using Godot;
using System;

public partial class cameraSpringArm : SpringArm3D
{
	[Export] public float MouseSensitivity = 0.003f;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		Input.MouseMode = Input.MouseModeEnum.Captured;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion)
        {
            Rotation = new Vector3(
                Mathf.Clamp(Rotation.X - mouseMotion.Relative.Y * MouseSensitivity, -Mathf.Pi / 2, Mathf.Pi / 4),
                Mathf.Wrap(Rotation.Y - mouseMotion.Relative.X * MouseSensitivity, 0.0f, Mathf.Tau),
                Rotation.Z
            );
        }
	}
}