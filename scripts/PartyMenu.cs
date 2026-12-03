using Godot;
using FridayKnights4.Resources;

public partial class PartyMenu : CanvasLayer
{
    [Export] public Label CreditsLabel;
    [Export] public VBoxContainer PartyList;
    [Export] public Button ResumeButton;
    [Export] public Button QuitButton;

    private bool _isVisible = false;

    public override void _Ready()
    {
        Visible = false;
        CreditsLabel.Text = $"Credits: {GameManager.Instance.Credits}";

        RefreshPartyList();

        ResumeButton.Text = "Resume";
        QuitButton.Text = "Quit to Title";
        ResumeButton.Pressed += OnResumePressed;
        QuitButton.Pressed += OnQuitPressed;
    }

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("ui_cancel"))
        {
            OnTogglePause();
        }
    }

    private void OnTogglePause()
    {
        _isVisible = !_isVisible;
        Visible = _isVisible;
        GetTree().Paused = _isVisible;
    }

    public void RefreshPartyList()
    {
        foreach (Node child in PartyList.GetChildren())
        {
            child.QueueFree();
        }

        foreach (var res in GameManager.Instance.Party)
        {
            if (res is not AgentData agent) continue;
            var row = new HBoxContainer();
            var name = new Label { Text = agent.AgentName };
            var stats = new Label { Text = $"{agent.Hp}/{agent.MaxHp} | {agent.Compute}/{agent.MaxCompute}" };
            row.AddChild(name);
            row.AddChild(stats);
            PartyList.AddChild(row);
        }
    }

    private void OnResumePressed()
    {
        _isVisible = false;
        Visible = false;
        GetTree().Paused = false;
    }

    private void OnQuitPressed()
    {
        _isVisible = false;
        Visible = false;
        GetTree().Paused = false;
        _ = SceneTransition.Instance.ChangeStage("res://scenes/StartScreen.tscn");
    }
}
