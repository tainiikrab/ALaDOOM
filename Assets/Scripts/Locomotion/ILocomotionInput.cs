using UnityEngine;

namespace ALaDoom.Locomotion
{
    public interface ILocomotionInput
    {
        Vector3 PlanarWorldDirection { get; }
        Vector3 PlanarLookDirection { get; }
        bool IsSprinting { get; }
        bool JumpRequested { get; }
    }
}
