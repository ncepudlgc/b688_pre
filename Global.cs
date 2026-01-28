using Godot;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

public partial class Global : Node
{
	public static Global Instance { get; private set; }
	
	private Node2D _nodeMain;
	
	// Preloaded scenes
	public static PackedScene SceneEntity { get; private set; }
	public static PackedScene SceneShapeAttribute { get; private set; }
	public static PackedScene SceneShapeEvent { get; private set; }
	public static PackedScene SceneCoreBasic { get; private set; }
	public static PackedScene SceneCoreManual { get; private set; }
	public static PackedScene SceneCoreAuto { get; private set; }
	public static PackedScene SceneTriggerLine { get; private set; }
	
	public static PackedScene SceneUpgradeOptionUnlock { get; private set; }
	public static PackedScene SceneUpgradeOptionAttribute { get; private set; }
	public static PackedScene SceneUpgradeOptionChance { get; private set; }
	
	public bool UpgradeSelectionOpen { get; set; } = false;
	public Entity SelectedEntity { get; set; }
	
	public Dictionary<string, List<Entity>> EntityNodes { get; private set; } = new Dictionary<string, List<Entity>>
	{
		{ "all", new List<Entity>() },
		{ "player", new List<Entity>() },
		{ "friendly", new List<Entity>() },
		{ "neutral", new List<Entity>() },
		{ "enemy", new List<Entity>() },
		{ "boss", new List<Entity>() }
	};
	
	public RandomNumberGenerator Rng = new RandomNumberGenerator();
	
	// Projectiles and NPCs
	public List<Projectile> Projectiles { get; private set; } = new List<Projectile>();
	public List<NPC> NPCs { get; private set; } = new List<NPC>();
	
	// Player hit counter
	public int PlayerHitCount { get; private set; } = 0;
	private Label hitCounterLabel;
	
	// Current level information
	public int CurrentLevel { get; private set; } = 0;
	
	// Level data structure
	public class LevelData
	{
		public List<EntityData> Entities { get; set; }
	}
	
	public class EntityData
	{
		public string Alignment { get; set; }
		public string CoreType { get; set; }
		public List<float[]> Positions { get; set; }
		public List<ChanceData> Chances { get; set; }
	}
	
	public class ChanceData
	{
		public List<string> Trigger { get; set; }
		public Dictionary<string, object> Effects { get; set; }
	}
	
	public static Dictionary<string, Color> ColorsAlignment { get; private set; } = new Dictionary<string, Color>
	{
		{ "player", new Color(0.375f, 1f, 0f) },
		{ "friendly", new Color(0.6f, 1f, 0f) },
		{ "neutral", new Color(1f, 0.75f, 0.25f) },
		{ "enemy", new Color(1f, 0f, 0f) },
		{ "boss", new Color(1f, 0f, 0f) }
	};
	
	public static Dictionary<string, Color> ColorsCategory { get; private set; } = new Dictionary<string, Color>
	{
		{ "activation", new Color(0.75f, 0.75f, 0.75f) },
		{ "upgrade", new Color(0.25f, 0.25f, 0.25f) },
		{ "money", new Color(0f, 0.75f, 0.5f) },
		{ "power", new Color(0f, 1f, 0.75f) },
		{ "progress", new Color(0.125f, 0.5f, 1f) },
		{ "spawn", new Color(0f, 0f, 0f) },
		{ "life", new Color(1f, 0f, 0.5f) },
		{ "health", new Color(1f, 0f, 0f) },
		{ "evasion", new Color(0.5f, 0.5f, 1f) },
		{ "movement", new Color(1f, 0.75f, 0.25f) },
		{ "damage", new Color(1f, 0.375f, 0f) },
		{ "critical", new Color(1f, 0.375f, 0.5f) },
		{ "entity", new Color(0.5f, 0.5f, 0.5f) }
	};
	
	// Possible entity alignments
	public static string[] Alignments { get; private set; } = new string[]
	{
		"player",
		"friendly",
		"neutral",
		"enemy",
		"boss"
	};
	
	// Possible effect actions grouped by category
	public static Dictionary<string, string[]> EffectActions { get; private set; } = new Dictionary<string, string[]>
	{
		{ "activation", new[] { "activate", "disable" } },
		{ "upgrade", new[] { "gain_upgrade_choice", "lose_upgrade_choice", "gain_free_upgrade", "gain_random_upgrade" } },
		{ "money", new[] { "increase_money", "decrease_money", "multiply_money", "divide_money" } },
		{ "power", new[] { "increase_power", "decrease_power", "multiply_power", "divide_power" } },
		{ "progress", new[] { "increase_progress", "decrease_progress", "multiply_progress", "divide_progress" } },
		{ "spawn", new[] { "clone_entity", "spawn_friend", "spawn_neutral", "spawn_enemy", "spawn_boss" } },
		{ "life", new[] { "gain_life", "lose_life" } },
		{ "health", new[] { "increase_health", "decrease_health", "multiply_health", "divide_health" } },
		{ "evasion", new[] { "increase_evasion", "decrease_evasion", "multiply_evasion", "divide_evasion" } },
		{ "movement", new[] { "increase_movement", "decrease_movement", "multiply_movement", "divide_movement", "move", "push", "pull" } },
		{ "damage", new[] { "increase_damage", "decrease_damage", "multiply_damage", "divide_damage", "stun", "attack", "kill" } },
		{ "critical", new[] { "increase_critical", "decrease_critical", "multiply_critical", "divide_critical" } }
	};
	
	// Possible touch triggers
	// Triggers are normally generated but touch triggers can't be generated because touch can't be an action (only a trigger)
	public static List<Godot.Collections.Array> TriggersTouches { get; private set; } = new List<Godot.Collections.Array>
	{
		new Godot.Collections.Array { "player", "entity", "touch" },
		new Godot.Collections.Array { "friendly", "entity", "touch" },
		new Godot.Collections.Array { "neutral", "entity", "touch" },
		new Godot.Collections.Array { "enemy", "entity", "touch" },
		new Godot.Collections.Array { "boss", "entity", "touch" }
	};
	
	public override void _Ready()
	{
		Instance = this;
		_nodeMain = GetNode<Node2D>("/root/main");
		
		// Initialize RNG
		Rng.Randomize();
		
		// Load scene resources
		SceneEntity = GD.Load<PackedScene>("res://entity.tscn");
		SceneShapeAttribute = GD.Load<PackedScene>("res://shape_attribute.tscn");
		SceneShapeEvent = GD.Load<PackedScene>("res://shape_event.tscn");
		SceneCoreBasic = GD.Load<PackedScene>("res://core_basic.tscn");
		SceneCoreManual = GD.Load<PackedScene>("res://core_manual.tscn");
		SceneCoreAuto = GD.Load<PackedScene>("res://core_auto.tscn");
		SceneTriggerLine = GD.Load<PackedScene>("res://trigger_line.tscn");
		
		SceneUpgradeOptionUnlock = GD.Load<PackedScene>("res://upgrade_option_unlock.tscn");
		SceneUpgradeOptionAttribute = GD.Load<PackedScene>("res://upgrade_option_attribute.tscn");
		SceneUpgradeOptionChance = GD.Load<PackedScene>("res://upgrade_option_chance.tscn");
		
		// Create hit counter label
		hitCounterLabel = new Label();
		hitCounterLabel.Text = "Hits: 0";
		hitCounterLabel.Position = new Vector2(10, 10);
		hitCounterLabel.AddThemeColorOverride("font_color", Colors.White);
		_nodeMain.GetNode<Node2D>("UI").AddChild(hitCounterLabel);
		
		// Load level
		LoadLevel(4);
	}
	
