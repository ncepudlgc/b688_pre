using Godot;
using System;
using Godot.Collections;

public partial class CoreManual : Node2D
{
	private Node2D node_entity;
	private ColorRect node_alignment;
	
	public override void _Ready()
	{
		node_entity = GetParent<Node2D>();
		node_alignment = GetNode<ColorRect>("alignment");
	}
	
	public override void _Process(double delta)
	{
		Rotation += (float)delta;
		node_alignment.Rotation -= (float)delta * 2;
	}
	
	private void _on_center_gui_input(InputEvent @event)
	{
		// Check if the event is a mouse button press
		if (@event is InputEventMouseButton mouseEvent && 
			mouseEvent.ButtonIndex == MouseButton.Left && 
			mouseEvent.Pressed)
		{
			Variant[] variantArray = new Variant[] { node_entity.Get("EntityAlignment"), "activation", "activate" };
			Godot.Collections.Array godotArray = new Godot.Collections.Array(variantArray);
			Global.Instance.ProcessTriggers(godotArray, this);
			GD.Print("CLICKED CORE: EVENT " + @event.ToString());
		}
	}
}
