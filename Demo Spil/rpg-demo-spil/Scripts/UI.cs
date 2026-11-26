using Godot;
using System;

public partial class UI : Control
{
    public override void _Ready()
    {

    GetNode<GridContainer>("AttackContainer").Hide();

    }
private void OnAttackButtonPressed()
    {
        GetNode<GridContainer>("ActionContainer").Hide();
        GetNode<GridContainer>("AttackContainer").Show();
    }
private void OnReturnButtonPressed()
    {
        GetNode<GridContainer>("AttackContainer").Hide();
        GetNode<GridContainer>("ActionContainer").Show();
    }

private void OnSlashButtonPressed()
    {

    }
private void OnStabButtonPressed()
    {

    }
private void OnCrushButtonPressed()
    {

    }



}