	public override void _Process(double delta)
	{
		// Update projectiles and check collisions
		UpdateProjectiles();
		CheckProjectileCollisions();
	}
	
	private void UpdateProjectiles()
	{
		// Remove destroyed projectiles
		Projectiles.RemoveAll(p => !IsInstanceValid(p));
	}
	
	private void CheckProjectileCollisions()
	{
		var projectilesToRemove = new List<Projectile>();
		
		foreach (var projectile in Projectiles)
		{
			if (!IsInstanceValid(projectile))
			{
				projectilesToRemove.Add(projectile);
				continue;
			}
			
			// Check collision with player
			if (EntityNodes.ContainsKey("player"))
			{
				foreach (var player in EntityNodes["player"])
				{
					if (IsInstanceValid(player) && projectile.Owner != player)
					{
						var distance = projectile.Position.DistanceTo(player.Position);
						if (distance < 20.0f) // Collision radius
						{
							// Player hit by projectile
							PlayerHitCount++;
							hitCounterLabel.Text = $"Hits: {PlayerHitCount}";
							projectilesToRemove.Add(projectile);
							break;
						}
					}
				}
			}
			
			// Check collision with NPCs
			foreach (var npc in NPCs)
			{
				if (IsInstanceValid(npc) && projectile.Owner != npc)
				{
					var distance = projectile.Position.DistanceTo(npc.Position);
					if (distance < 20.0f) // Collision radius
					{
						// NPC hit by projectile
						npc.OnHitByProjectile();
						projectilesToRemove.Add(projectile);
						break;
					}
				}
			}
		}
		
		// Remove projectiles that hit something
		foreach (var projectile in projectilesToRemove)
		{
			if (IsInstanceValid(projectile))
			{
				projectile.QueueFree();
			}
			Projectiles.Remove(projectile);
		}
	}
	
	public void SpawnProjectile(Vector2 position, Vector2 direction, Node2D owner)
	{
		var projectile = Projectile.Create(position, direction, owner);
		_nodeMain.AddChild(projectile);
		Projectiles.Add(projectile);
	}
	
	public void LoadLevel(int levelNumber)
	{
		CurrentLevel = levelNumber;
		
		// Clear existing entities
		ClearEntities();
		
		// Load level data from JSON file
		var levelPath = $"res://levels/{levelNumber}.json";
		
		try
		{
			// Check if file exists before trying to open it
			if (!FileAccess.FileExists(levelPath))
			{
				GD.PushError($"Level file does not exist: {levelPath}");
				return;
			}
			
			// Using FileAccess.Open with a using statement ensures proper resource disposal
			using var levelFile = FileAccess.Open(levelPath, FileAccess.ModeFlags.Read);
			
			if (levelFile == null)
			{
				GD.PushError($"Failed to load level data from {levelPath}. Error: {FileAccess.GetOpenError()}");
				return;
			}
			
			var jsonContent = levelFile.GetAsText();
			
			if (string.IsNullOrEmpty(jsonContent))
			{
				GD.PushError($"Level file is empty: {levelPath}");
				return;
			}
			
			// Parse level data directly from the JSON content
			var levelData = JsonSerializer.Deserialize<LevelData>(jsonContent);
			
			if (levelData?.Entities == null || levelData.Entities.Count == 0)
			{
				GD.PushError($"Level {levelNumber} has no entities defined");
				return;
			}
			
			int entityCount = 0;
			
			// Pre-process chances once per entity type to avoid redundant conversion
			var processedChances = new Dictionary<EntityData, Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>>>();
			
			// Spawn entities based on level data
			foreach (var entityData in levelData.Entities)
			{
				// Skip invalid entity data
				if (entityData == null || string.IsNullOrEmpty(entityData.Alignment) || 
					string.IsNullOrEmpty(entityData.CoreType) || entityData.Positions == null || 
					entityData.Positions.Count == 0)
				{
					GD.PushError("Skipping invalid entity data - missing required fields");
					continue;
				}
				
				// Validate alignment
				if (!Alignments.Contains(entityData.Alignment))
				{
					GD.PushError($"Invalid entity alignment: '{entityData.Alignment}' is not a valid alignment");
					continue;
				}
				
				// Validate core type (basic, manual, auto)
				if (entityData.CoreType != "basic" && entityData.CoreType != "manual" && entityData.CoreType != "auto")
				{
					GD.PushError($"Invalid entity core type: '{entityData.CoreType}' is not a valid core type (must be 'basic', 'manual', or 'auto')");
					continue;
				}
				
				// Convert chances only once per entity type
				if (!processedChances.ContainsKey(entityData))
				{
					// Skip if no chances defined
					if (entityData.Chances == null || entityData.Chances.Count == 0)
					{
						processedChances[entityData] = new Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>>();
					}
					else
					{
						processedChances[entityData] = ConvertChancesFromJson(entityData.Chances);
					}
				}
				
				// Spawn entity at each specified position
				foreach (var posArray in entityData.Positions)
				{
					// Skip invalid position data
					if (posArray == null || posArray.Length < 2)
					{
						GD.PushError("Skipping invalid position data - must have at least 2 values for X and Y");
						continue;
					}
					
					// Validate position values
					if (float.IsNaN(posArray[0]) || float.IsInfinity(posArray[0]) || 
						float.IsNaN(posArray[1]) || float.IsInfinity(posArray[1]))
					{
						GD.PushError($"Skipping invalid position data - contains NaN or infinity: [{posArray[0]}, {posArray[1]}]");
						continue;
					}
					
					// Convert array to Vector2
					var position = new Vector2(posArray[0], posArray[1]);
					
					// Create a deep copy of the chances dictionary for each entity
					var entityChances = DeepCopyChances(processedChances[entityData]);
					
					// Spawn entity at the specified position
					SpawnEntity(entityData.Alignment, entityData.CoreType, entityChances, position);
					entityCount++;
				}
			}
			
			GD.Print($"LOADED LEVEL {levelNumber} WITH {entityCount} ENTITIES");
			
			// Spawn NPCs in each room (one NPC per level for now)
			SpawnNPCs();
		}
		catch (System.Text.Json.JsonException ex)
		{
			GD.PushError($"ERROR PARSING LEVEL DATA: {ex.Message}");
		}
		catch (Exception e)
		{
			GD.PushError($"ERROR LOADING LEVEL DATA: {e.Message}\n{e.StackTrace}");
		}
	}
	
	private void SpawnNPCs()
	{
		// Spawn NPCs on each level
		// For simplicity, spawn 1-3 NPCs per level at random positions
		var npcCount = Rng.RandiRange(1, 3);
		var viewport = GetViewport();
		if (viewport != null)
		{
			var viewportRect = viewport.GetVisibleRect();
			for (int i = 0; i < npcCount; i++)
			{
				var npc = new NPC();
				npc.SpriteIndex = (i % 3) + 1; // Cycle through npc_1, npc_2, npc_3
				npc.Position = new Vector2(
					Rng.RandfRange(100, viewportRect.Size.X - 100),
					Rng.RandfRange(100, viewportRect.Size.Y - 100)
				);
				_nodeMain.AddChild(npc);
				NPCs.Add(npc);
			}
		}
	}
	
