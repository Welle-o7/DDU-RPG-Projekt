using Godot;
using System;

public partial class Combat : Node2D
{
	private ProgressBar PlayerHealthBar;
	private ProgressBar EnemyHealthBar;

	[Export]
	public int PlayerHealth = 100;
	[Export]
	public int EnemyHealth = 100;
    public override void _Ready()
	{
		PlayerHealthBar = GetNode<ProgressBar>("%PlayerHealthBar");
        EnemyHealthBar = GetNode<ProgressBar>("%EnemyHealthBar");

		PlayerHealthBar.MaxValue = PlayerHealth;
        EnemyHealthBar.MaxValue = EnemyHealth;
		
		PlayerHealthBar.Value = PlayerHealth;
        EnemyHealthBar.Value = EnemyHealth;
    }


}
