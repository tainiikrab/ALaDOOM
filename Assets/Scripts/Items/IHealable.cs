using ALaDoom.Audio;

namespace ALaDoom.Items
{
public interface IHealable
{
    bool TryHeal(int amount, SoundDefinition pickupSound);
}
}