using GlobalEnums;
using Modding;

namespace GameLibsTemplate;

public class GameLibsTemplateMod : Mod, ITogglableMod
{
    public override string GetVersion() => GetType().Assembly.GetName().Version.ToString();

    public override void Initialize()
    {
        Log("Initialized");
        ModHooks.AttackHook += LogAttack;

        // use new api items through extension methods
        var loadedSceneCount = UnityEngine.SceneManagement.SceneManager.loadedSceneCount;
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
