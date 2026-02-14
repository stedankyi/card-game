using Godot;
using System;
using System.Collections.Generic;

public partial class Deck : Area2D
{
	Stack<String> playerDeck = new Stack<string>(new[] { "Knight", "Archer", "Demon" }); // change to the 52 cards
	const String CARD_SCENE_PATH = "res://scenes/card.tscn";
	PackedScene cardScene;
	CardManager cardManager;
	PlayerHand playerHand;
	CollisionShape2D deckCollision;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		cardScene = GD.Load<PackedScene>(CARD_SCENE_PATH);
		playerHand = GetNode<PlayerHand>("%PlayerHand");
		cardManager = GetNode<CardManager>("%CardManager");
		deckCollision = GetNode<CollisionShape2D>("CollisionShape2D");
	}

	public void DrawCard()
	{
		GD.Print("Draw Card!");
		if (playerDeck.Count != 0)
		{
			// disable the deck, I have to do it visually not disappear it
			var cardDrawn = playerDeck.Pop();
			var newCard = cardScene.Instantiate();
			cardManager.AddChild(newCard);
			newCard.Name = cardDrawn;
			playerHand.AddCardToHand((Card)newCard);
			return;
		}
		
		deckCollision.Disabled = true;
	}
}
