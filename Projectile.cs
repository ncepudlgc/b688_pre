using Godot;
using System;

public partial class Projectile : Node2D
{
	public Vector2 Velocity { get; set; }
	public float Speed { get; set; } = 300.0f;
	public Node2D Owner { get; set; }
	
	private ColorRect visual;
	private const float WALL_MARGIN = 10.0f;
	
	public override void _Ready()
	{
		// Create a simple visual representation
		visual = new ColorRect();
		visual.Size = new Vector2(4, 4);
		visual.Color = Colors.Yellow;
		visual.Position = new Vector2(-2, -2);
		AddChild(visual);
	}
	
	public override void _Process(double delta)
	{
		// Move projectile
		Position += Velocity * (float)delta;
		
		// Check wall collision
		var viewport = GetViewport();
		if (viewport != null)
		{
			var viewportRect = viewport.GetVisibleRect();
			// Check if projectile hits walls (boundaries)
			if (Position.X < WALL_MARGIN || Position.X > viewportRect.Size.X - WALL_MARGIN || 
				Position.Y < WALL_MARGIN || Position.Y > viewportRect.Size.Y - WALL_MARGIN)
			{
				// Projectile hit the wall, remove it
				QueueFree();
			}
		}
	}
	
	public static Projectile Create(Vector2 position, Vector2 direction, Node2D owner)
	{
		var projectile = new Projectile();
		projectile.Position = position;
		projectile.Velocity = direction.Normalized() * projectile.Speed;
		projectile.Owner = owner;
		return projectile;
	}
}
