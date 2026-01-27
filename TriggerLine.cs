using Godot;
using System;

public partial class TriggerLine : Line2D
{
	private Node2D source_node;
	private Node2D target_node;
	
	private void UpdateLinePoint(Vector2 sourcePosition)
	{
		SetPointPosition(0, sourcePosition);
		SetPointPosition(1, target_node.GlobalPosition);
	}
	
	public override void _Ready()
	{
		Tween tween = CreateTween();
		tween.TweenMethod(Callable.From<Vector2>(UpdateLinePoint), source_node.GlobalPosition, target_node.GlobalPosition, 0.2);
		tween.Finished += QueueFree;
	}
} 
