using Godot;
using System;




public partial class Bullet : CharacterBody2D
{

    public int damage;
    public float bulletSpeed = 1600f;

    public override void _Ready()
    {

    }
    public override void _PhysicsProcess(double delta)
    {
        for (int i = 0; i < GetSlideCollisionCount(); i++)
        {
            KinematicCollision2D collision = GetSlideCollision(i);
            PhysicsBody2D obj = collision.GetCollider() as PhysicsBody2D;

            // If the object exists (not null)
            if (obj != null)
            {
                
                //Get collision Layer
                uint collisionLayer = obj.CollisionLayer;


                // Check specific layers (e.g., layer 1, layer 2, etc.)
                // You can replace 1u with the layer number you are checking
                if ((collisionLayer & (1u << 0)) != 0) // Layer 1
                {
                    //D.Print("Collided with an object on layer 1");
                    QueueFree();
                }
                else if ((collisionLayer & (1u << 2)) != 0) // EnemyHit
                {
                    IDamageable part = (IDamageable)obj;
                    part.GetHit(collision.GetPosition(), GlobalRotation, damage);

                    //TODO
                    part.SetExternalAcceleration(500,collision.GetPosition());
                }


            }
            QueueFree();


        }
        MoveAndSlide();
    }
    public void Inicialization(int _damage)
    {
        damage = _damage;
        Velocity = -Transform.X * bulletSpeed;
    }

}
