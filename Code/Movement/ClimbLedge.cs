using System;
using Godot;



public class ClimbLedge : SpecialMove
{

    public ClimbLedge(float _time)
    {
        timeToStep = _time;
    }
     public Vector2 UpdatePosition(float delta)
    {
        if(!active) return new Vector2(-1,-1);
        // Increment the elapsed time
        elapsedTime += delta;

        // Calculate the lerp factor
        float t = elapsedTime / timeToStep;

        // Lerp the position
        Vector2 _globalPosition = startPos.Lerp(targetPos, t);

        // Stop lerping when the duration has elapsed
        if (elapsedTime >= timeToStep)
        {
            elapsedTime = 0;
            active = false;
            
        }

        return _globalPosition;

    }
}