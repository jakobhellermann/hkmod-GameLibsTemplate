#if HK1221_OR_OLDER
using Modding;

// ReSharper disable once CheckNamespace
// Static view of the instance hooks of the Modding API before 1.3.1.5
internal static class ModHooks
{
    public static event AttackHandler AttackHook
    {
        add => Modding.ModHooks.Instance.AttackHook += value;
        remove => Modding.ModHooks.Instance.AttackHook -= value;
    }
}
#endif
