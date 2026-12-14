using ALaDoom.Audio;
using UnityEngine;

namespace ALaDoom.Items
{
[CreateAssetMenu(menuName = "A-La-Doom/Item Definition", fileName = "Item")]
public sealed class ItemDefinition : ScriptableObject
{
    [SerializeField, Tooltip("Doom: DSITEMUP for keys/health/armor/ammo, DSWPNUP for weapons, DSGETPOW for powerups.")]
    private SoundDefinition _pickupSound;

    public SoundDefinition PickupSound => _pickupSound;
}
}