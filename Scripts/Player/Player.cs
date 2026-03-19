using Godot;
using System;
using System.Reflection.Metadata;
using System.Security.Cryptography;

public partial class Player : CharacterBody3D
{
	public const float Speed = 5.0f;
	public const float JumpVelocity = 4.5f;
	public Node3D Head;
	public Camera3D Eyes;

	public Marker3D MarkerHand;
	public ShapeCast3D Interaction;

	public Control PlayerMenu;
	public Button ExitGameButton;
	public GodotObject PickedObject;
	private int PullPower=4;
	// Get the gravity from the project settings to be synced with RigidBody nodes.
	public float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
	public float VerticalSens = 0.25f;
	public float HorizontalSens = 0.01f;
	
	public override void _Ready()
	{
		Head = FindChild("Head", true, false) as Node3D;
		Eyes = Head.FindChild("Camera3D", true, false) as Camera3D;
		MarkerHand = FindChild("MarkerHand", true, false) as Marker3D;
		Interaction = FindChild("Interaction", true, false) as ShapeCast3D;
		PlayerMenu = FindChild("PlayerMenu", true, false) as Control;
	
		GetNode<MultiplayerSynchronizer>("MultiplayerSynchronizer").SetMultiplayerAuthority(int.Parse(Name));
	
		
		Input.MouseMode = Input.MouseModeEnum.Captured;
  		if (GetNode<MultiplayerSynchronizer>("MultiplayerSynchronizer").GetMultiplayerAuthority() == Multiplayer.GetUniqueId())
		{
			Eyes.Current = true;
		}
		else
		{
			Eyes.Current = false;
		}


		PlayerMenu.Visible = false;
	}

	//Refresh every frame
	public override void _PhysicsProcess(double delta)
	{
		
		//Permet d'eviter le controle des mouvements des autres joueurs
		if(GetNode<MultiplayerSynchronizer>("MultiplayerSynchronizer").GetMultiplayerAuthority()==Multiplayer.GetUniqueId()){
		

		Vector3 velocity = Velocity;

		// Add the gravity.
		if (!IsOnFloor())
			velocity.Y -= gravity * (float)delta;

		// Handle Jump.
		if (Input.IsActionJustPressed("jump") && IsOnFloor())
			velocity.Y = JumpVelocity;

		// Get the input direction and handle the movement/deceleration.
		// As good practice, you should replace UI actions with custom gameplay actions.
		Vector2 inputDir = Input.GetVector("left", "right", "up", "down");
		Vector3 direction = (Transform.Basis * new Vector3(inputDir.X, 0, inputDir.Y)).Normalized();
		if (direction != Vector3.Zero)
		{
			velocity.X = direction.X * Speed;
			velocity.Z = direction.Z * Speed;
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			velocity.Z = Mathf.MoveToward(Velocity.Z, 0, Speed);
		}

		Velocity = velocity;
		MoveAndSlide();}



		if(PickedObject != null && PickedObject is RigidBody3D rigidBody)
		{
			var targetPosition = MarkerHand.GlobalTransform.Origin;
			var objectPosition = rigidBody.GlobalTransform.Origin;

			Vector3 direction = targetPosition - objectPosition;
	

	rigidBody.LinearVelocity = direction * PullPower;
		}

		bool isMenuOpen = PlayerMenu.Visible;
		if(Input.IsActionJustPressed("menu"))
		{
			PlayerMenu.Visible = !isMenuOpen;
			Input.MouseMode = isMenuOpen ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
		}
	

	}

	public override void _UnhandledInput(InputEvent @event)
	{
		if (@event is InputEventMouseMotion mouseMotion)
		{
			RotateY(-mouseMotion.Relative.X * HorizontalSens);
			Vector3 CamRotation = Eyes.RotationDegrees;
			CamRotation.X -= mouseMotion.Relative.Y * VerticalSens;
			CamRotation.X = Mathf.Clamp(CamRotation.X, -60, 40);
			Eyes.RotationDegrees = CamRotation;
		}
		if (@event is InputEventJoypadMotion joymotion)
		{
			if (joymotion.Axis == JoyAxis.RightX || joymotion.Axis == JoyAxis.RightY)
			{
				float Xaxis = Input.GetJoyAxis(0, JoyAxis.RightX);
				float Yaxis = Input.GetJoyAxis(0, JoyAxis.RightY);
				RotateY(-Xaxis * HorizontalSens);
				Vector3 CamRotation = Eyes.RotationDegrees;
				CamRotation.X -= Yaxis * VerticalSens;
				CamRotation.X = Mathf.Clamp(CamRotation.X, -60, 40);
				Eyes.RotationDegrees = CamRotation;
			}
		}

		if(Input.IsActionJustPressed("action"))
		{
			Interact();
		}

	
	}


public void Interact()
{	
    if (Interaction.IsColliding())
    {
        var collider = Interaction.GetCollider(0) as Node;

        if (collider == null)
            return;

        // Remonter au node principal si besoin
        var interactible = collider.GetNodeOrNull<Node>("InteractibleComponent")
                           ?? collider.GetParent()?.GetNodeOrNull<Node>("InteractibleComponent");
;
		GD.Print(interactible);
        if (interactible != null && interactible != this)
        {
             interactible.Call("interact_with");
        }
    }

}





	//Change le label pour afficher le nom inscrit par le joueur
	public void SetUpPlayerName(string Name){
		GetNode<Label3D>("PlayerName").Text=Name;
		
	}





	public void _on_exit_button_pressed()
	{
		if (Multiplayer.MultiplayerPeer != null)
	{
		Multiplayer.MultiplayerPeer.Close();
		Multiplayer.MultiplayerPeer = null;
	}

	GetTree().ChangeSceneToFile("res://Scene/HudConnectionMultiplayer.tscn");
	}
}
