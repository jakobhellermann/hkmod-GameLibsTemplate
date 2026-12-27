using GlobalEnums;
using Modding;

namespace GameLibsTemplate;

public class GameLibsTemplateMod : Mod, ITogglableMod
{
    public override void Initialize()
    {
        Log("Initialized");
        ModHooks.AttackHook += LogAttack;
    }

    public void Unload()
    {
        ModHooks.AttackHook -= LogAttack;
    }

    private void LogAttack(AttackDirection _)
    {
        Log("Attacked");
    }
}
