using System;
using System.Diagnostics;
using System.Reflection;
using System.Threading.Tasks;
using Godot;

public partial class Player : CharacterBody2D
{
	public enum PlayerState
	{
		IDLE,
		RUN,
		ATTACK,
		DEAD
	};

	[ExportCategory("Stats")]
	[Export]
	public int Speed { get; set; } = 400;
	[Export]
	public float AttackSpeed { get; set; } = 0.6f;
	
	public PlayerState State = PlayerState.IDLE;
	public Vector2 MoveDirection = Vector2.Zero;
	public AnimationNodeStateMachinePlayback AnimationPlayback;
	public AnimationTree AnimationTree;

	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		AnimationTree = GetNode<AnimationTree>("AnimationTree");
		AnimationPlayback = AnimationTree.Get("parameters/playback").As<AnimationNodeStateMachinePlayback>();

		AnimationTree.Active = true;

		//AnimationPlayback = GetNode<AnimationTree>("AnimationTree").Get("parameters/playback").As<AnimationNodeStateMachinePlayback>();
	}

	// Built-in virtual callback. Receives input events that were not already handled by the UI or other nodes earlier in the input processing chain.
	public override void _UnhandledInput(InputEvent inputEvent)
	{	
		// Checks if generic input is a mouse click. If it is, cast in to new variable 'mouseEvent' so we can safely read mouse-specific properties
		if (inputEvent is InputEventMouseButton mouseEvent 
			&& mouseEvent.ButtonIndex == MouseButton.Left
			&& mouseEvent.Pressed)
		{
			Attack();
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.	
	public override void _Process(double delta)
	{
		if (State != PlayerState.ATTACK)
		{
			MovementLoop();	
		}
	}

	public void MovementLoop()
	{
		// GetVector does all the axis math for us
		MoveDirection = Input.GetVector("left", "right", "up", "down");
		// Take input direction, make it consistent, then apply movement speed
		var motion = MoveDirection.Normalized() * Speed;
		Velocity = motion;

		MoveAndSlide();

		var sprite2D = GetNode<Sprite2D>("Sprite2D");

		// Sprite flipping
		if (State is PlayerState.IDLE or PlayerState.RUN)
		{
			if (MoveDirection.X < -0.01)
			{
				sprite2D.FlipH = true;
			} 
			else if (MoveDirection.X > 0.01)
			{
				sprite2D.FlipH = false;
			}
		}

		// If there's input and Player is idle
		if (motion != Vector2.Zero && State == PlayerState.IDLE)
		{
			State = PlayerState.RUN;
			UpdateAnimation();
		} 
		// If there's no input and Player is running
		else if (motion == Vector2.Zero && State == PlayerState.RUN)
		{
			State = PlayerState.IDLE;
			UpdateAnimation();
		}
	}

	public void UpdateAnimation()
	{
		switch (State)
		{
			case PlayerState.IDLE: 
				AnimationPlayback.Travel("idle");
				break;
			case PlayerState.RUN:
				AnimationPlayback.Travel("run");
				break;
			case PlayerState.ATTACK:
				AnimationPlayback.Travel("attack");
				break;
		}
	}

	public async Task Attack()
	{
		// Verify the player is not already attacking, and set the player state
		if (State is PlayerState.ATTACK)
		{
			return;
		} 
		else
		{
			State = PlayerState.ATTACK;
		}

		// Find the attack direction and push to AnimationTree Blendspace2D
		Vector2 mousePosition = GetGlobalMousePosition();
		// Position of where we clicked deducted by player position normalized to determine attack direction
		Vector2 attackDirection = (mousePosition - GlobalPosition).Normalized();
		// If mouse is on left side of screen flip Sprite2D.H
		GetNode<Sprite2D>("Sprite2D").FlipH = attackDirection.X < 0 && Math.Abs(attackDirection.X) >= Math.Abs(attackDirection.Y); 
		// Push to AnimationTree Blendspace2D
		AnimationTree.Set("parameters/attack/BlendSpace2D/blend_position", attackDirection);
		UpdateAnimation();

		// Return the player state after attack has finished
		await ToSignal(GetTree().CreateTimer(AttackSpeed), SceneTreeTimer.SignalName.Timeout);
		State = PlayerState.IDLE;
	}
}
