using Godot;
using System;

public partial class UI_Manager : CanvasLayer
{
	private GameManager gameManager;
	private ProgressBar healthBar;

	private RichTextLabel AmmoSlot1;
	private RichTextLabel AmmoSlot2;
	private RichTextLabel AmmoSlot3;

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
		if (gameManager.GetPlayerData()._invSystem.rightInvSlot.IsActive())
		{
			AmmoSlot1.Visible = true;
			AmmoSlot1.Text = gameManager.GetPlayerData()._invSystem.GetItemData(1)._currAmmo.ToString() + "/" +
								gameManager.GetPlayerData()._invSystem.GetAmmoCount(gameManager.GetPlayerData()._invSystem.GetItemData(1).ammoType);
		}
		else
		{
			AmmoSlot1.Visible = false;
		}


		if (gameManager.GetPlayerData()._invSystem.leftInvSlot.IsActive())
		{
			AmmoSlot2.Visible = true;
			AmmoSlot2.Text = gameManager.GetPlayerData()._invSystem.GetItemData(2)._currAmmo.ToString() + "/" +
								gameManager.GetPlayerData()._invSystem.GetAmmoCount(gameManager.GetPlayerData()._invSystem.GetItemData(2).ammoType);
		}
		else
		{
			AmmoSlot2.Visible = false;
		}

		if (gameManager.GetPlayerData()._invSystem.doubleHandInvSlot.IsActive())
		{
			AmmoSlot3.Visible = true;
			AmmoSlot3.Text = gameManager.GetPlayerData()._invSystem.GetItemData(3)._currAmmo.ToString() + "/" +
								gameManager.GetPlayerData()._invSystem.GetAmmoCount(gameManager.GetPlayerData()._invSystem.GetItemData(3).ammoType);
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

}
