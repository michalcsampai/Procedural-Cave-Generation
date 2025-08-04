using Godot;
using System;
using System.Linq;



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
        GetItems();
    }

}