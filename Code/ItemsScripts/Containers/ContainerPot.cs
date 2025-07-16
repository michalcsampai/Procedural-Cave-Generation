using Godot;
using System;



public partial class ContainerPot : Container, IDamageable
{
    [Export]
    public float MaxHealth;
    private float currentHealth;

    public override void _Ready()
    {
        base._Ready();


        currentHealth = MaxHealth;
        isOpen = false;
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
        CollisionLayer = 0;
        for (int i = 0; i < contentValue; i++)
        {
            
            PackedScene packedScene = ItemManager.GetItemByName("pistol_ammo");
            var instance = packedScene.Instantiate();
            IItem item = (IItem)instance;
            AddChild(item as Node2D);

            (item as Node2D).Position = size;
            float energy = 200 + rng.RandiRange(-80, 80);

            Vector2 direction = new Vector2(rng.RandfRange(-0.85f, 0.85f), -1);

            item.GiveEnergy(energy, direction);
        }
    }

}