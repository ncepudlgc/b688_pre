using Godot;
using System;
using System.Collections.Generic;

public partial class Entity : Node2D
{
	private Node2D _nodeLayer0;
	private Node2D _nodeLayer1;
	private Node2D _nodeLayer2;
	private Node2D _nodeLayer3;
	private Node2D _nodeLayer4;
	private Node2D _nodeLayer5;

	public string EntityAlignment { get; set; } = null;
	public string CoreType { get; set; } = null;
	
	// List of upgrade options that is chosen from - manually by player or automatically by player or automatically by non-player
	// Only is regenerated when option is chosen
	public List<Dictionary<string, object>> UpgradeOptions { get; set; } = new List<Dictionary<string, object>>();

	public Dictionary<string, bool> UnlockedAlignments { get; set; } = new Dictionary<string, bool>
	{
		{ "player", false },
		{ "friendly", false },
		{ "neutral", false },
		{ "enemy", false },
		{ "boss", false }
	};

	public Dictionary<string, bool> UnlockedCategories { get; set; } = new Dictionary<string, bool>
	{
		{ "activation", false },
		{ "upgrade", false },
		{ "money", false },
		{ "power", false },
		{ "progress", false },
		{ "spawn", false },
		{ "life", false },
		{ "health", false },
		{ "evasion", false },
		{ "movement", false },
		{ "damage", false },
		{ "critical", false }
	};

	public Dictionary<string, Dictionary<string, object>> Attributes { get; set; } = new Dictionary<string, Dictionary<string, object>>();
	
	// Chances of events which consist of combinations of triggers and effects
	// Starts out with only a few necessary events
	// Populated as game progresses by choosing upgrades
	public Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>> Chances { get; set; } = new Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>>();

	public override void _Ready()
	{
		// Initialize attributes
		InitializeAttributes();
		
		// Get layer nodes
		_nodeLayer0 = GetNode<Node2D>("layer0");
		_nodeLayer1 = GetNode<Node2D>("layer1");
		_nodeLayer2 = GetNode<Node2D>("layer2");
		_nodeLayer3 = GetNode<Node2D>("layer3");
		_nodeLayer4 = GetNode<Node2D>("layer4");
		_nodeLayer5 = GetNode<Node2D>("layer5");

		// Connect area input event signal
		var area = GetNode<Area2D>("area");
		area.InputEvent += OnAreaInputEvent;

		// Create core
		Node2D nodeCore = null;
		switch (CoreType)
		{
			case "basic":
				nodeCore = Global.SceneCoreBasic.Instantiate<Node2D>();
				break;
			case "manual":
				nodeCore = Global.SceneCoreManual.Instantiate<Node2D>();
				break;
			case "auto":
				nodeCore = Global.SceneCoreAuto.Instantiate<Node2D>();
				break;
		}

		// Set core alignment color
		var nodeCoreAlignment = nodeCore.GetNode("alignment");
		// Handle different node types
		if (nodeCoreAlignment is Polygon2D polygon)
		{
			polygon.Modulate = Global.ColorsAlignment[EntityAlignment];
		}
		else if (nodeCoreAlignment is ColorRect colorRect)
		{
			colorRect.Modulate = Global.ColorsAlignment[EntityAlignment];
		}
		AddChild(nodeCore);

		// Create attribute shapes
		foreach (var attribute in Attributes)
		{
			if (Convert.ToInt32(attribute.Value["value"]) > 0)
			{
				UpdateOrCreateShapeAttribute(attribute.Key);
			}
		}

		//GD.Print("ENTITY CHANCES:");
		//GD.Print(Chances);

		// Create event shapes
		foreach (var triggerPair in Chances)
		{
			var trigger = triggerPair.Key;
			var effectAlignmentDict = triggerPair.Value;
			
			foreach (var effectAlignmentPair in effectAlignmentDict)
			{
				var effectAlignment = effectAlignmentPair.Key;
				var effectCategoryDict = effectAlignmentPair.Value;
				
				foreach (var effectCategoryPair in effectCategoryDict)
				{
					var effectCategory = effectCategoryPair.Key;
					var effectActionDict = effectCategoryPair.Value;
					
					foreach (var effectActionPair in effectActionDict)
					{
						var effectAction = effectActionPair.Key;
						UpdateOrCreateShapeEvent(trigger, effectAlignment, effectCategory, effectAction);
					}
				}
			}
		}

		// Populate initial upgrade options
		Global.Instance.GenerateUpgradeOptions(this);
	}

	private void InitializeAttributes()
	{
		string[] attributeKeys = { "upgrade", "money", "power", "progress", "life", "health", 
								 "evasion", "movement", "damage", "critical" };
								 
		foreach (var key in attributeKeys)
		{
			Attributes[key] = new Dictionary<string, object>
			{
				{ "value", 0 },
				{ "node", null }
			};
		}
	}

