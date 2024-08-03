using Godot;
using System;

public partial class SceneManagerTestMultiplayer3D : Node3D
{
	/// <summary>
	/// Classe qui permet de setup une game de base sur une map en faisant une liste des joueurs et les spawn points
	/// </summary>
	[Export]
	private PackedScene playerScene;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		int index=0;
		foreach(var item in GameManager.players)
		{
			Player currentPlayer = playerScene.Instantiate<Player>(); //on cree un joueur sur la scene
			currentPlayer.Name=item.Id.ToString(); //on donne l'id du joueurs comme nom dans la scene
			currentPlayer.SetUpPlayerName(item.Name); //On donne le nom pour le label3d du joueur
			AddChild(currentPlayer);//on ajoute en enfant a la scene le nouveau joueur
			foreach( Node3D spawnPoint in GetTree().GetNodesInGroup("PlayerSpawnPoints")) //on fait spawn le joueur a l'un des points d'apparition a verifier a plus de 2 joueurs
			{
				if(int.Parse(spawnPoint.Name) == index){
					currentPlayer.GlobalPosition=spawnPoint.GlobalPosition;
				}
			}
		index++;
		}
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}
}
