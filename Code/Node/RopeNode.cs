using Godot;
using System;


public class RopeNode
{
	private Vector2 position;
	public Vector2 Position
	{
		get => position;
		set
		{
			if (!anchored) position = value;
		}
	}


	public RopeNode previousNode;
	public float segmentLenght;
	public int index = -1;
	public bool isAnchor = false;
	public Vector2 oldPosition;
	private Node2D worldObject;
	private float externalAcceleration;
	private bool anchored;
	private Vector2 direction;





	//Number of iterations for jacobiho aproximation
	private const int NUM_ITERATIONS = 16;


	public RopeNode(Vector2 pos, RopeNode pNode, float segLen, Node2D parent, int i)
	{
		position = pos;
		oldPosition = pos;
		previousNode = pNode;
		segmentLenght = segLen;
		isAnchor = false;
		anchored = false;
		worldObject = parent;
		index = i;

	}

	public RopeNode(Vector2 pos, float segLen, Node2D parent, int i)
	{
		position = pos;
		oldPosition = pos;
		previousNode = null;
		segmentLenght = segLen;
		isAnchor = true;
		anchored = false;
		worldObject = parent;
		index = i;

	}


	public void RopePhysics(Vector2 acceleration, float dampening, float timeStep)
	{
		//VerletIntegration
		Vector2 exVector = direction * externalAcceleration;
		if (isAnchor) acceleration.Y *= 1.3f;

		//create temp pos
		Vector2 tempPos = Position;

		Vector2 newPos = Position + (dampening * (Position - oldPosition) + (acceleration + exVector) * (timeStep * timeStep));

		if (!Collided(this, newPos))
		{
			//if(isAnchor) GD.Print(Position + " " + newPos);
			Position = newPos;
			oldPosition = tempPos;
			RelaxationLoop(false);
		}
		else
		{

			if (!isAnchor)
			{
				//\Todo
				Position -= dampening * (Position - oldPosition) + acceleration * 4 * (timeStep * timeStep);
				externalAcceleration = 0;
				RelaxationLoop(true);
			}
			else
			{
				anchored = true;
			}

		}
		ProccesPowerIn();




	}

	public void RelaxationLoop(bool _collided)
	{
		if (isAnchor) return;

		for (int i = 0; i < NUM_ITERATIONS; i++)
		{

			Vector2 x1 = Position;
			Vector2 x2 = previousNode.Position;
			Vector2 delta = x2 - x1;
			float deltalength = delta.Length();

			float diff = (deltalength - segmentLenght) / deltalength;


			if (!_collided) Position += delta * 0.5f * diff;

			previousNode.Position -= delta * 0.5f * diff;



		}
	}



	public bool Collided(RopeNode node, Vector2 nextPos)
	{
		uint colLayer = (1 << 0);

		Vector2 globalPos = worldObject.ToGlobal(node.Position);

		PhysicsDirectSpaceState2D world = worldObject.GetWorld2D().DirectSpaceState;
		//from previous node
		if (!node.isAnchor)
		{
			var upRaycast = PhysicsRayQueryParameters2D.Create(worldObject.ToGlobal(node.previousNode.Position), globalPos, colLayer);
			var resUp = world.IntersectRay(upRaycast);

			if (resUp.Count > 0)
			{
				//GD.Print("up");

				return true;
			}
		}
		//from previous position
		var oldPosRaycast = PhysicsRayQueryParameters2D.Create(globalPos, worldObject.ToGlobal(nextPos), colLayer);
		//oldPosRaycast.CollisionMask = 1 << 1;
		var resOldPos = world.IntersectRay(oldPosRaycast);

		if (resOldPos.Count > 0)
		{
			//GD.Print(resOldPos.Count);

			//Vector2 penetration = (Vector2)resOldPos["position"];
			//GD.Print("old");


			//node.Position =  worldObject.ToLocal(penetration);
			//node.oldPosition =  worldObject.ToLocal(penetration);
			return true;

		}
		return false;
	}


	public void SetExternalAcceleration(Vector2 _direction, float _power)
	{
		externalAcceleration = _power;
		direction = _direction;

	}


	private void ProccesPowerIn()
	{
		if (Math.Abs(externalAcceleration) < 100) externalAcceleration = 0;
		else externalAcceleration = Mathf.Lerp(externalAcceleration, 0, 0.04f);


	}

	public bool IsAnchored()
	{
		return isAnchor && anchored;
	}

	public void SetAnchor(bool s) { anchored = s; }

}