public static class Extension
{
    public static bool IsTargetValid(this IAttacker attacker)
    {
        return attacker.Target != null && !attacker.Target.IsDead;
    }

    public static bool IsValid(this ITargetable targetable)
    {
        return targetable != null && !targetable.IsDead;
    }
}