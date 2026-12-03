using Godot;

public partial class EventBus : Node
{
    public static EventBus Instance { get; private set; }

    [Signal] public delegate void StageChangedEventHandler(string stagePath);
    [Signal] public delegate void DialogueStartedEventHandler(string speaker, string line);
    [Signal] public delegate void DialogueEndedEventHandler();
    [Signal] public delegate void EncounterTriggeredEventHandler(string encounterId);
    [Signal] public delegate void PartyUpdatedEventHandler();

    public override void _Ready() => Instance = this;
}
