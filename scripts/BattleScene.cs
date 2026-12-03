using Godot;
using System;
using System.Collections.Generic;

public partial class BattleScene : Node3D
{
    [Export] public Sprite2D PlayerSprite;
    [Export] public Sprite2D EnemySprite;
    [Export] public Label MessageLabel;

    private List<AgentData> _activeParty;
    private List<AgentData> _enemies;
    private int _currentPartyIndex = 0;

    public override void _Ready()
    {
        // Initialize our battle participants from the GameManager
        _activeParty = new List<AgentData>();
        foreach (var res in GameManager.Instance.Party)
        {
            if (res is FridayKnights4.Resources.AgentData a) _activeParty.Add(a);
        }
        _enemies = new List<AgentData> {
            new AgentData { AgentName = "Void Shadow", ModelTag = "Hostile", MaxHp = 100, Hp = 100, MaxCompute = 60, Compute = 60 },
            new AgentData { AgentName = "Void Shadow", ModelTag = "Hostile", MaxHp = 100, Hp = 100, MaxCompute = 60, Compute = 60 }
        };

        // Listen for the start of the battle
        EventBus.Instance.EncounterTriggered += (count) => {
            _StartBattle();
        };
    }

    private void _StartBattle()
    {
        MessageLabel.Text = "A Wild Void Shadow appears!";
        // We'll begin the turn cycle here
        _StartTurnCycle();
    }

    private void _StartTurnCycle()
    {
        GD.Print($"Friday: It's {_activeParty[_currentPartyIndex].AgentName}'s turn!");
        // We'll call the action logic here
        _HandleAction();
    }

    private void _HandleAction()
    {
        // Simple example of a turn calculation
        float damage = _activeParty[_currentPartyIndex].Compute;
        // Apply to enemy...
        
        _currentPartyIndex = (_currentPartyIndex + 1) % _activeParty.Count;
        
        if (_currentPartyIndex == 0)
        {
            _StartTurnCycle();
        }
    }
}
