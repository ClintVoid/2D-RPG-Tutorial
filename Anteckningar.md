# Anteckningar

# Lesson 1

## Player Scene

Sprite2D
1. Visual reference
2. Can contain sprite sheet
3. Feet on Y-axis 0, for Y-sorting (depth-ordering), so that player can walk behind objects and disappear behind them

CollisionShape2D
1. For physics
2. Needs a shape

Camera2D
1. When player is walking around, camera stays focused on the player
2. 'Enabled = true' Active Camera when you play the game

## Input WASD

1. Project > Project Settings > Input Map > Add New Action
    left
    right
    up
    down
2. Bind keys to various actions
    left, A
    right, D
    up, W
    down, S

Save scene first so that scripts are stored in the same path, keeping things together and organized

Attach script

```csharp
		// GetVector does all the axis math for us
		MoveDirection = Input.GetVector("left", "right", "up", "down");

		// Take input direction, make it consistent, then apply movement speed
		var motion = MoveDirection.Normalized() * Speed;
```

## Animation

1. Add Child Node > AnimationPlayer > New Animation > 'idle' > Animation Looping > Duration > Zoom In > + Property Track > Sprite2D > frame > Insert Key (Sprite2D > Frame 0 > Insert Key) > If using more than one sprite also key H, V and Texture

## Animation Tree

Golden standard to implement immediately

Set AnimationTreeRoot to AnimationNodeStateMachine

AnimPlayer = AnimationPlayer 

1. Add animation - idle
2. Draw line from 'start' to 'idle'

You can target both node and connector to see properties

3. Add animation - run
4. Draw line from 'idle' to 'run'
5. Advance Mode (on line) = 'Enabled' to avoid infinite loops

## H-Flip

```csharp
		// Sprite flipping
		if (CurrentState is State.IDLE or State.RUN)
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
```

## Blend Tree

Nest the BlendSpace2D used for all 3 of our attacks: 'attack_right', 'attack_up', 'attack'down'

### BlendSpace2d

Assign animation in the appropriate movement vector. Y-axis is inverted, so 'attack_up' goes on the bottom, and 'attack_down' goes on the top

Set 'Blend' to 'discrete' - 'Continous' is mostly used in 3D to blend continously between animations.

'discrete' just goes through the animations one by one.

### Timescale

Add Timescale to be able to change animation attack speed for when character levels up in episode 4. Output of BlendSpace2D goes through timescale to output. 

Great for RPGs, for example if character is slowed by an ice spell or if player wears certain gear etc. Timescale allows us to adjust these values.

## Blend Tree

Whenever you're in idle you should be able to attack, we want the switch to be done immediatley, but we want 'advance' to be done by ourselves. Also when attacking.

Auto advancement back to idle is fine after attacking. Set sync to 'at end'.

# Lesson 2

## TileMapLayer

1. 2D Scene (Node2D)
2. Add child node, TileMapLayer
3. Create new TileSet
4. Click a single time on "TileSet"
5. Change size of tile to 64x64, the size of our chosen tile pack
6. Drag 'assets/environment/tilesheets/Water Background Colour.png' to Tile Sources, click Yes - tile will automatically be defined
7. We can click or draw to assign tiles, paint bucket tool exists as well
8. Rename TileMapLayers to keep them apart

## TerrainSet

TerrainSet allows you to more quickly create large areas of tiles with some rules how tiles connect to eachother.
 
1. TileSet options > Terrain Sets > Add Element > Terrain > Add Element > 'Name: Ground'

## Elevated Ground

## Animated Tiles

Let's bring our world to life and add some animated tiles, waves crashing in to the islands