	public void Activate()
	{
		var nodeCore = GetNode<Node2D>("core");
		
		// Check if the core has the activator nodes before trying to animate them
		if (nodeCore.HasNode("activator_left") && nodeCore.HasNode("activator_right"))
		{
			var nodeActivatorLeft = nodeCore.GetNode<Polygon2D>("activator_left");
			var nodeActivatorRight = nodeCore.GetNode<Polygon2D>("activator_right");
			
			var tween = CreateTween();
			tween.SetParallel(true);
			tween.TweenProperty(nodeActivatorLeft, "position:x", 5, 0.0f);
			tween.TweenProperty(nodeActivatorRight, "position:x", -5, 0.0f);
			tween.SetParallel(false);
			tween.TweenProperty(nodeActivatorLeft, "position:x", 0, 0.125f);
			tween.SetParallel(true);
			tween.TweenProperty(nodeActivatorRight, "position:x", 0, 0.125f);
		}
	}

	public void UpdateOrCreateShapeAttribute(string attribute)
	{
		var nodeShapeAttribute = (Node2D)Attributes[attribute]["node"];
		var shapeSize = (int)Math.Ceiling(Convert.ToSingle(Attributes[attribute]["value"]) * 0.05);

		// Update
		if (nodeShapeAttribute != null)
		{
			var nodeShape = nodeShapeAttribute.GetNode<Polygon2D>("shape");
			var tween = CreateTween();
			tween.TweenProperty(nodeShape, "scale:x", shapeSize, 0.1f);
			tween.TweenProperty(nodeShapeAttribute, "rotation", nodeShapeAttribute.Rotation + 0.1f, 0.1f);
		}
		// Create
		else
		{
			nodeShapeAttribute = Global.SceneShapeAttribute.Instantiate<Node2D>();
			var nodeShape = nodeShapeAttribute.GetNode<Polygon2D>("shape");
			var shapeRotation = Global.Instance.Rng.RandiRange(0, 8) * Mathf.Pi / 3;
			nodeShapeAttribute.Rotation = shapeRotation;
			nodeShape.Scale = new Vector2(shapeSize, 1);
			var shapeColor = Global.ColorsCategory[attribute];
			nodeShape.Color = shapeColor;
			nodeShapeAttribute.AddToGroup("shapes_attributes");
			_nodeLayer0.AddChild(nodeShapeAttribute);
			Attributes[attribute]["node"] = nodeShapeAttribute;
		}
	}

