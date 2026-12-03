using Godot;
using System;

public partial class Interactable : Node3D
{
    [Export] public string InteractionName = "Interact";
    [Export] public string DialogueLine = "Hello!";
    [Export] public AgentData? RecruitableAgent;
    
    private Node3D _body;

    public override void _Ready()
    {
        // Set up the interaction range
        _body = GetNode<Area3D>("InteractionArea");
    }

    public void Recruit()
    {
        if (RecruitableAgent != null)
        {
            GameManager.Instance.Party.Add(RecruitableAgent);
            EventBus.Instance.EmitSignal(EventBus.SignalName.PartyUpdated, "Recruited " + RecruitableAgent.Name);
            
            // Mark as recruited (can also be used to trigger an animation/disappear)
            RecruitableAgent = null; 
        }
    }
}
