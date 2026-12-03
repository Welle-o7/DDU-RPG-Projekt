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
    public int PBleedCounter = 0;
    public int EBleedCounter = 0;

    [Export]
    public int PBleedDamage = 5;
    [Export]
    public int EBleedDamage = 5;

    public int PDamage => Math.Max(0, BaseWeaponDamage - (IsEnemyGuarding ? EnemyArmor * 2 : EnemyArmor));
    public int EDamage => Math.Max(0, EnemyBaseWeaponDamage - (IsGuarding ? PlayerArmor * 2 : PlayerArmor));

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
        CombatScript.EnemyHealth -= PDamage;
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
        CombatScript.EnemyHealth -= PDamage / 3;
        EnemyHealthBar.Value = CombatScript.EnemyHealth;

        CombatScript.StartEnemyTurn();
        GD.Print("Crush button pressed");
        HideButtons();
        
        CombatScript.DeathChecker();
    }
    public void EBleed()
    {
        if (IsEnemyBleeding == true && EBleedCounter < 3)
        {
            CombatScript.EnemyHealth -= PBleedDamage;
            GD.Print("Enemy Bleed Applied");
            GD.Print("EBleedCounter: " + EBleedCounter);
            EBleedCounter++;
            return;
        }
        if(EBleedCounter >= 3)
        {
            IsEnemyBleeding = false;
            EBleedCounter = 0;
        }
    }
    public void PBleed()
    {
        if (IsBleeding == true && PBleedCounter < 3)
        {
            CombatScript.PlayerHealth -= EBleedDamage;
            GD.Print("Player Bleed Applied");
            GD.Print("PBleedCounter: " + PBleedCounter);
            PBleedCounter++;
            return;
        }
        if (PBleedCounter >= 3)
        {
            IsBleeding = false;
            PBleedCounter = 0;
        }
    }
}
