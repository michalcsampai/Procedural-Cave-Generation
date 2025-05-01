using System;
using Godot;
using FSM;
using System.Runtime;







public class Chase : FSM_State
{
    private MeleeAI fsm;
    private Enemy agent;

    public Chase(MeleeAI _player)
    {
        fsm = _player;
        agent = fsm.agent;
    }


    public override void UpdateState()
    {

        agent.directionToTarget = agent.GlobalPosition.DirectionTo(agent.target.GlobalPosition);
        if(agent.directionToTarget.X > 0)
        {
            agent.inputDirection.X = 1;
            
        }
        else
        {
            agent.inputDirection.X = -1;
        }
        agent.Animate("Walk");



        ChangeState();
    }

    public override void ChangeState()
    {
        if (agent.target == null)
        {
            fsm.currentState = fsm.idleState;
        }
        else if (agent.GlobalPosition.DistanceTo(agent.target.GlobalPosition) < agent.AttackDistance)
        {
            fsm.currentState = fsm.attackState;
        }
    }

}




