// ReSharper disable CheckNamespace
// ReSharper disable InconsistentNaming
#nullable enable

using UnityEngine;

#if HK1432_OR_OLDER
// https://docs.unity3d.com/ScriptReference/Component.TryGetComponent.html
internal static class ComponentPolyfill {
    public static bool TryGetComponent<T>(this Component self, out T component) where T : Component {
        component = self.GetComponent<T>();
        return component != null;
    }
}
#endif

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

#if HK1432_OR_OLDER
internal static class InputFieldNotifyPolyfill {
    extension(UnityEngine.UI.InputField inputField) {
        // https://docs.unity3d.com/Packages/com.unity.ugui@2.0/api/UnityEngine.UI.InputField.html#UnityEngine_UI_InputField_SetTextWithoutNotify_System_String_
        public void SetTextWithoutNotify(string text) {
            UnityEngine.UI.InputField.OnChangeEvent onValueChanged = inputField.onValueChanged;
            inputField.onValueChanged = new UnityEngine.UI.InputField.OnChangeEvent();
            inputField.text = text;
            inputField.onValueChanged = onValueChanged;
        }
    }
}
#endif

#if HK1315_OR_OLDER
internal static class GameManagerPolyfill {
    extension(GameManager gm) {
        public bool TimeSlowed => gm.timeSlowed;

        public int timeSlowedCount {
            set => gm.timeSlowed = value > 0;
        }
    }
}

internal static class ConstantsPolyfill {
    extension(Constants) {
        public static T GetConstantValue<T>(string constantName) => (T)typeof(Constants).GetField(constantName).GetValue(null);
    }
}
#endif