	// Helper method to create a deep copy of the chances dictionary
	private Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>> DeepCopyChances(Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>> original)
	{
		var copy = new Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>>();
		
		foreach (var triggerPair in original)
		{
			// Copy the trigger array
			var triggerCopy = new Godot.Collections.Array();
			foreach (var item in triggerPair.Key)
			{
				triggerCopy.Add(item);
			}
			
			copy[triggerCopy] = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>();
			
			// Copy the nested dictionaries
			foreach (var effectAlignmentPair in triggerPair.Value)
			{
				copy[triggerCopy][effectAlignmentPair.Key] = new Dictionary<string, Dictionary<string, Dictionary<string, object>>>();
				
				foreach (var effectCategoryPair in effectAlignmentPair.Value)
				{
					copy[triggerCopy][effectAlignmentPair.Key][effectCategoryPair.Key] = new Dictionary<string, Dictionary<string, object>>();
					
					foreach (var effectActionPair in effectCategoryPair.Value)
					{
						copy[triggerCopy][effectAlignmentPair.Key][effectCategoryPair.Key][effectActionPair.Key] = new Dictionary<string, object>
						{
							{ "node", null },
							{ "is_animating", false },
							{ "value", effectActionPair.Value["value"] }
						};
					}
				}
			}
		}
		
		return copy;
	}
	
	// Creates the chances dictionary structure from JSON data
	private Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>> ConvertChancesFromJson(List<ChanceData> jsonChances)
	{
		var result = new Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>>();
		
		foreach (var chanceData in jsonChances)
		{
			// Validate trigger data
			if (chanceData.Trigger == null || chanceData.Trigger.Count != 3)
			{
				GD.PushError($"Invalid trigger format: Expected 3 parts but got {chanceData.Trigger?.Count ?? 0}");
				continue;
			}
			
			// Validate trigger parts
			var triggerAlignment = chanceData.Trigger[0];
			var triggerCategory = chanceData.Trigger[1];
			var triggerAction = chanceData.Trigger[2];
			
			// Validate alignment
			if (!Alignments.Contains(triggerAlignment))
			{
				GD.PushError($"Invalid trigger alignment: '{triggerAlignment}' is not a valid alignment");
				continue;
			}
			
			// Special case for touch triggers which use "entity" category
			if (triggerCategory == "entity" && triggerAction == "touch")
			{
				// Valid touch trigger, continue processing
			}
			else
			{
				// Validate category
				if (!EffectActions.ContainsKey(triggerCategory))
				{
					GD.PushError($"Invalid trigger category: '{triggerCategory}' is not a valid category");
					continue;
				}
				
				// Validate action (belongs to its category)
				if (!EffectActions[triggerCategory].Contains(triggerAction))
				{
					GD.PushError($"Invalid trigger action: '{triggerAction}' is not a valid action for category '{triggerCategory}'");
					continue;
				}
			}
			
			// Convert trigger from string list to Godot.Collections.Array
			var triggerArray = new Godot.Collections.Array();
			foreach (var part in chanceData.Trigger)
			{
				triggerArray.Add(part);
			}
			
			// Create structure for this trigger
			result[triggerArray] = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>();
			
			// Process the Effects dictionary
			foreach (var effectAlignmentPair in chanceData.Effects)
			{
				var effectAlignment = effectAlignmentPair.Key;
				
				// Validate effect alignment
				if (!Alignments.Contains(effectAlignment))
				{
					GD.PushError($"Invalid effect alignment: '{effectAlignment}' is not a valid alignment");
					continue;
				}
				
				result[triggerArray][effectAlignment] = new Dictionary<string, Dictionary<string, Dictionary<string, object>>>();
				
				// Use pattern matching to make code more robust
				if (effectAlignmentPair.Value is JsonElement alignmentElement && alignmentElement.ValueKind == JsonValueKind.Object)
				{
					foreach (var effectCategoryProperty in alignmentElement.EnumerateObject())
					{
						var effectCategory = effectCategoryProperty.Name;
						
						// Validate effect category
						if (!EffectActions.ContainsKey(effectCategory))
						{
							GD.PushError($"Invalid effect category: '{effectCategory}' is not a valid category");
							continue;
						}
						
						
						result[triggerArray][effectAlignment][effectCategory] = new Dictionary<string, Dictionary<string, object>>();
						
						// Process each effect action in the effect category
						if (effectCategoryProperty.Value.ValueKind == JsonValueKind.Object)
						{
							foreach (var effectActionProperty in effectCategoryProperty.Value.EnumerateObject())
							{
								var effectAction = effectActionProperty.Name;
								
								// Validate effect action (belongs to its category)
								if (!EffectActions[effectCategory].Contains(effectAction))
								{
									GD.PushError($"Invalid effect action: '{effectAction}' is not a valid action for category '{effectCategory}'");
									continue;
								}
								
								result[triggerArray][effectAlignment][effectCategory][effectAction] = new Dictionary<string, object>
								{
									// Initialize with default values for runtime properties
									{ "node", null },
									{ "is_animating", false },
									// Default value if not specified
									{ "value", 0.0f }
								};
								
								// Extract value property if it exists
								if (effectActionProperty.Value.TryGetProperty("value", out JsonElement valueElement))
								{
									// Chance value should always be a number but will default to 0 if not
									result[triggerArray][effectAlignment][effectCategory][effectAction]["value"] = valueElement.ValueKind == JsonValueKind.Number ? valueElement.GetSingle() : 0.0f;
								}
							}
						}
					}
				}
				else
				{
					GD.Print($"Warning: Expected JsonElement object for effect alignment '{effectAlignment}' but got {effectAlignmentPair.Value?.GetType().Name ?? "null"}");
				}
			}
		}
		
		return result;
	}
	
	private void ClearEntities()
	{
		// Clear existing entities
		foreach (var entity in EntityNodes["all"])
		{
			entity.QueueFree();
		}
		
		// Reset entity lists
		foreach (var key in EntityNodes.Keys.ToList())
		{
			EntityNodes[key].Clear();
		}
		
		// Clear all projectiles when level switches
		foreach (var projectile in Projectiles)
		{
			if (IsInstanceValid(projectile))
			{
				projectile.QueueFree();
			}
		}
		Projectiles.Clear();
		
		// Clear all NPCs
		foreach (var npc in NPCs)
		{
			if (IsInstanceValid(npc))
			{
				npc.QueueFree();
			}
		}
		NPCs.Clear();
		
		SelectedEntity = null;
	}
	
	// Modified to accept a specific position
	public void SpawnEntity(string alignment, string coreType, Dictionary<Godot.Collections.Array, Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>> chances, Vector2 position)
	{
		// Create entity
		var nodeEntity = SceneEntity.Instantiate<Entity>();
		nodeEntity.AddToGroup("entity");
		nodeEntity.AddToGroup(alignment);
		nodeEntity.EntityAlignment = alignment;
		nodeEntity.CoreType = coreType;
		
		// Assign the chances dictionary (a separate dictionary for each entity)
		nodeEntity.Chances = chances;
		
		// Place at specified position
		nodeEntity.Position = position;
		_nodeMain.AddChild(nodeEntity);
		
		// Update entity groups dict
		EntityNodes["all"].Add(nodeEntity);
		EntityNodes[alignment].Add(nodeEntity);
		
		// TEMP
		if (alignment == "player")
		{
			SelectedEntity = nodeEntity;
		}
		
		GD.Print("SPAWNED ENTITY: " + alignment + " AT POSITION " + nodeEntity.Position);
	}
	
