using BepInEx;

namespace hkmod_GameLibsTemplate;

// TODO - adjust the plugin guid as needed
[BepInAutoPlugin(id: "io.github.yourgithubusername.hkmod_gamelibstemplate")]
public partial class hkmod_GameLibsTemplatePlugin : BaseUnityPlugin
{
    private void Awake()
    {
        // Put your initialization logic here
        Logger.LogInfo($"Plugin {Name} ({Id}) has loaded!");
    }
}
