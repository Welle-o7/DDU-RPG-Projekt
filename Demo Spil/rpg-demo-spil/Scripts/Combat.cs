using Godot;
using System;

public partial class Combat : Node2D
{
	private ProgressBar PlayerHealthBar;
	private ProgressBar EnemyHealthBar;
	private Timer EnemyTurnTimer;
    private UIControl UIScript;


    [Export]
	public int PlayerHealth = 100;
	[Export]
	public int EnemyHealth = 100;
    public override void _Ready()
	{
        UIScript = GetNode<UIControl>("%UIControl");
		PlayerHealthBar = GetNode<ProgressBar>("%PlayerHealthBar");
        EnemyHealthBar = GetNode<ProgressBar>("%EnemyHealthBar");
        EnemyTurnTimer = GetNode<Timer>("EnemyAttackDelay");

        PlayerHealthBar.MaxValue = PlayerHealth;
        EnemyHealthBar.MaxValue = EnemyHealth;
		
		PlayerHealthBar.Value = PlayerHealth;
        EnemyHealthBar.Value = EnemyHealth;
    }


    public async void StartEnemyTurn()
	{
       EnemyTurnTimer.Start();
        GD.Print("Timer Start");

    }

    private void OnEnemyAttackDelayTimeout()
    {
        GD.Print("Enemy Delay timeout");
        PlayerHealth -= 15;
        PlayerHealthBar.Value = PlayerHealth;
        EnemyTurnDone();

    }
    private void EnemyTurnDone()
    {
        UIScript.ShowActionButtons();

    }

}   
