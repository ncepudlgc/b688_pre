using Godot;
using System;
using Godot.Collections;

public partial class CoreAuto : Polygon2D
{
	private Node2D node_entity;
	private Polygon2D node_alignment;
	
	public override void _Ready()
	{
		node_entity = GetParent<Node2D>();
		node_alignment = GetNode<Polygon2D>("alignment");
	}
	
	public override void _Process(double delta)
	{
		Rotation += (float)delta;
		node_alignment.Rotation -= (float)delta * 2;
	}
	
	private void _on_timer_timeout()
	{
		Variant[] variantArray = new Variant[] { node_entity.Get("EntityAlignment"), "activation", "activate" };
		Godot.Collections.Array godotArray = new Godot.Collections.Array(variantArray);
		Global.Instance.ProcessTriggers(godotArray, this);
	}
}
