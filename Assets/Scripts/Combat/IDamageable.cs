namespace ALaDoom.Combat
{
public interface IDamageable
{
    ImpactKind ImpactKind { get; }
    void ApplyDamage(in DamageInfo info);
}
}