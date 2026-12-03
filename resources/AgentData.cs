using Godot;

namespace FridayKnights4.Resources
{
    [GlobalClass]
    public partial class AgentData : Resource
    {
        [Export] public string AgentName { get; set; } = "Unit-01";
        [Export] public string ModelTag { get; set; } = "Friday-Core";
        [Export] public int MaxHp { get; set; } = 100;
        [Export] public int Hp { get; set; } = 100;
        [Export] public int MaxCompute { get; set; } = 50;
        [Export] public int Compute { get; set; } = 50;
        [Export] public int Attack { get; set; } = 12;
        [Export] public int Defense { get; set; } = 8;
    }
}
