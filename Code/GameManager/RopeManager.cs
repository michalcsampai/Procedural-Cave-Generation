using Godot;
using Godot.Collections;
using System;
using System.Collections.Generic;




public class RopeManager
{
    //private List<Rope2D> ropeList;
    private Array<Node> ropeList;

    public RopeManager(Array<Node> ropes)
    {
        ropeList = ropes;
    }


    public Rope2D CheckProximity(Vector2 position, float distanceToGrapple)
    {
        foreach(Rope2D rope in ropeList)
        {
            if(rope.active && rope.isAnchored)
            {
                foreach(Vector2 pos in rope.GetRopeNodesPosition())
                {
                    if(position.DistanceTo(pos) < distanceToGrapple)
                    {
                        return rope;
                    }
                }
            }
        }


        return null;
    }

}