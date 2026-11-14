namespace ALaDoom.Locomotion
{
    using UnityEngine;

    public interface ILocomotionInput
    {
        Vector3 PlanarWorldDirection { get; }
    }
}