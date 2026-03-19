using Godot;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Net.Security;
using System.Runtime.CompilerServices;

public partial class MultiplayerController : Control
{
	[Export]
	private int port = 8910;
	[Export]
	private string address = "127.0.0.1";

	private Label errorLab;
	private ENetMultiplayerPeer peer;
	private List<PlayerInfo> privatePLayer = new List<PlayerInfo>();

	// Called when the node enters the scene tree for the first time.
	/// <summary>
	/// On set up les methodes a appeler pour chaque type possible de connexion
	/// </summary>
	public override void _Ready()
	{
		errorLab = GetNode<Label>("ErrorLabel");
		Multiplayer.PeerConnected += PeerConnected;
		Multiplayer.PeerDisconnected += PeerDisconnected;
		Multiplayer.ConnectedToServer += ConnectedToServer;
		Multiplayer.ConnectionFailed += ConnectionFailed;
	}
	/// <summary>
	/// Se lance uniquement cote client et si la connection fais de la merde
	/// </summary>
	/// <exception cref="NotImplementedException"></exception>
	private void ConnectionFailed()
	{
		GD.Print("Connection Failed");
		errorLab.Text = "Error connection failed";

	}

	/// <summary>
	/// Se lance quand on reussi a se connecter et tourne uniquement cote client
	/// </summary>
	/// <exception cref="NotImplementedException"></exception>
	private void ConnectedToServer()
	{
		GD.Print("Connected");
		RpcId(1, "sendPlayerInformation",verifName( GetNode<LineEdit>("NameLineEdit").Text), Multiplayer.GetUniqueId(), "server");
		addPlayerInItemList();
		errorLab.Text = "Connected to server";

	}

	private string verifName(string name)
	{
		if(name == "")
		{
			name = "Banana" + Multiplayer.GetUniqueId();
		}
		return name;
	}

	/// <summary>
	/// Se lance quand un joueur se deco et se lance chez tout le monde
	/// </summary>
	/// <param name="id">id de l'utilisateur qui se deco</param>
	/// <exception cref="NotImplementedException"></exception>
	/// FAUDRA FAIRE UNE EXCEPTION POUR L'HOST POUR QUE CA KICK TT LE MONDE
	private void PeerDisconnected(long id)
	{
		GD.Print("Player disconnected: " + id.ToString());
		errorLab.Text = id.ToString() + " Disconnected from server";
		if (id.ToString() == "1")
		{
			// Si l'hôte se déconnecte, informer tous les clients de se déconnecter aussi
			ReturnToMenu();
		}
		else
		{
			GD.Print("Player " + id.ToString() + " has disconnected.");
			errorLab.Text = "Player " + id.ToString() + " has disconnected.";
			 // Supprimer le joueur de la liste des joueurs
			GameManager.players.RemoveAll(player => player.Id == id);
			addPlayerInItemList(); // Mettre à jour la liste des joueurs dans l'interface utilisateur

		}
	}

	/// <summary>
	/// Se lance quand un joueur se co et ceci tourne chez tt le monde
	/// </summary>
	/// <param name="id">id du joueur qui se co</param>
	/// <exception cref="NotImplementedException"></exception>
	private void PeerConnected(long id)
	{
		GD.Print("Connection connected: " + id.ToString());

	}



	/// <summary>
	/// Methode qui se lance que on appuie sur le bouton host. On cree un serveur sur le port donnée et le nombre de joueur max 
	/// </summary>
	public void _on_host_button_down()
	{
		peer = new ENetMultiplayerPeer();
		var error = peer.CreateServer(port, 4);
		if (error != Error.Ok)
		{
			GD.Print("error cannot host :" + error.ToString());
			return;
		}
		peer.Host.Compress(ENetConnection.CompressionMode.RangeCoder); //On choisi le systeme de compression des packet envoyés

		Multiplayer.MultiplayerPeer = peer;
		GD.Print("Waiting for player ip = " + address + "  port:" + port);
		sendPlayerInformation(verifName(GetNode<LineEdit>("NameLineEdit").Text), 1, "create");
		GetNode<LineEdit>("IpLineEdit").Hide();
		GetNode<LineEdit>("PortLineEdit").Hide();
		GetNode<Button>("Join").Hide();


	}

	/// <summary>
	/// Methode qui lorsque on appuie sur join on tente une connexion au serveur
	/// </summary>
	public void _on_join_button_down()
	{
		address = GetNode<LineEdit>("IpLineEdit").Text;
		port = GetNode<LineEdit>("PortLineEdit").Text.ToInt();

		peer = new ENetMultiplayerPeer();
		peer.CreateClient(address, port);

		peer.Host.Compress(ENetConnection.CompressionMode.RangeCoder);
		Multiplayer.MultiplayerPeer = peer;
		GD.Print("Joining game");
		GetNode<LineEdit>("IpLineEdit").Hide();
		GetNode<LineEdit>("PortLineEdit").Hide();
		GetNode<Button>("Host").Hide();


	}
	/// <summary>
	/// Methode qui va se lancer quand on clique sur demarrer la partie
	/// </summary>
	public void _on_start_game_button_down()
	{
		Rpc("startGame");
		Rpc("HideController");
	}

