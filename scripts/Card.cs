using Godot;
using System;

public partial class Card : Area2D
{
	public CardSlot currentSlot;
	public Vector2 handPosition;
	
	[Signal]
	public delegate void HoveredEventHandler(Card card);
	
	[Signal]
	public delegate void HoveredOffEventHandler(Card card);

	public override void _Ready()
	{
		((CardManager)GetParent()).ConnectCardSignals(this);
		MouseEntered += OnMouseEntered;
		MouseExited += OnMouseExited;
	}

	public override void _Process(double delta)
	{
	}
	
	private void OnMouseEntered()
	{
		// GD.Print("Hover");
		EmitSignal(SignalName.Hovered, this);
	}
	
	private void OnMouseExited()
	{
		// GD.Print("Normalize");
		EmitSignal(SignalName.HoveredOff, this);
	}
}
