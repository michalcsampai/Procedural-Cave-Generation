using Godot;
using System;


public partial class DoubleShotgun : Gun
{
    [Export]
    int numberOfPelets = 5;
    [Export]
    float spread = 0.0f;


public override void Shoot()
    {
        RandomNumberGenerator rng = new RandomNumberGenerator();
        if (isReloading) return;
        //if no bullets found
        if (_empty)
        {
            //play click sound
            return;

        }


        //audio.Play();
        _currAmmo--;
        var gunShot = gunParticles.Instantiate();
        var flashIns = flashParticles.Instantiate();

        ParticleController gunShotParticles = (ParticleController)gunShot;
        Node2D flashNode = flashIns as Node2D;
        world.AddChild(gunShotParticles);
        world.AddChild(flashNode);

        gunShotParticles.Rotation = firePointPosition.GlobalRotation;
        gunShotParticles.Position = firePointPosition.GlobalPosition;

        flashNode.Rotation = firePointPosition.GlobalRotation;
        flashNode.Position = firePointPosition.GlobalPosition;

        gunShotParticles.EmitAndDestroy();

        for (int i = 0; i < numberOfPelets; i++)
        {
            float r = rng.RandfRange(-spread, spread);
            var instace = bullet.Instantiate();


            Bullet ball = (Bullet)instace;

            world.AddChild(instace);
            ball.Position = firePointPosition.GlobalPosition;
            ball.Rotation = firePointPosition.GlobalRotation;
            ball.RotationDegrees += r;

            ball.Inicialization(damage);

        }
        EmitSignal(SignalName.ShootEvent, power * 100, GlobalPosition);
        SignalBus.Instance.EmitSignal(SignalBus.SignalName.InduceStress, power);
    }

}