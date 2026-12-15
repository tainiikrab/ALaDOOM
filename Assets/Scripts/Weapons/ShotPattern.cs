using ALaDoom.Combat;
using UnityEngine;

namespace ALaDoom.Weapons
{
public abstract class ShotPattern : ScriptableObject
{
    /// <param name="owner">Shooter's root; its own colliders are ignored.</param>
    /// <param name="isRefire">True while the trigger is held.</param>
    /// <returns>True when a damageable was hit.</returns>
    public abstract bool Fire(
        Vector3 origin,
        Quaternion aim,
        Transform owner,
        LayerMask hitMask,
        bool isRefire,
        IImpactEffects effects);
}
}