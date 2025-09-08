using Godot;
using System.Collections;
using System.Collections.Generic;
using FSM;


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
        centerPos = new Vector2(0, -38);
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
    public void SetExternalAcceleration(float power, Vector2 direction)
    {
        Vector2 exAtt = direction.DirectionTo(ToGlobal(centerPos)) * power;
		externalAcceleration = new Vector2(exAtt.X, exAtt.Y / 10);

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

            (b as bodyPart).SetExternalAcc += SetExternalAcceleration;
        }
    }
    public void CheckBodyParts()
    {
        //Check Bodyparts
        foreach (bodyPart _bodyPart in bodyParts)
        {
            if (_bodyPart.lastDirectionHit == Vector2.Zero)
            {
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
            if (damageTarget != null)
            {
                damageTarget.GetHit(Vector2.Zero, 0, AttackDamage);
                damageTarget.SetExternalAcceleration(AttackPower, GlobalPosition);
                SetExternalAcceleration(AttackPower,GlobalPosition);
            }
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