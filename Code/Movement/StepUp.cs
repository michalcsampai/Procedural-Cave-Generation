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
		Vector2 endRayPos1 = new Vector2(GlobalPos.X + (dist * _orien), GlobalPos.Y - 8);

		Vector2 startRayPos2 = new Vector2(GlobalPos.X, GlobalPos.Y - 24);
		Vector2 endRayPos2 = new Vector2(GlobalPos.X + (dist * _orien), GlobalPos.Y - 32);

        Vector2 startRayPos3 = new Vector2(GlobalPos.X, GlobalPos.Y - 56);
		Vector2 endRayPos3 = new Vector2(GlobalPos.X + (dist * _orien), GlobalPos.Y - 72);



        var upRaycast = PhysicsRayQueryParameters2D.Create(startRayPos1, endRayPos1);
		var midRaycast = PhysicsRayQueryParameters2D.Create(startRayPos2, endRayPos2);
        var upDiaRaycast = PhysicsRayQueryParameters2D.Create(startRayPos3, endRayPos3);

		upRaycast.CollisionMask = 1;
		midRaycast.CollisionMask = 1;
        upDiaRaycast.CollisionMask = 1;
		var resUp = world.IntersectRay(upRaycast);

		var resMid = world.IntersectRay(midRaycast);
        var resDia = world.IntersectRay(upDiaRaycast);


        if (resUp.Count > 0 && resMid.Count == 0 && resDia.Count == 0)
        {

            callback?.Invoke();
            SetSpecialMove(GlobalPos, _orien);
            return true;
        }

        return false;
    }



}