using Godot;
using System;
using System.Collections.Generic;

public partial class GameManager : Node
{	
	/// <summary>
	/// Fichier de base pour lancer une game ou faire un mode de jeu
	/// </summary>
	public static List<PlayerInfo> players=new List<PlayerInfo>(); //Liste des joueurs
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
