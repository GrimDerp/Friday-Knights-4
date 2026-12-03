using Godot;
using System.Collections.Generic;

public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }

    public int Credits { get; set; } = 100;
    public Godot.Collections.Array<Resource> Party { get; set; } = new();
    public Dictionary<string, bool> ShipFlags { get; } = new();

    public override void _Ready() => Instance = this;
}
