using Godot;
using System;

public struct AgentData
{
    public string AgentName;
    public string ModelTag;
    public float Hp;
    public float MaxHp;
    public float Compute;
    public float MaxCompute;

    public AgentData(string name, string tag, float hp, float compute)
    {
        AgentName = name;
        ModelTag = tag;
        Hp = hp;
        MaxHp = hp;
        Compute = compute;
        MaxCompute = compute;
    }
}
