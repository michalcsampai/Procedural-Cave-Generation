using Godot;
using System.Collections;
using System.Collections.Generic;
using FSM;
using System.Linq;
using System.Runtime.CompilerServices;
using System;


public partial class SimpleEnemy : Enemy, IDamageable
{

    [Export]
    public int maxHealth;
    public int currentHealth;
    private ParticleController _particleController;
    private Sprite2D _sprite;

    private Area2D _attackArea;
    private CollisionShape2D _collider;
    private FiniteStateMachine AI;


    public override void _Process(double delta)
    {
        base._Process(delta);

        if (isAlive && isActive)
        {
            AI.UpdateFSM();
            CheckHealth();
        }

    }


    public override void Death()
    {
        base.Death();
        //Play death animation
        _particleController.EmitParticles();
        _sprite.Visible = false;
        _collider.Disabled = true;


    }

    public override void Inicialization()
    {
        AI = new MeleeAI(this);
        currentHealth = maxHealth;
        _particleController = FindChild("ParticleController") as ParticleController;
        _sprite = FindChild("Sprite") as Sprite2D;
        _attackArea = FindChild("AttackArea") as Area2D;
        _collider = FindChild("CollisionShape2D") as CollisionShape2D;
    }


    public void GetHit(Vector2 _Position, float _Rotation, int _damage)
    {
        currentHealth -= _damage;
    }
    public override void Animate(string _animation)
    {
        //Play aniamtion
        _animPlayer.Play(_animation);

        //Keep oriented
        if (directionToTarget.X > 0)
        {
            _sprite.Scale = new Vector2(1, 1);
        }
        else
        {
            _sprite.Scale = new Vector2(-1, 1);
        }
    }

    public void DealDamage()
    {
        foreach (Node2D body in _attackArea.GetOverlappingBodies())
        {
            IDamageable damageTarget = (IDamageable)body;
            if (damageTarget != null) damageTarget.GetHit(Vector2.Zero, 0, AttackDamage);
        }
    }
    public void SetExternalAcceleration(float power, Vector2 direction)
    {
            //Todo
    }
    private void CheckHealth()
    {
        if (currentHealth <= 0)
        {
            Death();
        }
    }

}