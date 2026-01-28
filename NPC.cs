using Godot;
using System;

public partial class NPC : Node2D
{
	public int SpriteIndex { get; set; } = 1;
	public float Speed { get; set; } = 50.0f;
	
	private Sprite2D sprite;
	private Timer wanderTimer;
	private Timer shootTimer;
	private Vector2 wanderTarget;
	private bool isChasingPlayer = false;
	private const float DETECTION_DISTANCE = 50.0f;
	private const float SHOOT_INTERVAL = 1.0f;
	
	public override void _Ready()
	{
		// Load NPC sprite
		var spritePath = $"res://sprites/npc_{SpriteIndex}.png";
		if (ResourceLoader.Exists(spritePath))
		{
			var texture = GD.Load<Texture2D>(spritePath);
			sprite = new Sprite2D();
			sprite.Texture = texture;
			AddChild(sprite);
		}
		else
		{
			// Fallback: create a simple colored rectangle if sprite doesn't exist
			var rect = new ColorRect();
			rect.Size = new Vector2(16, 16);
			rect.Color = Colors.Blue;
			rect.Position = new Vector2(-8, -8);
			AddChild(rect);
		}
		
		// Setup wander timer
		wanderTimer = new Timer();
		wanderTimer.WaitTime = 2.0f;
		wanderTimer.Timeout += OnWanderTimerTimeout;
		wanderTimer.Autostart = true;
		AddChild(wanderTimer);
		
		// Setup shoot timer
		shootTimer = new Timer();
		shootTimer.WaitTime = SHOOT_INTERVAL;
		shootTimer.Timeout += OnShootTimerTimeout;
		AddChild(shootTimer);
		
		// Set initial wander target
		SetNewWanderTarget();
	}
	
	public override void _Process(double delta)
	{
		// Check distance to player
		var player = GetPlayer();
		if (player != null)
		{
			var distance = Position.DistanceTo(player.Position);
			if (distance < DETECTION_DISTANCE)
			{
				isChasingPlayer = true;
				// Move toward player
				var direction = (player.Position - Position).Normalized();
				Position += direction * Speed * (float)delta;
				
				// Start shooting timer if not already active
				if (shootTimer.IsStopped())
				{
					shootTimer.Start();
				}
			}
			else
			{
				isChasingPlayer = false;
				shootTimer.Stop();
				
				// Wander randomly
				if (Position.DistanceTo(wanderTarget) < 10.0f)
				{
					SetNewWanderTarget();
				}
				else
				{
					var direction = (wanderTarget - Position).Normalized();
					Position += direction * Speed * 0.5f * (float)delta; // Slower when wandering
				}
			}
		}
	}
	
	private void SetNewWanderTarget()
	{
		var rng = new RandomNumberGenerator();
		rng.Randomize();
		var viewport = GetViewport();
		if (viewport != null)
		{
			var viewportRect = viewport.GetVisibleRect();
			wanderTarget = new Vector2(
				rng.RandfRange(50, viewportRect.Size.X - 50),
				rng.RandfRange(50, viewportRect.Size.Y - 50)
			);
		}
	}
	
	private void OnWanderTimerTimeout()
	{
		if (!isChasingPlayer)
		{
			SetNewWanderTarget();
		}
	}
	
	private void OnShootTimerTimeout()
	{
		if (isChasingPlayer)
		{
			ShootAtPlayer();
		}
	}
	
	private void ShootAtPlayer()
	{
		var player = GetPlayer();
		if (player != null && Global.Instance != null)
		{
			var direction = (player.Position - Position).Normalized();
			Global.Instance.SpawnProjectile(Position, direction, this);
		}
	}
	
	private Entity GetPlayer()
	{
		if (Global.Instance != null && Global.Instance.EntityNodes.ContainsKey("player"))
		{
			var players = Global.Instance.EntityNodes["player"];
			if (players.Count > 0)
			{
				return players[0];
			}
		}
		return null;
	}
	
	public void OnHitByProjectile()
	{
		// NPC disappears when hit by projectile
		QueueFree();
	}
}
