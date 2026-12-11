#if UNITY_EDITOR
using UnityEngine;
using UnityEngine.InputSystem;

//TESTING ONLY: press K in Play mode to get all three keys at once.
//Only exists in the Unity Editor, it is not part of a built game. Nothing to set up, it adds itself.
public class DebugKeyCheat : MonoBehaviour
{
    const Key CheatKey = Key.K;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void CreateCheat(){
        var go = new GameObject("[Debug] Key Cheat (press K)");
        go.AddComponent<DebugKeyCheat>();
        DontDestroyOnLoad(go);
    }

    void Update(){
        if (Keyboard.current == null || !Keyboard.current[CheatKey].wasPressedThisFrame) return;
        if (PauseController.IsGamePaused) return;

        for (int id = 1; id <= 3; id++)
            GameController.getKey(true, id);

        //remove the keys lying around in the level so they can't be picked up a second time
        foreach (var key in FindObjectsByType<ObjectKey>(FindObjectsSortMode.None)){
            key.SetPromptVisible(false);
            Destroy(key.gameObject);
        }

        Debug.Log($"[Cheat] All keys given ({GameController.GetKeyCount()}/3).");
    }
}
#endif
