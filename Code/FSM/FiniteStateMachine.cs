using Godot;
using System;
using System.Collections.Generic;


namespace FSM
{


    public abstract class FiniteStateMachine
    {
        public Dictionary<string, object> FSM_Objects { get; set; }


        public FSM_State currentState;
        public virtual void UpdateFSM()
        {
        }

        protected abstract bool InitializeBlackBoard();
        protected abstract bool UpdateBlackBoard();

    }


}