	public void EntityActivate(List<Entity> entities)
	{
		foreach (var entity in entities)
		{
			entity.Activate();
		}
	}
	
	public async void UpgradeGainChoice(List<Entity> entities, int amount)
	{
		foreach (var entity in entities)
		{
			entity.Attributes["upgrade"]["value"] = Math.Min(1000, Convert.ToInt32(entity.Attributes["upgrade"]["value"]) + amount);
			entity.UpdateOrCreateShapeAttribute("upgrade");
			
			if (Convert.ToInt32(entity.Attributes["upgrade"]["value"]) > 0)
			{
				// If player entity and selected then show upgrade selection menu
				if (entity.EntityAlignment == "player")
				{
					if (entity == SelectedEntity && !UpgradeSelectionOpen)
					{
						ShowUpgradeSelection(entity);
					}
				}
				// If enemy entity then automatically choose after delay
				else
				{
					await ToSignal(GetTree().CreateTimer(1.0f), SceneTreeTimer.SignalName.Timeout);
					var chosenIndex = Rng.RandiRange(0, 2);
					UpgradeChoose(new List<Entity> { entity }, chosenIndex);
				}
			}
		}
	}
	
	public void UpgradeLoseChoice(List<Entity> entities, int amount)
	{
		foreach (var entity in entities)
		{
			entity.Attributes["upgrade"]["value"] = Math.Max(0, Convert.ToInt32(entity.Attributes["upgrade"]["value"]) - amount);
			entity.UpdateOrCreateShapeAttribute("upgrade");
			
			// Hide upgrade selection menu when applicable
			if (entity.EntityAlignment == "player" && entity == SelectedEntity && 
				UpgradeSelectionOpen && Convert.ToInt32(entity.Attributes["upgrade"]["value"]) == 0)
			{
				HideUpgradeSelection(entity);
			}
		}
	}
	
	public void AttributeAdd(List<Entity> entities, string attribute, int amount)
	{
		foreach (var entity in entities)
		{
			entity.Attributes[attribute]["value"] = Math.Max(0, Math.Min(1000, Convert.ToInt32(entity.Attributes[attribute]["value"]) + amount));
			entity.UpdateOrCreateShapeAttribute(attribute);
		}
	}
	
	public void AttributeMultiply(List<Entity> entities, string attribute, float amount)
	{
		foreach (var entity in entities)
		{
			entity.Attributes[attribute]["value"] = Math.Max(0, Math.Min(1000, (int)(Convert.ToInt32(entity.Attributes[attribute]["value"]) * amount)));
			entity.UpdateOrCreateShapeAttribute(attribute);
		}
	}
	
	public void CreateTriggerLine(Node2D sourceNode, Node2D targetNode)
	{
		var nodeTriggerLine = SceneTriggerLine.Instantiate<Node2D>();
		nodeTriggerLine.Set("source_node", sourceNode);
		nodeTriggerLine.Set("target_node", targetNode);
		nodeTriggerLine.Set("points", new Godot.Collections.Array { sourceNode.GlobalPosition, targetNode.GlobalPosition });
		_nodeMain.AddChild(nodeTriggerLine);
		//GD.Print($"TriggerLine: {sourceNode.GlobalPosition} to {targetNode.GlobalPosition}");
	}
	
