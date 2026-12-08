using Godot;

namespace DungeonCore.Game;

public partial class Main : Node2D
{
	private readonly Simulation.Simulation _simulation = new();
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_simulation.Advance();
		GD.Print($"Simulation tick: {_simulation.Tick}");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		_simulation.Advance();
		GD.Print($"Simulation tick: {_simulation.Tick}");
	}
}