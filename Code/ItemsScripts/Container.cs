using Godot;
using System;




public partial class Container : StaticBody2D, IDamageable
{
    [Export]
    public float MaxHealth;
    [Export]
    public int ammo;

    [Export]
    public Vector2I size;

    public bool isOpen;
    private float currentHealth;

    private AnimationPlayer animationPlayer;


    public override void _Ready()
    {
        currentHealth = MaxHealth;
        isOpen = false;

        animationPlayer = (AnimationPlayer)FindChild("AnimationPlayer");
    }

    public override void _Process(double delta)
    {
        if (!isOpen && currentHealth <= 0)
        {
            Destruction(); 
        }
	}


    public void GetHit(Vector2 _Position, float _Rotation, int _damage)
    {
        currentHealth -= _damage;
        animationPlayer.Play("hit");

    }


    public void SetExternalAcceleration(float power, Vector2 direction)
    {
        //Todo
    }

    public void Destruction()
    {
        RandomNumberGenerator rng = new RandomNumberGenerator();

        animationPlayer.Play("destroy");
        isOpen = true;
        for (int i = 0; i < ammo; i++)
        {
            PackedScene packedScene = ItemManager.GetItemByName("pistol_ammo");
            var instance = packedScene.Instantiate();
            IItem item = (IItem)instance;
            AddChild(item as Node2D);

            (item as Node2D).Position = size;
            float energy = 200 + rng.RandiRange(-80, 80);

            Vector2 direction = new Vector2(rng.RandfRange(-0.85f,0.85f), -1);

            item.GiveEnergy(energy, direction);
        }
    }
}