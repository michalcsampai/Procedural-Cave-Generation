using System;
using FSM;
using System.Collections.Generic;




public class MeleeAI : FiniteStateMachine
{

    public Idle idleState;
    public Chase chaseState;
    public Attack attackState;

    public Enemy agent; 


    public MeleeAI(Enemy _agent)
    {
        agent = _agent;

        FSM_Objects = new Dictionary<string, object>();
        idleState = new Idle(this);
        chaseState = new Chase(this);
        attackState = new Attack(this);

        currentState = idleState;
    }


    public override void UpdateFSM()
    {
        //Godot.GD.Print(currentState);
        currentState.UpdateState();

    }

    protected override bool InitializeBlackBoard()
    {
        return true;
    }
    protected override bool UpdateBlackBoard()
    {
        return true;
    }

}



