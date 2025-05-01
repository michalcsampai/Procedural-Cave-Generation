using System;
using Godot;



public class StepUp : SpecialMove
{

    public StepUp(float _time)
    {
        timeToStep = _time;
    }


    public override void SetSpecialMove(Vector2 StartPos, int _orien)
    {
    
        base.SetSpecialMove(StartPos, _orien);
        targetPos = new Vector2(startPos.X + 5 * _orien, startPos.Y - 16);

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