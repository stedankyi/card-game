using Godot;
using Godot.Collections;
using System;
using System.Linq;

public partial class InputManager : Node2D
{
	public const uint COLLISION_MASK_CARD = 1;
	public const uint COLLISION_MASK_CARD_SLOT = 2;
	public const uint COLLISION_MASK_DECK = 4;
	
	Vector2 ScreenSize;
	Area2D _lastHoveredElement;
	CardManager cardManagerReference;
	Deck deckReference;
	
	[Signal] public delegate void LeftMouseClickedEventHandler(Card card);
	[Signal] public delegate void LeftMouseReleasedEventHandler(Card card);
	
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		cardManagerReference = GetNode<CardManager>("%CardManager");
		deckReference = GetNode<Deck>("%Deck");
	}
	
	public override void _Process(double delta)
	{
		Area2D currentElement = GetElementUnderMouse(COLLISION_MASK_CARD);
		if (currentElement != _lastHoveredElement)
		{
			if (_lastHoveredElement is Card oldCard) 
				cardManagerReference.OnHoveredOffCard(oldCard);
				
			if (currentElement is Card newCard) 
				cardManagerReference.OnHoveredOverCard(newCard);
				
			_lastHoveredElement = currentElement;
		}
	}
	
	public override void _Input(InputEvent @event)
	{
		if (@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left)
		{
			if (mouseEvent.Pressed)
			{
				EmitSignal(SignalName.LeftMouseClicked);
				HandleClick();
			}
			else
			{
				EmitSignal(SignalName.LeftMouseReleased);
				// Trigger EndDrag through the CardManager
				if (cardManagerReference.draggingMode)
				{
					cardManagerReference.EndDrag();
				}
			}
		}
	}
	
	private void HandleClick()
	{
		var topElement = GetElementUnderMouse(COLLISION_MASK_CARD | COLLISION_MASK_DECK);
		
		if (topElement is Card card)
		{
			cardManagerReference.StartDrag(card);
			// Move to top of visual stack
			card.GetParent().MoveChild(card, -1);
		}
		else if (topElement is Deck) // Logic for clicking the deck
		{
			GD.Print("Clicked Deck!");
			deckReference.DrawCard();
		}
	}
	
	public Area2D GetElementUnderMouse(uint mask)
	{
		var gameSpaceState = GetWorld2D().DirectSpaceState;
		var query = new PhysicsPointQueryParameters2D {
			Position = GetGlobalMousePosition(),
			CollideWithAreas = true,
			CollisionMask = mask
		};
			
		var results = gameSpaceState.IntersectPoint(query);
		if (results.Count > 0)
		{
			var top = results.Cast<Dictionary>()
			.OrderByDescending(h => h["collider"].As<Area2D>().GetIndex())
			.First();
			// Return the Parent (the Card or Slot node), not just the Area2D
			return top["collider"].As<Area2D>();
		}
		return null;
	}
}
