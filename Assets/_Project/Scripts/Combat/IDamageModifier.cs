namespace ProjectOaza.Combat
{
    /// <summary>
    /// Put on the same object as <see cref="HealthSystem"/> to change incoming damage (dash i-frames, armor).
    /// </summary>
    public interface IDamageModifier
    {
        /// <summary>1 = full damage, 0 = the hit is ignored completely.</summary>
        float GetDamageMultiplier(DamageInfo damage);
    }
}
