using Godot;
using System.Threading.Tasks;

public partial class SceneTransition : Node
{
    public static SceneTransition Instance { get; private set; }

    public override void _Ready() => Instance = this;

    public async Task ChangeStage(string scenePath)
    {
        await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        GetTree().ChangeSceneToFile(scenePath);
        EventBus.Instance?.EmitSignal(EventBus.SignalName.StageChanged, scenePath);
    }
}