	// Process all triggers
	public void ProcessTriggers(Godot.Collections.Array trigger, Node2D sourceNode)
	{
		//GD.Print($"TRIGGER: {trigger}");
		
		// Execute each effect action based on trigger - as if retroactively
		// Get entities that the effect applies to based on trigger alignment value
		var targetEntities = EntityNodes[trigger[0].AsString()];
		
		// Perform function for each effect action
		switch (trigger[1].AsString())
		{
			case "activation":
				switch (trigger[2].AsString())
				{
					case "activate":
						EntityActivate(targetEntities);
						break;
					case "disable":
						break;
				}
				break;
				
			case "upgrade":
				switch (trigger[2].AsString())
				{
					case "gain_upgrade_choice":
						UpgradeGainChoice(targetEntities, 1);
						break;
					case "lose_upgrade_choice":
						UpgradeLoseChoice(targetEntities, 1);
						break;
					case "gain_free_upgrade":
						break;
					case "gain_random_upgrade":
						var chosenIndex = Rng.RandiRange(0, 2);
						UpgradeChoose(targetEntities, chosenIndex);
						break;
				}
				break;
				
			case "money":
				switch (trigger[2].AsString())
				{
					case "increase_money":
						AttributeAdd(targetEntities, "money", 1);
						break;
					case "decrease_money":
						AttributeAdd(targetEntities, "money", -1);
						break;
					case "multiply_money":
						AttributeMultiply(targetEntities, "money", 1.1f);
						break;
					case "divide_money":
						AttributeMultiply(targetEntities, "money", 0.9f);
						break;
				}
				break;
				
			case "power":
				switch (trigger[2].AsString())
				{
					case "increase_power":
						AttributeAdd(targetEntities, "power", 1);
						break;
					case "decrease_power":
						AttributeAdd(targetEntities, "power", -1);
						break;
					case "multiply_power":
						AttributeMultiply(targetEntities, "power", 1.1f);
						break;
					case "divide_power":
						AttributeMultiply(targetEntities, "power", 0.9f);
						break;
				}
				break;
				
			case "progress":
				switch (trigger[2].AsString())
				{
					case "increase_progress":
						AttributeAdd(targetEntities, "progress", 1);
						break;
					case "decrease_progress":
						AttributeAdd(targetEntities, "progress", -1);
						break;
					case "multiply_progress":
						AttributeMultiply(targetEntities, "progress", 1.1f);
						break;
					case "divide_progress":
						AttributeMultiply(targetEntities, "progress", 0.9f);
						break;
				}
				break;
				
			case "spawn":
				switch (trigger[2].AsString())
				{
					case "clone_entity":
						break;
					case "spawn_friend":
						break;
					case "spawn_neutral":
						break;
					case "spawn_enemy":
						break;
					case "spawn_boss":
						break;
				}
				break;
				
			case "life":
				switch (trigger[2].AsString())
				{
					case "gain_life":
						break;
					case "lose_life":
						break;
				}
				break;
				
			case "health":
				switch (trigger[2].AsString())
				{
					case "increase_health":
						break;
					case "decrease_health":
						break;
					case "multiply_health":
						break;
					case "divide_health":
						break;
				}
				break;
				
			case "evasion":
				switch (trigger[2].AsString())
				{
					case "increase_evasion":
						break;
					case "decrease_evasion":
						break;
					case "multiply_evasion":
						break;
					case "divide_evasion":
						break;
				}
				break;
				
			case "movement":
				switch (trigger[2].AsString())
				{
					case "increase_movement":
						break;
					case "decrease_movement":
						break;
					case "multiply_movement":
						break;
					case "divide_movement":
						break;
					case "move":
						break;
					case "push":
						break;
					case "pull":
						break;
				}
				break;
				
			case "damage":
				switch (trigger[2].AsString())
				{
					case "increase_damage":
						break;
					case "decrease_damage":
						break;
					case "multiply_damage":
						break;
					case "divide_damage":
						break;
					case "stun":
						break;
					case "attack":
						break;
					case "kill":
						break;
				}
				break;
				
			case "critical":
				switch (trigger[2].AsString())
				{
					case "increase_critical":
						break;
					case "decrease_critical":
						break;
					case "multiply_critical":
						break;
					case "divide_critical":
						break;
				}
				break;
				
			case "entity":
				switch (trigger[2].AsString())
				{
					case "touch":
						// Touch is a trigger-only event, no direct action needed
						break;
				}
				break;
		}
		
		// Propagate triggers based on entity chances
		// First pass: collect all events that will animate
		var eventsToAnimate = new List<object[]>();
		foreach (var entity in EntityNodes["all"])
		{
			var triggerArray = new Godot.Collections.Array { trigger[0], trigger[1], trigger[2] };
			
			// Find if entity has this trigger in its chances
			bool hasTrigger = false;
			Godot.Collections.Array matchingTrigger = null;
			
			foreach (var t in entity.Chances.Keys)
			{
				if (t.Count == triggerArray.Count)
				{
					bool allMatch = true;
					for (int i = 0; i < t.Count; i++)
					{
						if (t[i].AsString() != triggerArray[i].AsString())
						{
							allMatch = false;
							break;
						}
					}
					
					if (allMatch)
					{
						hasTrigger = true;
						matchingTrigger = t;
						break;
					}
				}
			}
			
			if (hasTrigger)
			{
				foreach (var effectAlignmentPair in entity.Chances[matchingTrigger])
				{
					foreach (var effectCategoryPair in entity.Chances[matchingTrigger][effectAlignmentPair.Key])
					{
						foreach (var effectActionPair in entity.Chances[matchingTrigger][effectAlignmentPair.Key][effectCategoryPair.Key])
						{
							var eventValues = entity.Chances[matchingTrigger][effectAlignmentPair.Key][effectCategoryPair.Key][effectActionPair.Key];
							if (!(bool)eventValues["is_animating"])
							{
								eventValues["is_animating"] = true;
								var shouldTrigger = Convert.ToSingle(eventValues["value"]) > Rng.Randf();
								eventsToAnimate.Add(new object[] { entity, matchingTrigger, effectAlignmentPair.Key, effectCategoryPair.Key, effectActionPair.Key, eventValues, shouldTrigger });
								var nodeWithTrigger = (Node2D)eventValues["node"];
								var targetNode = nodeWithTrigger.GetNode<Node2D>("trigger");
								CreateTriggerLine(sourceNode, targetNode);
							}
						}
					}
				}
			}
		}
		
		// If we have action shapes to animate then create a single tween for all of them
		if (eventsToAnimate.Count > 0)
		{
			var tween = CreateTween();
			
			// Step 1: all trigger action shapes move (in parallel)
			tween.SetParallel(true);
			foreach (var effectData in eventsToAnimate)
			{
				var eventValues = (Dictionary<string, object>)effectData[5];
				var nodeShapeEvent = (Node2D)eventValues["node"];
				var nodeTrigger = nodeShapeEvent.GetNode<Node2D>("trigger");
				var nodeShapeTriggerAction = nodeTrigger.GetNode<Node2D>("shape_trigger_action");
				tween.TweenProperty(nodeShapeTriggerAction, "position:x", 8, 0.1f);
			}
			
			// Step 2: all trigger action shapes move back to original position (in parallel)
			tween.SetParallel(false);  // Switch to series to separate steps
			tween.TweenInterval(0.0f);
			tween.SetParallel(true);   // But keep parallel for all animations in this step
			foreach (var effectData in eventsToAnimate)
			{
				var eventValues = (Dictionary<string, object>)effectData[5];
				var nodeShapeEvent = (Node2D)eventValues["node"];
				var nodeTrigger = nodeShapeEvent.GetNode<Node2D>("trigger");
				var nodeShapeTriggerAction = nodeTrigger.GetNode<Node2D>("shape_trigger_action");
				tween.TweenProperty(nodeShapeTriggerAction, "position:x", 0, 0.1f);
			}
			
			// Step 3: for successful chance checks, animate the effect action shapes (in parallel within the step)
			tween.SetParallel(false);  // Switch to series to separate steps
			tween.TweenInterval(0.0f);
			tween.SetParallel(true);   // But keep parallel for all animations in this step
			foreach (var effectData in eventsToAnimate)
			{
				if ((bool)effectData[6])  // If shouldTrigger
				{
					var eventValues = (Dictionary<string, object>)effectData[5];
					var nodeShapeEvent = (Node2D)eventValues["node"];
					var nodeEffect = nodeShapeEvent.GetNode<Node2D>("effect");
					var nodeShapeEffectAction = nodeEffect.GetNode<Node2D>("shape_effect_action");
					tween.TweenProperty(nodeShapeEffectAction, "position:x", -4, 0.1f);
					tween.TweenProperty(nodeShapeEvent, "rotation", nodeShapeEvent.Rotation + 0.1f, 0.1f);
				}
			}
			
			// Step 4: for successful chance checks, move effect action shapes back to original position (in parallel)
			tween.SetParallel(false);  // Switch to series to separate steps
			tween.TweenInterval(0.0f);
			tween.SetParallel(true);   // But keep parallel for all animations in this step
			foreach (var effectData in eventsToAnimate)
			{
				if ((bool)effectData[6])  // If shouldTrigger
				{
					var eventValues = (Dictionary<string, object>)effectData[5];
					var nodeShapeEvent = (Node2D)eventValues["node"];
					var nodeEffect = nodeShapeEvent.GetNode<Node2D>("effect");
					var nodeShapeEffectAction = nodeEffect.GetNode<Node2D>("shape_effect_action");
					tween.TweenProperty(nodeShapeEffectAction, "position:x", 0, 0.1f);
				}
			}
			
			// Step 5: reset animation flags (in parallel)
			tween.SetParallel(false);  // Switch to series to separate steps
			tween.TweenInterval(0.0f);
			tween.SetParallel(true);   // But keep parallel for all animations in this step
			foreach (var effectData in eventsToAnimate)
			{
				var eventValues = (Dictionary<string, object>)effectData[5];
				tween.TweenCallback(Callable.From(() => ResetAnimationFlag(eventValues)));
			}
			
			// Step 6: trigger next events (in parallel)
			tween.SetParallel(false);  // Switch to series to separate steps
			tween.TweenInterval(0.0f);
			tween.SetParallel(true);   // But keep parallel for all animations in this step
			foreach (var effectData in eventsToAnimate)
			{
				var eventValues = (Dictionary<string, object>)effectData[5];
				var nodeShapeEvent = (Node2D)eventValues["node"];
				var shouldTrigger = (bool)effectData[6];
				if (shouldTrigger)
				{
					tween.TweenCallback(Callable.From(() => TriggerNextEvent((string)effectData[2], (string)effectData[3], (string)effectData[4], nodeShapeEvent)));
				}
			}
		}
	}
	
	// Dedicated method for resetting animation flags
	private void ResetAnimationFlag(Dictionary<string, object> eventValues)
	{
		eventValues["is_animating"] = false;
	}
	
