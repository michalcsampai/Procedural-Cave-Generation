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
        ParticleController gunShotParticles = (ParticleController)gunShot;
        world.AddChild(gunShotParticles);

        gunShotParticles.Rotation = firePointPosition.GlobalRotation;
        gunShotParticles.EmitAndDestroy();

        for (int i = 0; i < numberOfPelets; i++)
        {
            float r =rng.RandfRange(-spread, spread);
            var instace = bullet.Instantiate();
            gunShotParticles.Position = firePointPosition.GlobalPosition;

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