using Godot;
using System;

public partial class Mob : CharacterBody2D
{
	[Export]
	private int speed { set; get; } = 75;

	Player target;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		target = (Player)GetTree().GetFirstNodeInGroup("Player");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _PhysicsProcess(double delta)
	{
		Vector2 targetPos = target.Position - Position;

        Vector2 velocity = Vector2.Zero;

        velocity = targetPos.Normalized() * speed;

		Velocity = velocity;

		MoveAndSlide();
    }
}
