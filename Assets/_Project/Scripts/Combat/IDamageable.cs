namespace ProjectOaza.Combat
{
    /// <summary>Anything that can be hit: player, zombies, bosses, destructible props.</summary>
    public interface IDamageable
    {
        void TakeDamage(DamageInfo damage);
    }
}
