using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Builds an Animator Controller for each character from the clips in its FBX.
// Runs once automatically (only if the controller doesn't exist yet).
[InitializeOnLoad]
public static class CharacterAnimatorBuilder
{
    const string Folder = "Assets/Characters/Animation";
    static readonly string[] Characters = { "HelloKitty", "Pochacco", "Chococat", "Pompompurin" };

    // Speeds (m/s) at which each clip's feet match the ground without sliding
    const float WalkSpeed = 2f;   // matches PlayerMovement.speed
    const float RunSpeed = 4f;    // matches PlayerMovement.sprintSpeed
    const float CrouchWalkSpeed = 0.15f;

    static CharacterAnimatorBuilder()
    {
        EditorApplication.delayCall += () =>
        {
            foreach (var c in Characters)
                if (!File.Exists($"{Folder}/{c}.controller"))
                    Build(c);
        };
    }

    [MenuItem("Tools/Characters/Rebuild Animator Controllers")]
    static void RebuildAll()
    {
        foreach (var c in Characters)
            Build(c);
    }

    static AnimationClip Clip(string fbx, string name)
    {
        var clip = AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>()
            .FirstOrDefault(x => x.name == name);
        if (clip == null)
            Debug.LogError($"[CharacterAnimatorBuilder] Clip '{name}' not found in {fbx}");
        return clip;
    }

    static AnimatorStateTransition Connect(AnimatorState from, AnimatorState to, float duration,
        float exitTime = -1f)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = exitTime >= 0f;
        t.exitTime = Mathf.Max(exitTime, 0f);
        t.duration = duration;
        t.hasFixedDuration = true;
        return t;
    }

    // Empties a controller (layers, parameters, states, blend trees) but keeps the asset file
    static void Clear(AnimatorController ac, string path)
    {
        ac.layers = new AnimatorControllerLayer[0];
        ac.parameters = new AnimatorControllerParameter[0];
        foreach (var sub in AssetDatabase.LoadAllAssetsAtPath(path))
            if (sub != null && sub != ac)
                Object.DestroyImmediate(sub, true);
        ac.AddLayer("Base Layer");
    }

    static void Build(string character)
    {
        string fbx = $"Assets/Characters/{character}.fbx";
        if (AssetDatabase.LoadAssetAtPath<GameObject>(fbx) == null)
            return;
        if (!AssetDatabase.IsValidFolder(Folder))
            AssetDatabase.CreateFolder("Assets/Characters", "Animation");

        string path = $"{Folder}/{character}.controller";
        // Rebuild into the existing file instead of deleting it, so Animators that use it stay linked
        var ac = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (ac == null)
            ac = AnimatorController.CreateAnimatorControllerAtPath(path);
        else
            Clear(ac, path);

        ac.AddParameter("Speed", AnimatorControllerParameterType.Float);
        ac.AddParameter("Crouch", AnimatorControllerParameterType.Bool);
        ac.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
        ac.AddParameter("Jump", AnimatorControllerParameterType.Trigger);
        var ps = ac.parameters;
        ps.First(p => p.name == "Grounded").defaultBool = true;
        ac.parameters = ps;

        var sm = ac.layers[0].stateMachine;

        // Standing: Idle -> Walk -> Run by Speed
        var locomotion = ac.CreateBlendTreeInController("Locomotion", out BlendTree loco, 0);
        loco.blendParameter = "Speed";
        loco.useAutomaticThresholds = false;
        loco.AddChild(Clip(fbx, "Idle"), 0f);
        loco.AddChild(Clip(fbx, "Walk"), WalkSpeed);
        loco.AddChild(Clip(fbx, "Run"), RunSpeed);

        // Crouching: Crouch Idle -> Crouch Walk by Speed
        var crouch = ac.CreateBlendTreeInController("Crouch", out BlendTree crouchTree, 0);
        crouchTree.blendParameter = "Speed";
        crouchTree.useAutomaticThresholds = false;
        crouchTree.AddChild(Clip(fbx, "Crouch Idle"), 0f);
        crouchTree.AddChild(Clip(fbx, "Crouch Walk"), CrouchWalkSpeed);

        var jumpStart = sm.AddState("Jump Start");
        jumpStart.motion = Clip(fbx, "Jump Start");
        var jumpAir = sm.AddState("Jump Air");
        jumpAir.motion = Clip(fbx, "Jump Air");
        var jumpLand = sm.AddState("Jump Land");
        jumpLand.motion = Clip(fbx, "Jump Land");

        sm.defaultState = locomotion;

        // Stand <-> crouch
        Connect(locomotion, crouch, 0.15f).AddCondition(AnimatorConditionMode.If, 0, "Crouch");
        Connect(crouch, locomotion, 0.15f).AddCondition(AnimatorConditionMode.IfNot, 0, "Crouch");

        // Jump: start -> air (until grounded) -> land -> back to standing or crouching
        foreach (var from in new[] { locomotion, crouch })
        {
            Connect(from, jumpStart, 0.05f).AddCondition(AnimatorConditionMode.If, 0, "Jump");
            // walked off a ledge: go straight to falling
            Connect(from, jumpAir, 0.15f).AddCondition(AnimatorConditionMode.IfNot, 0, "Grounded");
        }
        Connect(jumpStart, jumpAir, 0.05f, exitTime: 0.95f);
        Connect(jumpAir, jumpLand, 0.05f).AddCondition(AnimatorConditionMode.If, 0, "Grounded");
        Connect(jumpLand, locomotion, 0.15f, exitTime: 0.8f)
            .AddCondition(AnimatorConditionMode.IfNot, 0, "Crouch");
        Connect(jumpLand, crouch, 0.15f, exitTime: 0.8f)
            .AddCondition(AnimatorConditionMode.If, 0, "Crouch");

        EditorUtility.SetDirty(ac);
        AssetDatabase.SaveAssets();
        Debug.Log($"[CharacterAnimatorBuilder] Built {path}");
    }
}