	/// <summary>
	/// Faut pas se chier dessus ca fais peur mais tkt 
	/// RpcMode.AnyPeer = tt le monde peut appeler
	/// CallLocal=appele en local
	/// TransferMode= la c'est la methodes ou on envois les packets en reliable on les envois en ordre et on verifie que ce sois bon
	/// </summary>
	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
	private void startGame()
	{
		foreach (var item in GameManager.players)
		{
			GD.Print(item.Name + " is playing");
		}
		var scene = ResourceLoader.Load<PackedScene>("res://Scene/TestMultiplayer3D.tscn").Instantiate<Node3D>(); //j'instancie chez tt les joueurs la scene
	
		GetTree().Root.AddChild(scene);

		
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer)]
	private void sendPlayerInformation(string name, int id, string func)
	{
		PlayerInfo playerInfo = new PlayerInfo()
		{ //je cree un nouveau joueur
			Name = name,
			Id = id
		};

		if (func == "create" && Multiplayer.IsServer())
		{
			GameManager.players.Add(playerInfo);
		}

		if (func == "marabout" && !Multiplayer.IsServer())
		{//on verifie que le joueur sois pas deja la pour eviter les cimetiere indien comme le pc de quentin
			privatePLayer.Add(playerInfo);
		}

		if (func == "marabout" && Multiplayer.IsServer() && !GameManager.players.Contains(playerInfo))
		{
			GameManager.players.Add(playerInfo);
		}

		if (func == "valider" && !Multiplayer.IsServer())
		{
			GD.Print(privatePLayer);
			GameManager.players.Clear();
			foreach (PlayerInfo player in privatePLayer)
			{
				GameManager.players.Add(player);
			}
			privatePLayer.Clear();
		}

		if (Multiplayer.IsServer() && func == "server")
		{ //si on est le serv on envois au autre joueurs les info du ptit nouveau
			GameManager.players.Add(playerInfo);
			foreach (var item in GameManager.players)
			{
				Rpc("sendPlayerInformation", item.Name, item.Id, "marabout");
			}
			Rpc("sendPlayerInformation", "0", "0", "valider");
		}
		addPlayerInItemList();
	}


	private void ReturnToMenu()
	{

		// Charger la scène du menu pour tous les joueurs
		var menuScene = ResourceLoader.Load<PackedScene>("res://Scene/HudConnectionMultiplayer.tscn").Instantiate();
		GetTree().Root.AddChild(menuScene);
		GameManager.players.Clear();

		this.QueueFree(); // Supprime l'ancienne scène
	}

	private void addPlayerInItemList()
	{
		ItemList playerlist = GetNode<ItemList>("PlayerList");

		// Utiliser un HashSet pour éliminer les doublons
		HashSet<PlayerInfo> listToPrintInItem = new HashSet<PlayerInfo>();

		foreach (var element in GameManager.players)
		{
			listToPrintInItem.Add(element);  // HashSet ne permet pas les doublons
		}

		GD.PrintRaw("List to print item: " + string.Join(", ", listToPrintInItem));

		// Vider la liste des items dans l'UI
		playerlist.Clear();

		// Ajouter les éléments uniques dans la liste UI
		foreach (var item in listToPrintInItem)
		{
			playerlist.AddItem(item.Name, null, true);
		}
	}


	public void _on_test_co_button_button_down()
	{
		GetNode<LineEdit>("IpLineEdit").Text = "127.0.0.1";


		GetNode<LineEdit>("PortLineEdit").Text = "8910";

		GD.Print(GetNode<LineEdit>("PortLineEdit").Text + GetNode<LineEdit>("IpLineEdit").Text);

		

	}


	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventKey eventKey)
		{
			if (eventKey.Pressed && eventKey.Keycode == Key.F)
			{
				Seeallplayer();
			}


			if (eventKey.Pressed && eventKey.Keycode == Key.C)
			{
				ItemList playerlist = GetNode<ItemList>("PlayerList");
				playerlist.Clear();
				addPlayerInItemList();
			}
		}
	}


	private void Seeallplayer()
	{
		foreach (var item in GameManager.players)
		{
			GD.Print(item.Name, item.Id);
		};
	}

	[Rpc(MultiplayerApi.RpcMode.AnyPeer, CallLocal = true)]
	private void HideController()
	{
		Hide();
	}
	

}
