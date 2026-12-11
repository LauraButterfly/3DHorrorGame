using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

// One-click setup: adds the new characters to the player (PlayerMovement.characters)
// and to the cage (ObjectCage.cagedFriends), copying how HelloKitty/Pochacco are set up.
// Index i in both arrays must be the same character, so they are appended in the same order.
public static class CharacterSceneSetup
{
    static readonly string[] NewCharacters = { "Chococat", "Pompompurin" };

    // Where the new friends stand inside the cage (HelloKitty and Pochacco already use the other two spots)
    static readonly Vector3[] CagePositions = { new Vector3(0.27f, 0.498f, -0.36f), new Vector3(-0.3f, 0.5f, 0.12f) };

    [MenuItem("Tools/Characters/Add New Characters To Scene")]
    static void AddToScene()
    {
        var player = Object.FindFirstObjectByType<PlayerMovement>(FindObjectsInactive.Include);
        var cage = Object.FindFirstObjectByType<ObjectCage>(FindObjectsInactive.Include);
        if (player == null || cage == null)
        {
            Debug.LogError("[CharacterSceneSetup] Open the HauntedHouse scene first (needs PlayerMovement and ObjectCage).");
            return;
        }

        var playerSO = new SerializedObject(player);
        var cageSO = new SerializedObject(cage);
        var playerList = Read(playerSO.FindProperty("characters"));
        var cageList = Read(cageSO.FindProperty("cagedFriends"));

        if (playerList.Count == 0 || cageList.Count == 0)
        {
            Debug.LogError("[CharacterSceneSetup] Player characters or cage friends list is empty; nothing to copy from.");
            return;
        }

        var playerTemplate = playerList[0];
        var cageTemplate = cageList[0];

        for (int n = 0; n < NewCharacters.Length; n++)
        {
            string name = NewCharacters[n];
            var fbx = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/Characters/{name}.fbx");
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>($"Assets/Characters/Animation/{name}.controller");
            if (fbx == null || controller == null)
            {
                Debug.LogError($"[CharacterSceneSetup] Missing FBX or controller for {name}.");
                continue;
            }

            // Player model
            if (!playerList.Any(g => g != null && g.name == name))
            {
                var go = Spawn(fbx, name, playerTemplate.transform);
                var anim = go.GetComponent<Animator>();
                if (anim == null) anim = Undo.AddComponent<Animator>(go);
                var templateAnim = playerTemplate.GetComponent<Animator>();
                anim.runtimeAnimatorController = controller;
                anim.applyRootMotion = templateAnim != null && templateAnim.applyRootMotion;
                anim.cullingMode = templateAnim != null ? templateAnim.cullingMode : AnimatorCullingMode.AlwaysAnimate;
                go.SetActive(false); // PlayerMovement turns on the picked one
                playerList.Add(go);
            }

            // Cage friend
            if (!cageList.Any(g => g != null && g.name == name))
            {
                var go = Spawn(fbx, name, cageTemplate.transform);
                if (n < CagePositions.Length) go.transform.localPosition = CagePositions[n];
                go.SetActive(false); // ObjectCage turns on the caged ones
                cageList.Add(go);
            }
        }

        // Give every caged friend an Animator with its own controller so it plays idle in the cage
        foreach (var friend in cageList)
        {
            if (friend == null) continue;
            var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>($"Assets/Characters/Animation/{friend.name}.controller");
            if (controller == null)
            {
                Debug.LogWarning($"[CharacterSceneSetup] No controller named {friend.name}.controller for cage friend '{friend.name}'.");
                continue;
            }
            var anim = friend.GetComponent<Animator>();
            if (anim == null) anim = Undo.AddComponent<Animator>(friend);
            Undo.RecordObject(anim, "Set cage animator");
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;
        }

        Write(playerSO.FindProperty("characters"), playerList);
        Write(cageSO.FindProperty("cagedFriends"), cageList);
        playerSO.ApplyModifiedProperties();
        cageSO.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(player.gameObject.scene);
        Debug.Log("[CharacterSceneSetup] Added " + string.Join(", ", NewCharacters) + ". Save the scene (Ctrl+S).");
    }

    static GameObject Spawn(GameObject fbx, string name, Transform template)
    {
        var go = (GameObject)PrefabUtility.InstantiatePrefab(fbx, template.parent);
        Undo.RegisterCreatedObjectUndo(go, "Add " + name);
        go.name = name;
        go.transform.localPosition = template.localPosition;
        go.transform.localRotation = template.localRotation;
        go.transform.localScale = template.localScale;
        go.transform.SetSiblingIndex(template.parent.childCount - 1);
        return go;
    }

    static List<GameObject> Read(SerializedProperty arr)
    {
        var list = new List<GameObject>();
        for (int i = 0; i < arr.arraySize; i++)
            list.Add(arr.GetArrayElementAtIndex(i).objectReferenceValue as GameObject);
        return list;
    }

    static void Write(SerializedProperty arr, List<GameObject> list)
    {
        arr.arraySize = list.Count;
        for (int i = 0; i < list.Count; i++)
            arr.GetArrayElementAtIndex(i).objectReferenceValue = list[i];
    }
}
