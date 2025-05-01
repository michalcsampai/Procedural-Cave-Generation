using System;
using Godot;
using FSM;





public class Attack : FSM_State
{
    private MeleeAI fsm;
    private Enemy agent;

    private bool _attacked;

    public Attack(MeleeAI _fsm)
    {
        fsm = _fsm;
        agent = fsm.agent;

    }


    public override void UpdateState()
    {
        agent.inputDirection = Vector2I.Zero;
        agent.Animate("Attack");


        ChangeState();
    }

    public override void ChangeState()
    {
        if (agent.target == null)
        {
            fsm.currentState = fsm.idleState;
        }
        else if (agent.GlobalPosition.DistanceTo(agent.target.GlobalPosition) > agent.AttackDistance)
        {
            fsm.currentState = fsm.chaseState;
        }

    }

}




