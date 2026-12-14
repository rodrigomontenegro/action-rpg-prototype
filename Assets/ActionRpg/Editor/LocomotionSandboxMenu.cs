using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace ActionRpg.Editor
{
    internal static class LocomotionSandboxMenu
    {
        private const string MenuPath = "Tools/Action RPG/Create Locomotion Sandbox";
        private const string ActionsPath = "Assets/InputSystem_Actions.inputactions";
        private const string ScenePath = "Assets/Scenes/LocomotionSandbox.unity";

        [MenuItem(MenuPath, true)]
        private static bool CanCreateSandbox() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(MenuPath)]
        private static void CreateSandbox()
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                if (!SceneManager.GetSceneAt(i).isDirty)
                    continue;

                EditorUtility.DisplayDialog("Locomotion Sandbox",
                    "Save or discard open scene changes before creating the sandbox.", "OK");
                return;
            }

            InputActionAsset actions = AssetDatabase.LoadAssetAtPath<InputActionAsset>(ActionsPath);
            InputActionMap playerActions = actions != null ? actions.FindActionMap("Player") : null;
            if (playerActions?.FindAction("Move") == null || playerActions.FindAction("Jump") == null)
            {
                Debug.LogError($"Missing Player/Move or Player/Jump in {ActionsPath}.");
                return;
            }

            string path = AssetDatabase.GenerateUniqueAssetPath(ScenePath);
            Scene previousScene = SceneManager.GetActiveScene();
            Scene sandbox = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);

            try
            {
                if (!SceneManager.SetActiveScene(sandbox))
                    throw new InvalidOperationException("Could not activate the sandbox scene.");

                CreateTerrain();
                CreatePlayerAndCamera(actions);
                CreateLight();

                if (!EditorSceneManager.SaveScene(sandbox, path))
                    throw new InvalidOperationException($"Could not save the sandbox scene at {path}.");
            }
            finally
            {
                SceneManager.SetActiveScene(previousScene);
                EditorSceneManager.CloseScene(sandbox, removeScene: true);
            }

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        }

        private static void CreateTerrain()
        {
            Transform terrain = new GameObject("Terrain").transform;
            CreateBox("Ground", terrain, new Vector3(0f, -0.5f, 0f), new Vector3(32f, 1f, 32f));
            CreateBox("Low platform", terrain, new Vector3(-4f, 0.4f, 3f), new Vector3(3f, 0.8f, 3f));
            CreateBox("High platform", terrain, new Vector3(-4f, 0.675f, 6f), new Vector3(3f, 1.35f, 3f));
            CreateBox("Wall", terrain, new Vector3(-8f, 1.5f, 0f), new Vector3(1f, 3f, 6f));

            GameObject ramp = CreateBox("Ramp", terrain, new Vector3(4f, 0.33f, 3f), new Vector3(3f, 0.4f, 4f));
            ramp.transform.localRotation = Quaternion.Euler(-15f, 0f, 0f);
            CreateBox("Ramp landing", terrain, new Vector3(4f, 0.52f, 6.43f), new Vector3(3f, 1.04f, 3f));

            CreateBox("Overhead beam", terrain, new Vector3(0f, 2.65f, 6f), new Vector3(4f, 0.3f, 1.6f));
            CreateBox("Left beam support", terrain, new Vector3(-1.8f, 1.25f, 6f), new Vector3(0.4f, 2.5f, 1.6f));
            CreateBox("Right beam support", terrain, new Vector3(1.8f, 1.25f, 6f), new Vector3(0.4f, 2.5f, 1.6f));
        }

        private static void CreatePlayerAndCamera(InputActionAsset actions)
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.04f, 0f);
            CharacterMotor motor = player.AddComponent<CharacterMotor>();
            player.GetComponent<LocomotionInput>().Actions = actions;

            CharacterController controller = player.GetComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = 0.45f;
            controller.center = Vector3.up;
            controller.skinWidth = 0.045f;
            controller.stepOffset = 0.3f;
            controller.slopeLimit = 45f;
            controller.minMoveDistance = 0f;

            GameObject capsule = CreatePrimitive("Capsule visual", PrimitiveType.Capsule, player.transform);
            capsule.transform.localPosition = Vector3.up;
            capsule.transform.localScale = new Vector3(0.9f, 1f, 0.9f);
            UnityEngine.Object.DestroyImmediate(capsule.GetComponent<Collider>());

            GameObject marker = CreateBox("Forward marker", player.transform,
                new Vector3(0f, 1.25f, 0.45f), new Vector3(0.3f, 0.2f, 0.25f));
            UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());

            GameObject cameraObject = new GameObject("Follow Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();
            FollowCamera follow = cameraObject.AddComponent<FollowCamera>();
            follow.Target = player.transform;
            follow.SnapToTarget();
            motor.MovementCamera = cameraObject.transform;
        }

        private static void CreateLight()
        {
            GameObject lightObject = new GameObject("Directional Light");
            lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.shadows = LightShadows.Soft;
            light.intensity = 1.2f;
        }

        private static GameObject CreateBox(string name, Transform parent, Vector3 position, Vector3 scale)
        {
            GameObject box = CreatePrimitive(name, PrimitiveType.Cube, parent);
            box.transform.localPosition = position;
            box.transform.localScale = scale;
            return box;
        }

        private static GameObject CreatePrimitive(string name, PrimitiveType type, Transform parent)
        {
            GameObject primitive = GameObject.CreatePrimitive(type);
            primitive.name = name;
            primitive.transform.SetParent(parent, worldPositionStays: false);
            Material material = GraphicsSettings.currentRenderPipeline?.defaultMaterial;
            if (material != null)
                primitive.GetComponent<Renderer>().sharedMaterial = material;

            return primitive;
        }
    }
}
