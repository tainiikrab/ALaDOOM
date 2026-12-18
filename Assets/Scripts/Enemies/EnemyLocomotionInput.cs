using ALaDoom.Locomotion;
using UnityEngine;

namespace ALaDoom.Enemies
{
public sealed class EnemyLocomotionInput : ILocomotionInput
{
    public Vector3 PlanarWorldDirection { get; set; }

    public Vector3 PlanarLookDirection { get; set; }

    public bool IsSprinting => false;

    public bool JumpRequested => false;
}
}
