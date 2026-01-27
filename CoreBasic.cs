using Godot;
using System;

public partial class CoreBasic : Polygon2D
{
	private Polygon2D node_alignment;
	
	public override void _Ready()
	{
		node_alignment = GetNode<Polygon2D>("alignment");
	}
	
	public override void _Process(double delta)
	{
		Rotation += (float)delta;
		node_alignment.Rotation -= (float)delta * 2;
	}
}
