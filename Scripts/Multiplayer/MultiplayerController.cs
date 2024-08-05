using Godot;
using System;
using System.Net.Security;

public partial class MultiplayerController : Control
{
	[Export]
	private int port = 8910;
	[Export]
	private string address="127.0.0.1";

	private ENetMultiplayerPeer peer;

	// Called when the node enters the scene tree for the first time.
	/// <summary>
	/// On set up les methodes a appeler pour chaque type possible de connexion
	/// </summary>
	public override void _Ready()
	{
		Multiplayer.PeerConnected+= PeerConnected;
		Multiplayer.PeerDisconnected += PeerDisconnected;
		Multiplayer.ConnectedToServer += ConnectedToServer;
		Multiplayer.ConnectionFailed +=ConnectionFailed;
	}
/// <summary>
/// Se lance uniquement cote client et si la connection fais de la merde
/// </summary>
/// <exception cref="NotImplementedException"></exception>
    private void ConnectionFailed()
    {
        GD.Print("Connection Failed");
    }

/// <summary>
/// Se lance quand on reussi a se connecter et tourne uniquement cote client
/// </summary>
/// <exception cref="NotImplementedException"></exception>
    private void ConnectedToServer()
    {
        GD.Print("Connected");
		RpcId(1,"sendPlayerInformation",GetNode<LineEdit>("NameLineEdit").Text,Multiplayer.GetUniqueId());
		addPlayerInItemList();
    }

/// <summary>
/// Se lance quand un joueur se deco et se lance chez tout le monde
/// </summary>
/// <param name="id">id de l'utilisateur qui se deco</param>
/// <exception cref="NotImplementedException"></exception>
/// FAUDRA FAIRE UNE EXCEPTION POUR L'HOST POUR QUE CA KICK TT LE MONDE
    private void PeerDisconnected(long id)
    {
        GD.Print("Player disconnected: "+id.ToString());
    }

/// <summary>
/// Se lance quand un joueur se co et ceci tourne chez tt le monde
/// </summary>
/// <param name="id">id du joueur qui se co</param>
/// <exception cref="NotImplementedException"></exception>
    private void PeerConnected(long id)
    {
        GD.Print("Connection connected: "+id.ToString());
		addPlayerInItemList();

    }



	/// <summary>
	/// Methode qui se lance que on appuie sur le bouton host. On cree un serveur sur le port donnée et le nombre de joueur max 
	/// </summary>
	public void _on_host_button_down()
	{
		peer = new ENetMultiplayerPeer();
		var error = peer.CreateServer(port,4);
		if(error != Error.Ok){
			GD.Print("error cannot host :" +error.ToString());
			return;
		}
		peer.Host.Compress(ENetConnection.CompressionMode.RangeCoder); //On choisi le systeme de compression des packet envoyés

		Multiplayer.MultiplayerPeer=peer;
		GD.Print("Waiting for player ip = "+ address +"  port:"+port);
		sendPlayerInformation(GetNode<LineEdit>("NameLineEdit").Text,1); 
	}

	/// <summary>
	/// Methode qui lorsque on appuie sur join on tente une connexion au serveur
	/// </summary>
	public void _on_join_button_down()
	{
		address =GetNode<LineEdit>("IpLineEdit").Text; 
		port =GetNode<LineEdit>("PortLineEdit").Text.ToInt(); 

		peer = new ENetMultiplayerPeer();
		peer.CreateClient(address,port);

		peer.Host.Compress(ENetConnection.CompressionMode.RangeCoder);
		Multiplayer.MultiplayerPeer=peer;
		GD.Print("Joining game");
	}
	/// <summary>
	/// Methode qui va se lancer quand on clique sur demarrer la partie
	/// </summary>
	public void _on_start_game_button_down(){
		Rpc("startGame");
	}

	/// <summary>
	/// Faut pas se chier dessus ca fais peur mais tkt 
	/// RpcMode.AnyPeer = tt le monde peut appeler
	/// CallLocal=appele en local
	/// TransferMode= la c'est la methodes ou on envois les packets en reliable on les envois en ordre et on verifie que ce sois bon
	/// </summary>
	[Rpc(MultiplayerApi.RpcMode.AnyPeer ,CallLocal =true,TransferMode =MultiplayerPeer.TransferModeEnum.Reliable)]
	private void startGame(){
		foreach(var item in GameManager.players){
			GD.Print(item.Name+ " is playing");
		}
		var scene = ResourceLoader.Load<PackedScene>("res://Scene/TestMultiplayer3D.tscn").Instantiate<Node3D>(); //j'instancie chez tt les joueurs la scene
		GetTree().Root.AddChild(scene);
		this.Hide();//je cache le HUD de connexion
	}

[Rpc(MultiplayerApi.RpcMode.AnyPeer)]
	private void sendPlayerInformation(string name,int id){ 
		PlayerInfo playerInfo=new PlayerInfo(){ //je cree un nouveau joueur
			Name =name,
			Id=id
			
		};
		addPlayerInItemList();
		if(!GameManager.players.Contains(playerInfo)){//on verifie que le joueur sois pas deja la pour eviter les cimetiere indien comme le pc de quentin
			GameManager.players.Add(playerInfo);
		}

		if(Multiplayer.IsServer()){ //si on est le serv on envois au autre joueurs les info du ptit nouveau
			foreach(var item in GameManager.players)
			{
				Rpc("sendPlayerInformation",item.Name,item.Id);
			}
			
		}
	}

	private void addPlayerInItemList()
	{	
	
		 ItemList playerlist=GetNode<ItemList>("PlayerList"); 
		 GD.PrintRaw(playerlist);
		 playerlist.Clear();
		 foreach (var item in GameManager.players)
		 {
			playerlist.AddItem(item.Name,null,true);
		 }
	}


	public void _on_test_co_button_button_down(){
		GetNode<LineEdit>("IpLineEdit").Text="127.0.0.1"; 
		
		GetNode<LineEdit>("PortLineEdit").Text="8910"; 

		GD.Print(GetNode<LineEdit>("PortLineEdit").Text+GetNode<LineEdit>("IpLineEdit").Text);
	}

}
