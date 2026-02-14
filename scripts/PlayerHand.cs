using Godot;
using System.Collections.Generic;
using System;

public partial class PlayerHand : Node2D
{
	const int HAND_COUNT = 3;
	const String CARD_SCENE_PATH = "res://scenes/card.tscn";
	List<Card> playerHand = new List<Card>(); 
	float centerScreenX;
	float CARD_WIDTH = 95.0f ;
	float HAND_POSITION_Y;
	float TRANSITION_TIME = 0.5f;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		centerScreenX = GetViewportRect().Size.X / 2.0f;
		HAND_POSITION_Y = GetViewportRect().Size.Y - 75.0f;
		PackedScene cards = GD.Load<PackedScene>(CARD_SCENE_PATH);
		var cardManager = GetNode<CardManager>("%CardManager");
		
		for(int i = 0; i < HAND_COUNT; i++)
		{
			Card newCard = cards.Instantiate<Card>();
			cardManager.AddChild(newCard);
			AddCardToHand(newCard);
		}
	}
	
	public void AddCardToHand(Card card)
	{
		if (!(playerHand.Contains(card)))
		{
			playerHand.Add(card);
			UpdateHandPositions();
		}
		else
		{
			AnimateCardToPosition(card, card.handPosition);
		}
	}
	
	public void RemoveCardFromHand(Card card)
	{
		if ((playerHand.Contains(card)))
		{
			playerHand.Remove(card);
			UpdateHandPositions();
		}
	}
	
	public void UpdateHandPositions()
	{
		for(int i = 0; i < playerHand.Count; i++)
		{
			// Set positon of card based on index passed in
			var newPosition = new Vector2(CalculateHandPosition(i), HAND_POSITION_Y);
			var card = playerHand[i];
			card.handPosition = newPosition;
			AnimateCardToPosition(card, newPosition);
		}
	}
	
	public float CalculateHandPosition(int index)
	{
		var totalWidth = (playerHand.Count) * CARD_WIDTH;
		var xOffset = centerScreenX + index * CARD_WIDTH - totalWidth / 2.0f;
		return xOffset;
	}
	
	public void AnimateCardToPosition(Card card, Vector2 newPosition)
	{
		// Create a Tween to handle the smooth transition
		Tween tween = GetTree().CreateTween();
		// Set transition type to Cubic for a "premium" feel (slow start/end)
		tween.SetTrans(Tween.TransitionType.Cubic);
		tween.SetEase(Tween.EaseType.Out);
		
		// Tween the scale property over TRANSITION_TIME
		tween.TweenProperty(card, "position", newPosition, TRANSITION_TIME);
	}
	
	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