	// Dedicated method for triggering the next event
	private void TriggerNextEvent(string triggerAlignment, string triggerCategory, string triggerAction, Node2D nodeShapeEvent)
	{
		ProcessTriggers(new Godot.Collections.Array { triggerAlignment, triggerCategory, triggerAction }, nodeShapeEvent.GetNode<Node2D>("effect"));
	}
	
	public void GenerateUpgradeOptions(Entity entity)
	{
		var lockedAlignments = new List<string>();
		var unlockedAlignments = new List<string>();
		
		foreach (var pair in entity.UnlockedAlignments)
		{
			if (!pair.Value)
			{
				lockedAlignments.Add(pair.Key);
			}
			else
			{
				unlockedAlignments.Add(pair.Key);
			}
		}
		
		var lockedCategories = new List<string>();
		var unlockedCategories = new List<string>();
		var unlockedAttributes = new List<string>();
		
		foreach (var pair in entity.UnlockedCategories)
		{
			if (!pair.Value)
			{
				lockedCategories.Add(pair.Key);
			}
			else
			{
				unlockedCategories.Add(pair.Key);
				if (pair.Key != "activation" && pair.Key != "spawn")
				{
					unlockedAttributes.Add(pair.Key);
				}
			}
		}
		
		// Create list of existing events which have alignment/category/target all unlocked
		var unlockedEventsExisting = new List<object[]>();
		
		foreach (var triggerPair in entity.Chances)
		{
			foreach (var effectAlignmentPair in entity.Chances[triggerPair.Key])
			{
				if (unlockedAlignments.Contains(effectAlignmentPair.Key))
				{
					foreach (var effectCategoryPair in entity.Chances[triggerPair.Key][effectAlignmentPair.Key])
					{
						if (unlockedCategories.Contains(effectCategoryPair.Key))
						{
							foreach (var effectActionKey in entity.Chances[triggerPair.Key][effectAlignmentPair.Key][effectCategoryPair.Key].Keys)
							{
								unlockedEventsExisting.Add(new object[] { triggerPair.Key, effectAlignmentPair.Key, effectCategoryPair.Key, effectActionKey });
							}
						}
					}
				}
			}
		}
		
		// Generate trigger for new event - based on existing chances for all entities
		var possibleTriggers = new List<object[]>();
		
		foreach (var entityAll in EntityNodes["all"])
		{
			foreach (var triggerPair in entityAll.Chances)
			{
				foreach (var effectAlignmentPair in entityAll.Chances[triggerPair.Key])
				{
					foreach (var effectCategoryPair in entityAll.Chances[triggerPair.Key][effectAlignmentPair.Key])
					{
						foreach (var effectActionKey in entityAll.Chances[triggerPair.Key][effectAlignmentPair.Key][effectCategoryPair.Key].Keys)
						{
							possibleTriggers.Add(new object[] { effectAlignmentPair.Key, effectCategoryPair.Key, effectActionKey });
						}
					}
				}
			}
		}
		
		// Add touch triggers as possible triggers
		foreach (var touchTrigger in TriggersTouches)
		{
			possibleTriggers.Add(new object[] { touchTrigger[0].AsString(), touchTrigger[1].AsString(), touchTrigger[2].AsString() });
		}
		
		var possibleTypes = new List<string>();
		
		if (entity.EntityAlignment == "player" && lockedAlignments.Count > 0)
		{
			possibleTypes.Add("unlock_alignment");
		}
		
		if (entity.EntityAlignment == "player" && lockedCategories.Count > 0)
		{
			possibleTypes.Add("unlock_category");
		}
		
		if (unlockedAttributes.Count > 0)
		{
			possibleTypes.Add("attribute_change");
		}
		
		if (unlockedEventsExisting.Count > 0)
		{
			// Add multiple times to increase relative chance
			for (int i = 0; i < 8; i++)
			{
				possibleTypes.Add("event_existing");
			}
		}
		
		if (entity.EntityAlignment == "player" && possibleTriggers.Count > 0 && 
			unlockedAlignments.Count > 0 && unlockedCategories.Count > 0)
		{
			// Add multiple times to increase relative chance
			for (int i = 0; i < 4; i++)
			{
				possibleTypes.Add("event_new");
			}
		}
		
		// Fallback if 0 other upgrade types found
		if (possibleTypes.Count == 0 && lockedAlignments.Count > 0)
		{
			possibleTypes.Add("unlock_alignment");
		}
		
		if (possibleTypes.Count == 0 && lockedCategories.Count > 0)
		{
			possibleTypes.Add("unlock_category");
		}
		
		var upgradeOptions = new List<Dictionary<string, object>>();
		
		for (int i = 0; i < 3; i++)
		{
			int randomIndex = Rng.RandiRange(0, possibleTypes.Count - 1);
			string randomType = possibleTypes[randomIndex];
			
			switch (randomType)
			{
				case "unlock_alignment":
					var generatedAlignment = lockedAlignments[Rng.RandiRange(0, lockedAlignments.Count - 1)];
					//GD.Print($"generated_alignment: {generatedAlignment}");
					//GD.Print("GENERATED UPGRADE OPTION: UNLOCK ALIGNMENT");
					upgradeOptions.Add(new Dictionary<string, object>
					{
						{ "type", "unlock_alignment" },
						{ "data", new List<object> { generatedAlignment } }
					});
					break;
					
				case "unlock_category":
					var generatedCategory = lockedCategories[Rng.RandiRange(0, lockedCategories.Count - 1)];
					//GD.Print($"generated_category: {generatedCategory}");
					//GD.Print("GENERATED UPGRADE OPTION: UNLOCK CATEGORY");
					upgradeOptions.Add(new Dictionary<string, object>
					{
						{ "type", "unlock_category" },
						{ "data", new List<object> { generatedCategory } }
					});
					break;
					
				case "attribute_change":
					var generatedAttribute = unlockedAttributes[Rng.RandiRange(0, unlockedAttributes.Count - 1)];
					//GD.Print($"generated_attribute: {generatedAttribute}");
					var currentValue = Convert.ToInt32(entity.Attributes[generatedAttribute]["value"]);
					var generatedValue = currentValue + Rng.RandiRange(1, 200);
					//GD.Print($"generated_value: {generatedValue}");
					//GD.Print("GENERATED UPGRADE OPTION: ATTRIBUTE");
					upgradeOptions.Add(new Dictionary<string, object>
					{
						{ "type", "attribute_change" },
						{ "data", new List<object> { generatedAttribute, generatedValue } }
					});
					break;
					
				case "event_existing": // Change event chance - existing only
					var selected = unlockedEventsExisting[Rng.RandiRange(0, unlockedEventsExisting.Count - 1)];
					var selectedTrigger = (Godot.Collections.Array)selected[0];
					var selectedEffectAlignment = (string)selected[1];
					var selectedEffectCategory = (string)selected[2];
					var selectedEffectAction = (string)selected[3];
					
					// Convert value to float explicitly to avoid casting issues
					var currentChanceValue = Convert.ToSingle(entity.Chances[selectedTrigger][selectedEffectAlignment][selectedEffectCategory][selectedEffectAction]["value"]);
					//GD.Print($"current_value: {currentChanceValue}");
					
					var additionalValue = (float)Math.Round(Rng.RandfRange(0.01f, 0.2f), 2);
					//GD.Print($"additional_value: {additionalValue}");
					//GD.Print("GENERATED UPGRADE OPTION: EXISTING EVENT CHANCE");
					
					upgradeOptions.Add(new Dictionary<string, object>
					{
						{ "type", "event_existing" },
						{ "data", new List<object> { selectedTrigger, selectedEffectAlignment, selectedEffectCategory, selectedEffectAction, currentChanceValue, additionalValue } }
					});
					break;
					
				case "event_new": // Change event chance - both new and existing
					var generatedTrigger = (object[])possibleTriggers[Rng.RandiRange(0, possibleTriggers.Count - 1)];
					//GD.Print($"generated_trigger: {string.Join(", ", generatedTrigger)}");
					
					// Generate effect - based on unlocked categories/alignments
					var genEffectAlignment = unlockedAlignments[Rng.RandiRange(0, unlockedAlignments.Count - 1)];
					//GD.Print($"generated_effect_alignment: {genEffectAlignment}");
					
					var genEffectCategory = unlockedCategories[Rng.RandiRange(0, unlockedCategories.Count - 1)];
					//GD.Print($"generated_effect_category: {genEffectCategory}");
					
					var genEffectCategoryActions = EffectActions[genEffectCategory];
					//GD.Print($"generated_effect_category_actions: {string.Join(", ", genEffectCategoryActions)}");
					
					var genEffectAction = genEffectCategoryActions[Rng.RandiRange(0, genEffectCategoryActions.Length - 1)];
					//GD.Print($"generated_effect_action: {genEffectAction}");
					
					float genCurrentValue = 0;
					
					// Create a new Godot.Collections.Array with string values from generatedTrigger
					var genTriggerArray = new Godot.Collections.Array();
					genTriggerArray.Add((string)generatedTrigger[0]);
					genTriggerArray.Add((string)generatedTrigger[1]);
					genTriggerArray.Add((string)generatedTrigger[2]);
					
					// Check if this event already exists in the entity's chances
					bool genHasTrigger = false;
					Godot.Collections.Array genMatchingTrigger = null;
					
					foreach (var t in entity.Chances.Keys)
					{
						if (t.Count == genTriggerArray.Count)
						{
							bool allMatch = true;
							for (int j = 0; j < t.Count; j++)
							{
								if (t[j].AsString() != genTriggerArray[j].AsString())
								{
									allMatch = false;
									break;
								}
							}
							
							if (allMatch)
							{
								genHasTrigger = true;
								genMatchingTrigger = t;
								break;
							}
						}
					}
					
					if (genHasTrigger && 
						entity.Chances[genMatchingTrigger].ContainsKey(genEffectAlignment) && 
						entity.Chances[genMatchingTrigger][genEffectAlignment].ContainsKey(genEffectCategory) && 
						entity.Chances[genMatchingTrigger][genEffectAlignment][genEffectCategory].ContainsKey(genEffectAction))
					{
						// Use Convert.ToSingle to handle Double->Single conversion properly
						genCurrentValue = Convert.ToSingle(entity.Chances[genMatchingTrigger][genEffectAlignment][genEffectCategory][genEffectAction]["value"]);
					}
					
					//GD.Print($"current_value: {genCurrentValue}");
					var genAdditionalValue = (float)Math.Round(Rng.RandfRange(0.01f, 0.2f), 2);
					//GD.Print($"additional_value: {genAdditionalValue}");
					//GD.Print("GENERATED UPGRADE OPTION: NEW EVENT CHANCE");
					
					if (genCurrentValue == 0)
					{
						upgradeOptions.Add(new Dictionary<string, object>
						{
							{ "type", "event_new" },
							{ "data", new List<object> { genTriggerArray, genEffectAlignment, genEffectCategory, genEffectAction, genCurrentValue, genAdditionalValue } }
						});
					}
					else
					{
						upgradeOptions.Add(new Dictionary<string, object>
						{
							{ "type", "event_existing" },
							{ "data", new List<object> { genTriggerArray, genEffectAlignment, genEffectCategory, genEffectAction, genCurrentValue, genAdditionalValue } }
						});
					}
					break;
			}
		}
		
		entity.UpgradeOptions = upgradeOptions;
	}
	
