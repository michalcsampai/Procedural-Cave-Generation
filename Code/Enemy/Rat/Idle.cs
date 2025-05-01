using System;
using Godot;
using FSM;







public class Idle : FSM_State
{
    private MeleeAI fsm;
    private Enemy agent;

    public Idle(MeleeAI _fsm)
    {
        fsm = _fsm;
        agent = fsm.agent;
    }


    public override void UpdateState()
    {
        agent.Animate("Idle");
        ChangeState();
    }

    public override void ChangeState()
    {
        
        if(agent.target != null) fsm.currentState = fsm.chaseState;
    }

}




