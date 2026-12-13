using UnityEngine;

namespace ALaDoom.Combat
{
public readonly struct DamageInfo
{
    public DamageInfo(int amount, Vector3 point, Vector3 direction, Transform source)
    {
        Amount = amount;
        Point = point;
        Direction = direction;
        Source = source;
    }

    public int Amount { get; }
    public Vector3 Point { get; }
    public Vector3 Direction { get; }
    public Transform Source { get; }
}
}