	public void GenerateUpgradeSelection(Entity entity)
	{
		var upgradeIndex = 0;
		
		foreach (var upgradeOption in entity.UpgradeOptions)
		{
			var type = (string)upgradeOption["type"];
			var data = (List<object>)upgradeOption["data"];
			
			switch (type)
			{
				case "unlock_alignment":
					//GD.Print("ADDED UPGRADE OPTION: UNLOCK ALIGNMENT");
					var nodeUnlockAlignment = SceneUpgradeOptionUnlock.Instantiate<Control>();
					var upgradeAlignmentIndex = upgradeIndex;
					
					nodeUnlockAlignment.Connect("gui_input", 
						Callable.From((InputEvent @event) => PickUpgrade(@event, entity, upgradeAlignmentIndex)));
					
					nodeUnlockAlignment.GetNode<Label>("label_unlock").Text = $"{data[0]}\nactions";
					nodeUnlockAlignment.GetNode<ColorRect>("rect_unlock").Color = ColorsAlignment[(string)data[0]];
					
					_nodeMain.GetNode<Control>("UI/upgrade_container").AddChild(nodeUnlockAlignment);
					break;
					
				case "unlock_category":
					//GD.Print("ADDED UPGRADE OPTION: UNLOCK CATEGORY");
					var nodeUnlockCategory = SceneUpgradeOptionUnlock.Instantiate<Control>();
					var upgradeCategoryIndex = upgradeIndex;
					
					nodeUnlockCategory.Connect("gui_input", 
						Callable.From((InputEvent @event) => PickUpgrade(@event, entity, upgradeCategoryIndex)));
					
					nodeUnlockCategory.GetNode<Label>("label_unlock").Text = $"{data[0]}\nupgrades";
					nodeUnlockCategory.GetNode<ColorRect>("rect_unlock").Color = ColorsCategory[(string)data[0]];
					
					_nodeMain.GetNode<Control>("UI/upgrade_container").AddChild(nodeUnlockCategory);
					break;
					
				case "attribute_change":
					//GD.Print("ADDED UPGRADE OPTION: ATTRIBUTE CHANGE");
					var nodeAttributeChange = SceneUpgradeOptionAttribute.Instantiate<Control>();
					var upgradeAttributeIndex = upgradeIndex;
					
					nodeAttributeChange.Connect("gui_input", 
						Callable.From((InputEvent @event) => PickUpgrade(@event, entity, upgradeAttributeIndex)));
					
					nodeAttributeChange.GetNode<Label>("label_attribute_before").Text = 
						entity.Attributes[(string)data[0]]["value"].ToString();
					
					nodeAttributeChange.GetNode<Label>("label_attribute_after").Text = data[1].ToString();
					nodeAttributeChange.GetNode<ColorRect>("rect_attribute_category").Color = ColorsCategory[(string)data[0]];
					nodeAttributeChange.GetNode<Label>("label_attribute_category").Text = (string)data[0];
					
					_nodeMain.GetNode<Control>("UI/upgrade_container").AddChild(nodeAttributeChange);
					break;
					
				case "event_existing":
				case "event_new":
					//GD.Print($"ADDED UPGRADE OPTION: {(type == "event_existing" ? "EVENT EXISTING" : "EVENT NEW")}");
					var nodeEventChance = SceneUpgradeOptionChance.Instantiate<Control>();
					var upgradeEventIndex = upgradeIndex;
					
					nodeEventChance.Connect("gui_input", 
						Callable.From((InputEvent @event) => PickUpgrade(@event, entity, upgradeEventIndex)));
					
					// Convert values to float explicitly
					float beforeValue = Convert.ToSingle(data[4]);
					float afterValue = beforeValue + Convert.ToSingle(data[5]);
					
					nodeEventChance.GetNode<Label>("label_chance_before").Text = $"{(int)(beforeValue * 100)}%";
					nodeEventChance.GetNode<Label>("label_chance_after").Text = $"{(int)(afterValue * 100)}%";
					
					nodeEventChance.GetNode<ColorRect>("rect_effect_alignment").Color = ColorsAlignment[(string)data[1]];
					nodeEventChance.GetNode<Label>("label_effect_alignment").Text = $"nearest {(string)data[1]}";
					
					var effectAction = ((string)data[3]).Replace("_", " ");
					nodeEventChance.GetNode<ColorRect>("rect_effect_action").Color = ColorsCategory[(string)data[2]];
					nodeEventChance.GetNode<Label>("label_effect_action").Text = effectAction;
					
					var triggerArray = (Godot.Collections.Array)data[0];
					var triggerAction = ((string)triggerArray[2]).Replace("_", " ");
					
					var triggerActionFirstWord = triggerAction.Split(' ')[0] + "ed";
					triggerActionFirstWord = triggerActionFirstWord
						.Replace("eed", "ed")
						.Replace("yed", "ied")
						.Replace("choosed", "chosen")
						.Replace("stuned", "stunned");
					
					var triggerActionRemainingWords = string.Join(" ", 
						triggerAction.Split(' ').Skip(1).ToArray());
					
					nodeEventChance.GetNode<Label>("label_trigger_alignment").Text = (string)triggerArray[0];
					nodeEventChance.GetNode<ColorRect>("rect_trigger_alignment").Color = 
						ColorsAlignment[(string)triggerArray[0]];
					
					nodeEventChance.GetNode<Label>("label_trigger_action").Text = 
						$"{triggerActionRemainingWords} {triggerActionFirstWord}";
					
					nodeEventChance.GetNode<ColorRect>("rect_trigger_action").Color = 
						ColorsCategory[(string)triggerArray[1]];
					
					_nodeMain.GetNode<Control>("UI/upgrade_container").AddChild(nodeEventChance);
					break;
			}
			
			upgradeIndex++;
		}
		
		//GD.Print("GENERATED UPGRADE SELECTION");
	}
	
