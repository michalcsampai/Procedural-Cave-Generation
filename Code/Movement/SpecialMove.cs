using System;
using Godot;




public abstract class SpecialMove
{
    public float timeToStep = 0.4f;
    public float elapsedTime;

    public Vector2 startPos;
    public Vector2 targetPos;
    public bool active;
    public virtual void SetSpecialMove(Vector2 StartPos, int _orien)
    {
        active = true;
        startPos = StartPos;
    }

    public virtual bool trySpecialMove(Vector2 GlobalPos, int _orien,PhysicsDirectSpaceState2D world, Action callback, int dist)
    {
        return false;
    }
}