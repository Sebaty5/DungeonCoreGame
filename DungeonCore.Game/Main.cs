using DungeonCore.Simulation.Content;
using DungeonCore.Simulation.World;
using Godot;


namespace DungeonCore.Game;

public partial class Main : Node2D
{
	//GODOT interaction
	private readonly Camera2D _camera = new();

	private const int TileSize = 48;
	private const float CameraSpeed = 400f;
	private const float ZoomStep = 1.15f;
	private const float MinZoom = 0.25f;
	private const float MaxZoom = 4f;
	
	//Simulation Interaction
	private Simulation.Simulation _simulation = null!;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_simulation = new Simulation.Simulation();
		
		
		var stepButton = new Button{Position = new Vector2(24, 24)};
		AddChild(stepButton);
		stepButton.Text = $"Step Forward (tick {_simulation.Tick})";
		
		void advanceOneTick()
		{
			_simulation.Advance();
			stepButton.Text = $"Step Forward (tick {_simulation.Tick})";
			GD.Print($"Simulation tick: {_simulation.Tick}");
		}
		
		stepButton.Pressed += advanceOneTick;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		
	}
	
	//Custom functions
	public override void _Draw()
	{
		const int tileSize = 48;

		var map = _simulation.Map;
		var origin = new Vector2(100, 100);

		var wallColor = new Color("454957");
		var floorColor = new Color("bba98a");

		for (int y = 0; y < map.Height; y++)
		{
			for (int x = 0; x < map.Width; x++)
			{
				var position = new TilePosition(x, y);
				var tile = map[position];

				var color = tile.Terrain.Definition.Equals(ContentRegistry.Instance.Terrains.Get("Wall"))
					? wallColor
					: floorColor;

				var rectangle = new Rect2(
					origin.X + x * tileSize,
					origin.Y + y * tileSize,
					tileSize - 1,
					tileSize - 1
				);

				DrawRect(rectangle, color);
			}
		}
	}
}