	public void UpdateOrCreateShapeEvent(Godot.Collections.Array trigger, string effectAlignment, string effectCategory, string effectAction)
	{
		var nodeShapeEvent = (Node2D)Chances[trigger][effectAlignment][effectCategory][effectAction]["node"];
		var value = Convert.ToSingle(Chances[trigger][effectAlignment][effectCategory][effectAction]["value"]);
		var level = (int)(value - 0.01f); // Subtract 1% so that 100% is still level 0
		var chance = value - level;
		var shapeSize = new Vector2(1 + level, 1 + chance * 5);

		// Update
		if (nodeShapeEvent != null)
		{
			var nodeShapeTrigger = nodeShapeEvent.GetNode<Node2D>("trigger");
			var nodeShapeEffect = nodeShapeEvent.GetNode<Node2D>("effect");
			var nodeShapeEffectAlignment = nodeShapeEffect.GetNode<Polygon2D>("shape_effect_alignment");
			var nodeShapeEffectAction = nodeShapeEffect.GetNode<Polygon2D>("shape_effect_action");
			
			var tween = CreateTween();
			tween.TweenProperty(nodeShapeEffectAction, "scale", shapeSize, 0.1f);
			
			// Move trigger shape to outside if trigger alignment is not the same as entity alignment
			if (trigger[0].AsString() != EntityAlignment)
			{
				tween.TweenProperty(nodeShapeTrigger, "position:x", nodeShapeEffect.Position.X + shapeSize.X * 8 + 12, 0.1f);
			}
			
			// Move effect shape to outside if effect alignment is not the same as entity alignment
			if (effectAlignment != EntityAlignment)
			{
				tween.TweenProperty(nodeShapeEffectAlignment, "position:x", shapeSize.X * -8, 0.1f);
			}
		}
		// Create
		else
		{
			nodeShapeEvent = Global.SceneShapeEvent.Instantiate<Node2D>();
			var nodeShapeTrigger = nodeShapeEvent.GetNode<Node2D>("trigger");
			var nodeShapeTriggerAlignment = nodeShapeTrigger.GetNode<Polygon2D>("shape_trigger_alignment");
			var nodeShapeTriggerAction = nodeShapeTrigger.GetNode<Polygon2D>("shape_trigger_action");
			var nodeShapeEffect = nodeShapeEvent.GetNode<Node2D>("effect");
			var nodeShapeEffectAlignment = nodeShapeEffect.GetNode<Polygon2D>("shape_effect_alignment");
			var nodeShapeEffectAction = nodeShapeEffect.GetNode<Polygon2D>("shape_effect_action");
			
			var colorTriggerAlignment = Global.ColorsAlignment[trigger[0].AsString()];
			var colorTriggerAction = Global.ColorsCategory[trigger[1].AsString()];
			var colorEffectAlignment = Global.ColorsAlignment[effectAlignment];
			var colorEffectAction = Global.ColorsCategory[effectCategory];
			
			nodeShapeEvent.Rotation = (float)effectAction.Length / 8 * Mathf.Pi;
			nodeShapeEffectAction.Scale = shapeSize;
			nodeShapeTriggerAlignment.Color = colorTriggerAlignment;
			nodeShapeTriggerAction.Color = colorTriggerAction;
			nodeShapeEffectAlignment.Color = colorEffectAlignment;
			nodeShapeEffectAction.Color = colorEffectAction;

			nodeShapeEvent.AddToGroup("shapes_events");
			int layer;
			
			if (effectCategory == "activation" || effectCategory == "upgrade")
			{
				layer = 1;
				nodeShapeEffect.Position = new Vector2(20 + layer * 5, nodeShapeEffect.Position.Y);
				_nodeLayer1.AddChild(nodeShapeEvent);
			}
			else if (effectCategory == "money" || effectCategory == "power" || effectCategory == "progress")
			{
				layer = 2;
				nodeShapeEffect.Position = new Vector2(20 + layer * 5, nodeShapeEffect.Position.Y);
				_nodeLayer2.AddChild(nodeShapeEvent);
			}
			else if (effectCategory == "life" || effectCategory == "health")
			{
				layer = 3;
				nodeShapeEffect.Position = new Vector2(20 + layer * 5, nodeShapeEffect.Position.Y);
				_nodeLayer3.AddChild(nodeShapeEvent);
			}
			else if (effectCategory == "evasion" || effectCategory == "movement")
			{
				layer = 4;
				nodeShapeEffect.Position = new Vector2(20 + layer * 5, nodeShapeEffect.Position.Y);
				_nodeLayer4.AddChild(nodeShapeEvent);
			}
			else if (effectCategory == "damage" || effectCategory == "critical" || effectCategory == "spawn")
			{
				layer = 5;
				nodeShapeEffect.Position = new Vector2(20 + layer * 5, nodeShapeEffect.Position.Y);
				_nodeLayer5.AddChild(nodeShapeEvent);
			}

			// Move trigger shape to outside if trigger alignment is not the same as entity alignment
			if (trigger[0].AsString() == EntityAlignment)
			{
				nodeShapeTrigger.Position = new Vector2(nodeShapeEffect.Position.X - 12, nodeShapeTrigger.Position.Y);
			}
			else
			{
				nodeShapeTrigger.Position = new Vector2(nodeShapeEffect.Position.X + shapeSize.X * 8 + 12, nodeShapeTrigger.Position.Y);
				nodeShapeTrigger.Rotation = Mathf.Pi;
			}
			
			// Move effect shape to outside if effect alignment is not the same as entity alignment
			if (effectAlignment != EntityAlignment)
			{
				nodeShapeEffect.Rotation = Mathf.Pi;
				nodeShapeEffectAction.Rotation = -Mathf.Pi;
				nodeShapeEffectAlignment.Position = new Vector2(shapeSize.X * -8, nodeShapeEffectAlignment.Position.Y);
			}

			Chances[trigger][effectAlignment][effectCategory][effectAction]["node"] = nodeShapeEvent;
		}
	}

	private void OnAreaInputEvent(Node viewport, InputEvent @event, long shapeIdx)
	{
		// Check if the event is a mouse button press
		if (@event is InputEventMouseButton mouseEvent && 
			mouseEvent.ButtonIndex == MouseButton.Left && 
			mouseEvent.Pressed)
		{
			GD.Print("CLICKED ENTITY: EVENT " + @event);
			
			if (Global.Instance.SelectedEntity == this)
			{
				GD.Print("    DESELECTED ENTITY: " + Global.Instance.SelectedEntity);
				Global.Instance.SelectedEntity = null;
				
				// Hide upgrade selection menu when applicable
				if (EntityAlignment == "player" && Global.Instance.UpgradeSelectionOpen == true)
				{
					Global.Instance.HideUpgradeSelection(this);
				}
			}
			else
			{
				GD.Print("    SELECTED ENTITY: " + this);
				Global.Instance.SelectedEntity = this;
				
				// Show upgrade selection menu when applicable
				if (EntityAlignment == "player" && Global.Instance.UpgradeSelectionOpen == false && 
					Convert.ToInt32(Attributes["upgrade"]["value"]) > 0)
				{
					Global.Instance.ShowUpgradeSelection(this);
				}
			}
		}
	}
} 
