using UnityEngine;

namespace ALaDoom.Combat
{
public interface IImpactEffects
{
    void Spawn(ImpactKind kind, Vector3 point, Vector3 normal);
}
}