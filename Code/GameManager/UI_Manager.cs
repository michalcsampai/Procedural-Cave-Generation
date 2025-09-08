using Godot;
using System;
using System.Linq;

public partial class UI_Manager : CanvasLayer
{
	private GameManager gameManager;
	private ProgressBar healthBar;

	private RichTextLabel AmmoSlot1;
	private RichTextLabel AmmoSlot2;
	private RichTextLabel AmmoSlot3;
	private RichTextLabel PistolSlot;
	private RichTextLabel RifleSlot;
	private RichTextLabel ShotSlot;

	private AnimationPlayer animationPlayer;
	private RichTextLabel UseLabel;
	private RichTextLabel TakeLabel;
	private Label fpsLabel;

	[Signal]
	public delegate void AnimationSignalEventHandler();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		healthBar = FindChild("HealthBar") as ProgressBar;
		AmmoSlot1 = FindChild("AmmoCountSlot1") as RichTextLabel;
		AmmoSlot2 = FindChild("AmmoCountSlot2") as RichTextLabel;
		AmmoSlot3 = FindChild("AmmoCountSlot3") as RichTextLabel;

		PistolSlot = FindChild("PistolCountSlot") as RichTextLabel;
		RifleSlot = FindChild("RifleCountSlot") as RichTextLabel;
		ShotSlot = FindChild("ShotCountSlot") as RichTextLabel;

		UseLabel = FindChild("UseLabel") as RichTextLabel;
		TakeLabel = FindChild("TakeWeaponLabel") as RichTextLabel;
		fpsLabel = FindChild("FPSLabel") as Label;
		animationPlayer = FindChild("AnimationPlayer") as AnimationPlayer;
		UseLabel.Visible = false;
		TakeLabel.Visible = false;

	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		healthBar.MaxValue = gameManager.GetPlayerData().MaxHealth;
		healthBar.Value = gameManager.GetPlayerData().currentHealth;
		fpsLabel.Text = Engine.GetFramesPerSecond().ToString();
		SetAmmoText();
	}


	public void Inicialize(GameManager manager)
	{
		gameManager = manager;
	}

	public void SetAmmoText()
	{
		InventorySystem playerInv = gameManager.GetPlayerData()._invSystem;
		PistolSlot.Text = playerInv.GetAmmoCount(1).ToString();
		RifleSlot.Text = playerInv.GetAmmoCount(2).ToString();
		ShotSlot.Text = playerInv.GetAmmoCount(3).ToString();


		if (playerInv.rightInvSlot.IsActive())
		{
			AmmoSlot1.Visible = true;
			AmmoSlot1.Text = playerInv.GetItemData(1).itemName + "\n"  + CreateAmmoSequence(playerInv.GetItemData(1)._currAmmo); 
		}
		else
		{
			AmmoSlot1.Visible = false;
		}


		if (playerInv.leftInvSlot.IsActive())
		{
			AmmoSlot2.Visible = true;
			AmmoSlot2.Text = playerInv.GetItemData(2).itemName + "\n"  + CreateAmmoSequence(playerInv.GetItemData(2)._currAmmo);
		}
		else
		{
			AmmoSlot2.Visible = false;
		}

		if (playerInv.doubleHandInvSlot.IsActive())
		{
			AmmoSlot3.Visible = true;
			AmmoSlot3.Text = playerInv.GetItemData(3).itemName + "\n"  +CreateAmmoSequence(playerInv.GetItemData(3)._currAmmo);
		}
		else
		{
			AmmoSlot3.Visible = false;
		}

	}


	public void ShowUseLabel(bool active)
	{
		UseLabel.Visible = active;
	}
	public void ShowTakeLabel(string text, string action)
	{
		if (TakeLabel == null) return;
		TakeLabel.Visible = true;
		TakeLabel.Text = action + " " + text;
	}
	public void HideTakeLabel()
	{
		if (TakeLabel == null) return;
		TakeLabel.Visible = false;
	}


	public void PlayAnimation(string s)
	{
		animationPlayer.Play(s);
	}

	public void UI_EventWrapper()
	{
		EmitSignal(SignalName.AnimationSignal);
	}


	private string CreateAmmoSequence(int no)
	{
		string res = "";
		for (int i = 0; i < no; i++)
		{
			res +="I";
		}
		return res;
	}
}
