using Godot;
using System;

public partial class UIControl : Control
{
    private ProgressBar EnemyHealthBar;
    private Combat CombatScript;
    private GridContainer AttackButtons;
    private GridContainer ActionButtons;
    [Export]
    public int BaseWeaponDamage = 10;
    [Export]
    public int EnemyBaseWeaponDamage = 10;
    [Export]
    public int PlayerArmor = 5;
    [Export]
    public int EnemyArmor = 5;

    public bool IsGuarding = false;
    public bool IsEnemyGuarding = false;
    public bool IsBleeding = false;
    public bool IsEnemyBleeding = false;
    public int PlayerBleedCounter = 0;
    public int EnemyBleedCounter = 0;

    [Export]
    public int PlayerBleedDamage = 5;
    [Export]
    public int EnemyBleedDamage = 5;

    public int PlayerDamage => Math.Max(0, BaseWeaponDamage - (IsEnemyGuarding ? EnemyArmor * 2 : EnemyArmor));
    public int EnemyDamage => Math.Max(0, EnemyBaseWeaponDamage - (IsGuarding ? PlayerArmor * 2 : PlayerArmor));

    public override void _Ready()
    {
        CombatScript = GetTree().CurrentScene as Combat;
        EnemyHealthBar = GetNode<ProgressBar>("%EnemyHealthBar");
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
    public void HideButtons()
    {
        ActionButtons.Hide();
        AttackButtons.Hide();
    }
    public void ShowActionButtons()
    {
        ActionButtons.Show();
        IsGuarding = false;

    }
    private void OnGuardButtonPressed()
    {
        IsGuarding = true;
        CombatScript.StartEnemyTurn();
        GD.Print("Guard button pressed");

        HideButtons();
    }
    private void OnSlashButtonPressed()
    {
        CombatScript.EnemyHealth -= PlayerDamage;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;
        IsEnemyBleeding = true;
        
        CombatScript.StartEnemyTurn();
        GD.Print("Slash button pressed");
        HideButtons();
        CombatScript.DeathChecker();

    }

    private void OnStabButtonPressed()
    {
        CombatScript.EnemyHealth -= EnemyBaseWeaponDamage;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;

        CombatScript.StartEnemyTurn();
        GD.Print("OnStabButtonPressed");
        HideButtons();
        
        CombatScript.DeathChecker();
    }

    private void OnCrushButtonPressed()
    {
        CombatScript.EnemyHealth -= PlayerDamage / 3;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;

        CombatScript.StartEnemyTurn();
        GD.Print("Crush button pressed");
        HideButtons();
        
        CombatScript.DeathChecker();
    }
    public void EBleed()
    {
        if (IsEnemyBleeding == true && EnemyBleedCounter < 3)
        {
            CombatScript.EnemyHealth -= EnemyBleedDamage;
            GD.Print("Enemy Bleed Applied");
            GD.Print("EnemyBleedCounter: " + EnemyBleedCounter);
            EnemyBleedCounter++;
            return;
        }
        if(EnemyBleedCounter >= 3)
        {
            IsEnemyBleeding = false;
            EnemyBleedCounter = 0;
        }
    }
    public void PBleed()
    {
        if (IsBleeding == true && PlayerBleedCounter < 3)
        {
            CombatScript.PlayerHealth -= PlayerBleedDamage;
            GD.Print("Player Bleed Applied");
            GD.Print("PlayerBleedCounter: " + PlayerBleedCounter);
            PlayerBleedCounter++;
            return;
        }
        if (PlayerBleedCounter >= 3)
        {
            IsBleeding = false;
            PlayerBleedCounter = 0;
        }
    }
}
