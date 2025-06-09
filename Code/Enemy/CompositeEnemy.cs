using Godot;
using System.Collections;
using System.Collections.Generic;
using FSM;
using System.Runtime.CompilerServices;


public partial class CompositeEnemy : Enemy
{


    private List<bodyPart> bodyParts;

    private FiniteStateMachine AI;

    private Area2D _attackArea;
    private Node2D _mainBody;


    public override void _Ready()
    {
        base._Ready();

        Inicialization();
    }

    public override void _Process(double delta)
    {
        base._Process(delta);

        if (isAlive && isActive)
        {
            AI.UpdateFSM();
            CheckBodyParts();

        }
    }

    public override void Animate(string _animation)
    {
        if (_animation == "STOP")
        {
            _animPlayer.Stop();
            return;
        }

        _animPlayer.Play(_animation);

        if (directionToTarget.X > 0)
        {
            _mainBody.Scale = new Vector2(-1, 1);
        }
        else
        {
            _mainBody.Scale = new Vector2(1, 1);
        }
    }
    public override void Inicialization()
    {

        bodyParts = new List<bodyPart>();
        _mainBody = FindChild("AnimationAnchor") as Node2D;
        _attackArea = FindChild("AttackArea") as Area2D;
        foreach (Node b in FindChildren("*Body"))
        {
            AI = new MeleeAI(this);
            bodyParts.Add(b as bodyPart);
        }
    }
    public void CheckBodyParts()
    {

        //Check Bodyparts
        foreach (bodyPart _bodyPart in bodyParts)
        {

            if (_bodyPart.lastDirectionHit == Vector2.Zero)
            {
                externalAcceleration = _bodyPart.lastDirectionHit*3000;
                _bodyPart.lastDirectionHit = Vector2.Zero;
            }
            if (_bodyPart.isCore && _bodyPart.currentHealth <= 0)
            {

                Death();
            }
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


    public override void Death()
    {
        base.Death();
        foreach (bodyPart b in bodyParts)
        {
            b.Destroy();
        }
    }
}