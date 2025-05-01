using Godot;
using System.Collections.Generic;

public partial class ParticleController : Node2D
{
	public List<GpuParticles2D> particleChildren;
	
	private bool destroy;


	public override void _Ready()
	{
		particleChildren = new List<GpuParticles2D>();

		for (int i =0; i < this.GetChildCount();i++)
        {
            GpuParticles2D localCannon = (GpuParticles2D)this.GetChild(i);           
			particleChildren.Add(localCannon);
        }
		destroy = false;


	}

        public override void _Process(double delta)
        {
            if(destroy && (particleChildren[0].Emitting != true))
			{
				QueueFree();
			}
        }
	
	public void EmitParticles()
	{
		
		foreach (GpuParticles2D child in particleChildren)
		{
			child.Emitting = true;

		}
	}


	public void EmitAndDestroy()
	{
		foreach (GpuParticles2D child in particleChildren)
		{
			child.Emitting = true;
		}
		destroy = true;
	}
}
