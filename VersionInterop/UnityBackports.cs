// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
#nullable enable

using UnityEngine;

#if HK1578_OR_OLDER
namespace UnityEngine {
    // https://docs.unity3d.com/ScriptReference/FindObjectsSortMode.html
    public enum FindObjectsSortMode {
        None,
    }
}

namespace UnityEngine.UI {
    internal readonly struct SubmitEventPolyfill(InputField inputField) {
        public void AddListener(Events.UnityAction<string> call) => inputField.onEndEdit.AddListener(text => {
            // onEndEdit also fires on escape and deselect
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) call(text);
        });
    }
}

internal static class ObjectPolyfill {
    extension(Object) {
        // https://docs.unity3d.com/ScriptReference/Object.FindObjectsByType.html
        public static T[] FindObjectsByType<T>(FindObjectsSortMode sortMode) where T : Object
            => Object.FindObjectsOfType<T>();

        // https://docs.unity3d.com/ScriptReference/Object.FindFirstObjectByType.html
        public static T FindFirstObjectByType<T>() where T : Object
            => Object.FindObjectOfType<T>();

        // https://docs.unity3d.com/ScriptReference/Object.FindAnyObjectByType.html
        public static T FindAnyObjectByType<T>() where T : Object
            => Object.FindObjectOfType<T>();
    }
}

internal static class ColorPolyfill {
    extension(Color color) {
        public Color SetAlpha(float alpha) {
            color.a = alpha;
            return color;
        }
    }
}

internal static class SceneManagerPolyfill {
    extension(UnityEngine.SceneManagement.SceneManager) {
        // https://docs.unity3d.com/ScriptReference/SceneManagement.SceneManager-loadedSceneCount.html
        public static int loadedSceneCount => UnityEngine.SceneManagement.SceneManager.sceneCount;
    }
}

internal static class InputFieldPolyfill {
    extension(UnityEngine.UI.InputField inputField) {
        // https://docs.unity3d.com/Packages/com.unity.ugui@2.0/api/UnityEngine.UI.InputField.html#UnityEngine_UI_InputField_onSubmit
        public UnityEngine.UI.SubmitEventPolyfill onSubmit => new(inputField);
    }
}
#endif
