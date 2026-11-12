#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class ContraHeroAnimationGenerator
{
    private sealed class ClipDefinition
    {
        public string name;
        public int[] frames;
        public int fps;
        public bool loop;

        public ClipDefinition(string clipName, int frameRate, bool shouldLoop, params int[] frameIds)
        {
            name = clipName;
            fps = frameRate;
            loop = shouldLoop;
            frames = frameIds;
        }
    }

    private static readonly ClipDefinition[] Definitions =
    {
        new ClipDefinition("Idle", 2, true, 0, 1),
        new ClipDefinition("Shoot", 8, true, 2, 3),
        new ClipDefinition("Run", 12, true, 4, 5, 6, 7, 8, 9),
        new ClipDefinition("Jump", 14, false, 10, 11, 12, 13),
        new ClipDefinition("JumpShoot", 1, false, 14),
        new ClipDefinition("Crouch", 1, false, 15),
        new ClipDefinition("CrouchShoot", 8, true, 15, 16),
        new ClipDefinition("Prone", 1, false, 17),
        new ClipDefinition("ProneShoot", 8, true, 17, 18),
        new ClipDefinition("AimUp", 1, false, 19),
        new ClipDefinition("AimDiagUp", 1, false, 20),
        new ClipDefinition("AimDiagDown", 1, false, 21),
        new ClipDefinition("RunShoot", 8, true, 22, 23),
    };

    [MenuItem("Tools/Contra/Generate Hero Animations")]
    public static void Generate()
    {
        string texturePath = FindHeroTexture();
        if (string.IsNullOrEmpty(texturePath))
        {
            EditorUtility.DisplayDialog("Hero animation setup", "Import hero_spritesheet.png into Assets first, then run this command again.", "OK");
            return;
        }

        Dictionary<int, Sprite> sprites = LoadIndexedSprites(texturePath);
        if (sprites.Count < 24 || Enumerable.Range(0, 24).Any(id => !sprites.ContainsKey(id)))
        {
            EditorUtility.DisplayDialog("Hero animation setup", "Expected 24 sliced sprites named hero_spritesheet_0 through hero_spritesheet_23. In Sprite Editor, slice as Grid By Cell Size 40 x 32 and press Apply.", "OK");
            return;
        }

        EnsureFolder("Assets/Animations");
        EnsureFolder("Assets/Animations/Hero");

        Dictionary<string, AnimationClip> clips = new Dictionary<string, AnimationClip>();
        foreach (ClipDefinition definition in Definitions)
        {
            AnimationClip clip = BuildClip(definition, sprites);
            string clipPath = AssetDatabase.GenerateUniqueAssetPath("Assets/Animations/Hero/Hero_" + definition.name + ".anim");
            AssetDatabase.CreateAsset(clip, clipPath);
            clips.Add(definition.name, clip);
        }

        AnimatorController controller = CreateController(clips);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Selection.activeObject = controller;
        EditorGUIUtility.PingObject(controller);

        EditorUtility.DisplayDialog("Hero animations created", "Created 13 animation clips and Hero.controller in Assets/Animations/Hero. Assign Hero.controller to the Player's Animator component.", "OK");
    }

    private static string FindHeroTexture()
    {
        foreach (string guid in AssetDatabase.FindAssets("hero_spritesheet t:Texture2D"))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.Equals(Path.GetFileNameWithoutExtension(path), "hero_spritesheet", System.StringComparison.OrdinalIgnoreCase))
                return path;
        }
        return null;
    }

    private static Dictionary<int, Sprite> LoadIndexedSprites(string texturePath)
    {
        Dictionary<int, Sprite> result = new Dictionary<int, Sprite>();
        foreach (Sprite sprite in AssetDatabase.LoadAllAssetsAtPath(texturePath).OfType<Sprite>())
        {
            Match match = Regex.Match(sprite.name, @"_(\d+)$");
            if (match.Success && int.TryParse(match.Groups[1].Value, out int index))
                result[index] = sprite;
        }
        return result;
    }

    private static AnimationClip BuildClip(ClipDefinition definition, Dictionary<int, Sprite> sprites)
    {
        AnimationClip clip = new AnimationClip
        {
            name = definition.name,
            frameRate = definition.fps
        };

        ObjectReferenceKeyframe[] keys = new ObjectReferenceKeyframe[definition.frames.Length];
        for (int i = 0; i < definition.frames.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe
            {
                time = i / (float)definition.fps,
                value = sprites[definition.frames[i]]
            };
        }

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(string.Empty, typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = definition.loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);
        return clip;
    }

    private static AnimatorController CreateController(Dictionary<string, AnimationClip> clips)
    {
        string controllerPath = AssetDatabase.GenerateUniqueAssetPath("Assets/Animations/Hero/Hero.controller");
        AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        AnimatorStateMachine stateMachine = controller.layers[0].stateMachine;

        AnimatorState idleState = null;
        int index = 0;
        foreach (KeyValuePair<string, AnimationClip> pair in clips)
        {
            Vector3 position = new Vector3(260 + (index % 3) * 230, 70 + (index / 3) * 90, 0);
            AnimatorState state = stateMachine.AddState(pair.Key, position);
            state.motion = pair.Value;
            if (pair.Key == "Idle") idleState = state;
            index++;
        }

        if (idleState != null)
            stateMachine.defaultState = idleState;
        EditorUtility.SetDirty(controller);
        return controller;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        string parent = Path.GetDirectoryName(path).Replace('\\', '/');
        string folder = Path.GetFileName(path);
        if (!AssetDatabase.IsValidFolder(parent)) EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, folder);
    }
}
#endif
