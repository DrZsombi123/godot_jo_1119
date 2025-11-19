using Godot;

public partial class Player : CharacterBody2D
{
	[Export]private float MoveSpeed = 200f;
	
	private void GetInput()
	{
		Vector2 inputDirection = Vector2.Zero;
		
		if (Input.IsActionPressed("ui_right"))
		{
			inputDirection.X +=1;
		}
		Velocity = inputDirection * MoveSpeed;
	} 
	public override void _PhysicsProcess(double delta)
	{
		GetInput();
		MoveAndSlide();
	}
}
