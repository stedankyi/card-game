using Godot;
using System;

public partial class CardManager : Node2D
{
	Card _cardBeingDragged;
	Card _currentlyHighlightedCard;
	Vector2 ScreenSize;
	PlayerHand playerHandReference;
	InputManager inputManagerReference;
	
	// Tween settings
	float SCALE_DEFAULT = 1.0f;
	float SCALE_HOVERED = 1.1f;
	float TRANSITION_TIME = 0.10f;

	public bool draggingMode = false;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		ScreenSize = GetViewportRect().Size;
		playerHandReference = GetNode<PlayerHand>("%PlayerHand");
		inputManagerReference = GetNode<InputManager>("%InputManager");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		if (_cardBeingDragged != null)
		{
			var MousePosition = GetGlobalMousePosition();
			_cardBeingDragged.Position = new Vector2(
				Mathf.Clamp(MousePosition.X, 0, ScreenSize.X), 
				Mathf.Clamp(MousePosition.Y, 0, ScreenSize.Y)
				);
		}
	}

	public void ConnectCardSignals(Card card)
	{
		card.Hovered += OnHoveredOverCard;
		card.HoveredOff += OnHoveredOffCard;
	}
	
	public void StartDrag(Card card)
	{
		draggingMode = true;
		_cardBeingDragged = card;
	}
	
	public void EndDrag()
	{
		if (_cardBeingDragged == null) return;
		
		// when we drop a card, we first have to invalidate its slot
		if (_cardBeingDragged.currentSlot != null)
		{
			// set the state of the slot it was in to invalid
			_cardBeingDragged.currentSlot.cardInSlot = false;
			_cardBeingDragged.currentSlot.currentCard = null;
			
			// then remove the slot from the card
			_cardBeingDragged.currentSlot = null;
		}

		// check if where we are dropping the card is a slot
		var foundElement = inputManagerReference.GetElementUnderMouse(InputManager.COLLISION_MASK_CARD_SLOT);
		if(foundElement is CardSlot slot && slot.currentCard == null) 
		{
			// bind the slot to the card
			slot.currentCard = _cardBeingDragged;
			slot.cardInSlot = true;

			// bind the card to the slot
			_cardBeingDragged.currentSlot = slot;
			_cardBeingDragged.Position = slot.Position;
			playerHandReference.RemoveCardFromHand(_cardBeingDragged);
		}
		else
		{
			playerHandReference.AddCardToHand(_cardBeingDragged);
		}
		_cardBeingDragged = null;
		draggingMode = false;
	}
	
	public void OnHoveredOverCard(Card card)
	{
		// We no longer need to call CheckForElement here! 
		// The InputManager already did the work and passed us the 'card'.
		if (card != _currentlyHighlightedCard)
		{
			if (_currentlyHighlightedCard != null)
				HighlightCard(_currentlyHighlightedCard, false);
			
			_currentlyHighlightedCard = card;
			HighlightCard(_currentlyHighlightedCard, true);
		}
	}

	public void OnHoveredOffCard(Card card)
	{
		if (card == _currentlyHighlightedCard)
		{
			HighlightCard(card, false);
			_currentlyHighlightedCard = null;
		}
	}
	
	private void OnLeftMouseReleased()
	{
		GD.Print("CardManager we have released the left mouse");
	}
	
	private void HighlightCard(Card card, bool hovered)
	{
		if (card == null) return;
		
		float targetScaleValue = hovered ? SCALE_HOVERED : SCALE_DEFAULT;
		Vector2 targetScale = new Vector2(targetScaleValue, targetScaleValue);
		
		// Create a Tween to handle the smooth transition
		Tween tween = GetTree().CreateTween();
		// Set transition type to Cubic for a "premium" feel (slow start/end)
		tween.SetTrans(Tween.TransitionType.Cubic);
		tween.SetEase(Tween.EaseType.Out);
		
		// Tween the scale property over TRANSITION_TIME
		tween.TweenProperty(card, "scale", targetScale, TRANSITION_TIME);
	}
	
	//public override void _Input(InputEvent @event)
	//{
		//if(@event is InputEventMouseButton mouseEvent && mouseEvent.ButtonIndex == MouseButton.Left)
		//{
			//if(mouseEvent.Pressed)
			//{
				//var card = CheckForElement(true, COLLISION_MASK_CARD);
				//if (card != null)
				//{
					//_cardBeingDragged = (Card)card;
				//}
			//}
			//else
			//{
				//// when we drop a card, we first have to invalidate its slot
				//if (_cardBeingDragged != null && _cardBeingDragged.currentSlot != null)
				//{
					//// set the state of the slot it was in to invalid
					//_cardBeingDragged.currentSlot.cardInSlot = false;
					//_cardBeingDragged.currentSlot.currentCard = null;
					//
					//// then remove the slot from the card
					//_cardBeingDragged.currentSlot = null;
				//}
//
				//// check if where we are dropping the card is a slot
				//var cardSlot = CheckForElement(false, COLLISION_MASK_CARD_SLOT);
				//if(cardSlot is CardSlot slot && slot.currentCard == null) 
				//{
					//// bind the slot to the card
					//slot.currentCard = _cardBeingDragged;
					//slot.cardInSlot = true;
//
					//// bind the card to the slot
					//_cardBeingDragged.currentSlot = slot;
					//_cardBeingDragged.Position = slot.Position;
					//
					//playerHandReference.RemoveCardFromHand(_cardBeingDragged);
				//}
				//else
				//{
					//playerHandReference.AddCardToHand(_cardBeingDragged);
				//}
				//_cardBeingDragged = null;
			//}
		//}
	//}

	//public Area2D CheckForElement(bool moveCard, int collisionMask)
	//{
		//var gameSpaceState = GetWorld2D().DirectSpaceState;
		//var physicsQueryParameters =  new PhysicsPointQueryParameters2D();
		//physicsQueryParameters.Position = GetGlobalMousePosition();
		//physicsQueryParameters.CollideWithAreas = true;
		//physicsQueryParameters.CollisionMask = (uint)collisionMask;
//
		//var results = gameSpaceState.IntersectPoint(physicsQueryParameters);
		//if (results.Count > 0)
		//{
			//// Sort by Index to ensure we grab the visually "top" card in the scene tree
			//var topCard = results.Cast<Dictionary>().OrderByDescending(h => h["collider"].As<Area2D>().GetIndex()).First();
			//Area2D selectedCard = topCard["collider"].As<Area2D>();
			//if(moveCard)
			//{
				//selectedCard.GetParent().MoveChild(selectedCard, -1);
			//}
			//return selectedCard;
		//}
		//return null;
	//}
	
}
