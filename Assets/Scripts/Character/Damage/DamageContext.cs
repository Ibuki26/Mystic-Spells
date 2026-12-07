using UnityEngine;

public readonly struct DamageContext
{
    public int Strength { get; }
    public int Power { get; }
    public int Direction { get; }
    public DamageType Type { get; }

    public WizardAgentBase Agent { get; }

    public DamageContext(int strength, int power, int direction, DamageType type, WizardAgentBase agent)
    {
        Strength = strength;
        Power = power;
        Direction = direction;
        Type = type;
        Agent = agent;
    }
}
