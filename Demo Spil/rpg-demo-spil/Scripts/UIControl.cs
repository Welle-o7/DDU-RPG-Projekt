using Godot;
using System;

public partial class UIControl : Control
{
    private ProgressBar EnemyHealthBar;
    private Combat CombatScript;
    private GridContainer AttackButtons;
    private GridContainer ActionButtons;

    public override void _Ready()
    {
        EnemyHealthBar = GetNode<ProgressBar>("%EnemyHealthBar");

        // Automatically grabs the root 'World' node
        CombatScript = GetTree().CurrentScene as Combat;
        AttackButtons = GetNode<GridContainer>("AttackContainer");
        ActionButtons = GetNode<GridContainer>("ActionContainer");
        AttackButtons.Hide();
    }

    private void OnAttackButtonPressed()
    {
        ActionButtons.Hide();
        AttackButtons.Show();
    }

    private void OnReturnButtonPressed()
    {
        AttackButtons.Hide();
        ActionButtons.Show();
    }
    public void HideButtons
        ()
    {
        ActionButtons.Hide();
        AttackButtons.Hide();
    }
    public void ShowActionButtons()
    {
        ActionButtons.Show();
       
    }
    private void OnSlashButtonPressed()
    {
        CombatScript.EnemyHealth -= 10;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;

        CombatScript.StartEnemyTurn();
        GD.Print("Slash button pressed");
        HideButtons();

    }

    private void OnStabButtonPressed()
    {
        CombatScript.EnemyHealth -= 10;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;

        CombatScript.StartEnemyTurn();
        GD.Print("OnStabButtonPressed");
        HideButtons();
    }

    private void OnCrushButtonPressed()
    {
        CombatScript.EnemyHealth -= 10;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;

        CombatScript.StartEnemyTurn();
        GD.Print("Crush button pressed");
        HideButtons();
    }
}