	public void ShowUpgradeSelection(Entity entity)
	{
		//GD.Print("show_upgrade_selection");
		GenerateUpgradeSelection(entity);
		UpgradeSelectionOpen = true;
	}
	
	public void HideUpgradeSelection(Entity entity)
	{
		//GD.Print("hide_upgrade_selection");
		ClearUpgradeSelection();
		UpgradeSelectionOpen = false;
	}
	
	public void ClearUpgradeSelection()
	{
		foreach (var node in _nodeMain.GetNode<Control>("UI/upgrade_container").GetChildren())
		{
			node.QueueFree();
		}
		
		//GD.Print("CLEARED UPGRADE SELECTION");
	}
	
	public void PickUpgrade(InputEvent @event, Entity entity, int chosenIndex)
	{
		if (@event is InputEventMouseButton mouseEvent && 
			mouseEvent.ButtonIndex == MouseButton.Left && 
			mouseEvent.Pressed)
		{
			UpgradeChoose(new List<Entity> { entity }, chosenIndex);
		}
	}
	
	public void UpgradeChoose(List<Entity> entities, int chosenIndex)
	{
		foreach (var entity in entities)
		{
			//GD.Print("upgrade_choose");
			
			if (Convert.ToInt32(entity.Attributes["upgrade"]["value"]) > 0)
			{
				var chosenUpgrade = entity.UpgradeOptions[chosenIndex];
				var type = (string)chosenUpgrade["type"];
				var data = (List<object>)chosenUpgrade["data"];
				
				switch (type)
				{
					case "unlock_alignment":
						//GD.Print("CHOSE UPGRADE OPTION: UNLOCK ALIGNMENT");
						entity.UnlockedAlignments[(string)data[0]] = true;
						break;
						
					case "unlock_category":
						//GD.Print("CHOSE UPGRADE OPTION: UNLOCK CATEGORY");
						entity.UnlockedCategories[(string)data[0]] = true;
						break;
						
					case "attribute_change":
						//GD.Print("CHOSE UPGRADE OPTION: ATTRIBUTE CHANGE");
						AttributeAdd(new List<Entity> { entity }, (string)data[0], Convert.ToInt32(data[1]));
						
						if (Convert.ToInt32(data[1]) >= 0)
						{
							ProcessTriggers(new Godot.Collections.Array { entity.EntityAlignment, (string)data[0], "increase_power" }, entity);
						}
						else
						{
							ProcessTriggers(new Godot.Collections.Array { entity.EntityAlignment, (string)data[0], "decrease_power" }, entity);
						}
						break;
						
					case "event_existing":
					case "event_new":
						//GD.Print("CHOSE UPGRADE OPTION: EVENT CHANCE");
						var trigger = (Godot.Collections.Array)data[0];
						var effectAlignment = (string)data[1];
						var effectCategory = (string)data[2];
						var effectAction = (string)data[3];
						
						// Create necessary dict structure
						if (!entity.Chances.ContainsKey(trigger))
						{
							entity.Chances[trigger] = new Dictionary<string, Dictionary<string, Dictionary<string, Dictionary<string, object>>>>();
						}
						
						if (!entity.Chances[trigger].ContainsKey(effectAlignment))
						{
							entity.Chances[trigger][effectAlignment] = new Dictionary<string, Dictionary<string, Dictionary<string, object>>>();
						}
						
						if (!entity.Chances[trigger][effectAlignment].ContainsKey(effectCategory))
						{
							entity.Chances[trigger][effectAlignment][effectCategory] = new Dictionary<string, Dictionary<string, object>>();
						}
						
						// Update or add event chance
						if (entity.Chances[trigger][effectAlignment][effectCategory].ContainsKey(effectAction))
						{
							// Convert values to float explicitly
							float currentValue = Convert.ToSingle(data[4]);
							float additionalValue = Convert.ToSingle(data[5]);
							entity.Chances[trigger][effectAlignment][effectCategory][effectAction]["value"] = currentValue + additionalValue;
						}
						else
						{
							// Convert values to float explicitly
							float currentValue = Convert.ToSingle(data[4]);
							float additionalValue = Convert.ToSingle(data[5]);
							entity.Chances[trigger][effectAlignment][effectCategory][effectAction] = new Dictionary<string, object>
							{
								{ "value", currentValue + additionalValue },
								{ "node", null },
								{ "is_animating", false }
							};
						}
						
						entity.UpdateOrCreateShapeEvent(trigger, effectAlignment, effectCategory, effectAction);
						break;
				}
				
				UpgradeLoseChoice(new List<Entity> { entity }, 1);
				GenerateUpgradeOptions(entity);
				
				// Clear current upgrade selection and generate new upgrade selection
				if (entity.EntityAlignment == "player" && Convert.ToInt32(entity.Attributes["upgrade"]["value"]) > 0)
				{
					ClearUpgradeSelection();
					GenerateUpgradeSelection(entity);
				}
			}
		}
	}
}
