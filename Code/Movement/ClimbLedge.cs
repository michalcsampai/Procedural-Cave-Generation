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
        if (!active) return new Vector2(-1, -1);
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
    

    public override bool trySpecialMove(Vector2 GlobalPos, int _orien,PhysicsDirectSpaceState2D world, Action callback, int dist)
    {
        Vector2 startRayPos1 = new Vector2(GlobalPos.X, GlobalPos.Y - 8);
		Vector2 endRayPos1 = new Vector2(GlobalPos.X + (25 * _orien), GlobalPos.Y - 8);

		Vector2 startRayPos2 = new Vector2(GlobalPos.X, GlobalPos.Y - 24);
		Vector2 endRayPos2 = new Vector2(GlobalPos.X + (25 * _orien), GlobalPos.Y - 32);

		var upRaycast = PhysicsRayQueryParameters2D.Create(startRayPos1, endRayPos1);
		var midRaycast = PhysicsRayQueryParameters2D.Create(startRayPos2, endRayPos2);

		upRaycast.CollisionMask = 1;
		midRaycast.CollisionMask = 1;
		var resUp = world.IntersectRay(upRaycast);

		var resMid = world.IntersectRay(midRaycast);


        if (resUp.Count > 0 && resMid.Count == 0)
        {

            callback?.Invoke();
            SetSpecialMove(GlobalPos, _orien);
            return true;
		}

        return false;
    }
}