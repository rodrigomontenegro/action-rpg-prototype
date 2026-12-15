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
            if (playerActions?.FindAction("Move") == null || playerActions.FindAction("Jump") == null ||
                playerActions.FindAction("Look") == null || playerActions.FindAction("Attack") == null ||
                playerActions.FindAction("LockOn") == null || playerActions.FindAction("Dodge") == null)
            {
                Debug.LogError($"The sandbox requires Player/Move, Jump, Look, Attack, LockOn and Dodge in {ActionsPath}.");
                return;
            }

            string path = AssetDatabase.GenerateUniqueAssetPath(ScenePath);
            Scene sandbox = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (!sandbox.IsValid())
                return;

            CreateTerrain();
            CreatePracticeTargets();
            PlayerHealth player = CreatePlayerAndCamera(actions);
            CreatePracticeEncounter(player);
            CreateLight();

            if (!EditorSceneManager.SaveScene(sandbox, path))
                throw new InvalidOperationException($"Could not save the sandbox scene at {path}.");
        }

        private static void CreateTerrain()
        {
            Transform terrain = new GameObject("Terrain").transform;
            CreateBox("Ground", terrain, new Vector3(0f, -0.5f, 0f), new Vector3(32f, 1f, 32f));
            CreateBox("Low platform", terrain, new Vector3(-4f, 0.4f, 3f), new Vector3(3f, 0.8f, 3f));
            CreateBox("High platform", terrain, new Vector3(-4f, 0.675f, 6f), new Vector3(3f, 1.35f, 3f));
            CreateBox("Wall", terrain, new Vector3(-8f, 1.5f, 0f), new Vector3(1f, 3f, 6f));
            CreateBox("Lock-on Cover", terrain, new Vector3(-2.8f, 1.3f, -2.7f), new Vector3(0.8f, 2.6f, 0.8f));

            GameObject ramp = CreateBox("Ramp", terrain, new Vector3(4f, 0.33f, 3f), new Vector3(3f, 0.4f, 4f));
            ramp.transform.localRotation = Quaternion.Euler(-15f, 0f, 0f);
            CreateBox("Ramp landing", terrain, new Vector3(4f, 0.52f, 6.43f), new Vector3(3f, 1.04f, 3f));

            CreateBox("Overhead beam", terrain, new Vector3(0f, 2.65f, 6f), new Vector3(4f, 0.3f, 1.6f));
            CreateBox("Left beam support", terrain, new Vector3(-1.8f, 1.25f, 6f), new Vector3(0.4f, 2.5f, 1.6f));
            CreateBox("Right beam support", terrain, new Vector3(1.8f, 1.25f, 6f), new Vector3(0.4f, 2.5f, 1.6f));
        }

        private static void CreatePracticeTargets()
        {
            Transform targets = new GameObject("Practice Targets").transform;
            CreatePracticeTarget("Target Left", targets, new Vector3(-0.65f, 0f, -4f));
            CreatePracticeTarget("Target Right", targets, new Vector3(0.65f, 0f, -4f));

            CreateVisualBox("Attack Position", targets, new Vector3(0f, 0.01f, -2.25f),
                new Vector3(0.7f, 0.02f, 0.45f));

            PracticeTarget comboTarget = CreatePracticeTarget("Combo Target", targets, new Vector3(-4.5f, 0f, -5.8f));
            comboTarget.MaxHealth = 8;
            comboTarget.IdleColor = new Color(0.12f, 0.7f, 0.49f);
            CreateVisualBox("Combo Position", targets, new Vector3(-4.5f, 0.01f, -4f),
                new Vector3(0.7f, 0.02f, 0.45f));

            PracticeTarget airTarget = CreatePracticeTarget("Air Combo Target", targets, new Vector3(-5.8f, 2.25f, -10f));
            airTarget.MaxHealth = 8;
            airTarget.IdleColor = new Color(0.8f, 0.45f, 0.18f);
            CreateVisualBox("Air Combo Position", targets, new Vector3(-5.8f, 0.01f, -8.2f),
                new Vector3(0.7f, 0.02f, 0.45f));
        }

        private static PracticeTarget CreatePracticeTarget(string name, Transform parent, Vector3 position)
        {
            Transform target = new GameObject(name).transform;
            target.SetParent(parent, worldPositionStays: false);
            target.localPosition = position;
            CreateBox("Body", target, new Vector3(0f, 0.55f, 0f), new Vector3(0.65f, 1.1f, 0.55f));
            CreateBox("Cap", target, new Vector3(0f, 1.275f, 0f), new Vector3(0.45f, 0.35f, 0.45f));
            return target.gameObject.AddComponent<PracticeTarget>();
        }

        private static void CreatePracticeEncounter(PlayerHealth player)
        {
            Transform arena = new GameObject("Practice Encounter").transform;
            CreateVisualBox("Arena Floor", arena, new Vector3(10f, 0.01f, -8.5f), new Vector3(10f, 0.02f, 10f));
            CreateBox("Encounter Cover", arena, new Vector3(6f, 1.25f, -8.5f), new Vector3(0.55f, 2.5f, 2.6f));

            GameObject enemy = new GameObject("Practice Enemy");
            enemy.transform.SetParent(arena, worldPositionStays: false);
            enemy.transform.localPosition = new Vector3(10.5f, 0.04f, -8.5f);
            enemy.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            CreateVisualBox("Body", enemy.transform, new Vector3(0f, 0.7f, 0f), new Vector3(0.78f, 1.4f, 0.7f));
            CreateVisualBox("Head", enemy.transform, new Vector3(0f, 1.65f, 0.1f), new Vector3(0.5f, 0.5f, 0.5f));
            CreateVisualBox("Front", enemy.transform, new Vector3(0f, 1f, 0.38f), new Vector3(0.4f, 0.18f, 0.18f));

            GameObject warning = CreateVisualBox("Strike Warning", enemy.transform, Vector3.zero, Vector3.one);
            Renderer warningRenderer = warning.GetComponent<Renderer>();
            warningRenderer.shadowCastingMode = ShadowCastingMode.Off;
            warningRenderer.receiveShadows = false;
            warning.SetActive(false);

            GameObject stunIndicator = CreateVisualBox("Stun Indicator", enemy.transform, new Vector3(0f, 2.2f, 0f),
                new Vector3(0.55f, 0.14f, 0.14f));
            stunIndicator.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            stunIndicator.SetActive(false);

            EncounterEnemy behavior = enemy.AddComponent<EncounterEnemy>();
            ConfigureController(enemy.GetComponent<CharacterController>());
            enemy.GetComponent<PracticeTarget>().IdleColor = new Color(0.55f, 0.18f, 0.62f);
            behavior.Player = player;
            behavior.Telegraph = warning.transform;
            behavior.StunIndicator = stunIndicator;
        }

        private static PlayerHealth CreatePlayerAndCamera(InputActionAsset actions)
        {
            GameObject player = new GameObject("Player");
            player.transform.position = new Vector3(0f, 0.04f, 0f);
            CharacterMotor motor = player.AddComponent<CharacterMotor>();
            player.AddComponent<GroundAttack>().ShowComboStatus = true;
            player.AddComponent<GroundDodge>();
            GroundGuard guard = player.AddComponent<GroundGuard>();
            guard.SkillUnlocked = true;
            GameObject guardVisual = CreateVisualBox("Guard Visual", player.transform, new Vector3(0f, 1.15f, 0.57f),
                new Vector3(0.9f, 0.65f, 0.07f));
            guardVisual.GetComponent<Renderer>().shadowCastingMode = ShadowCastingMode.Off;
            guardVisual.SetActive(false);
            guard.Visual = guardVisual.transform;
            TargetLock targetLock = player.AddComponent<TargetLock>();
            PlayerHealth health = player.AddComponent<PlayerHealth>();
            LocomotionInput input = player.GetComponent<LocomotionInput>();
            input.Actions = actions;

            ConfigureController(player.GetComponent<CharacterController>());

            GameObject capsule = CreatePrimitive("Capsule visual", PrimitiveType.Capsule, player.transform);
            capsule.transform.localPosition = Vector3.up;
            capsule.transform.localScale = new Vector3(0.9f, 1f, 0.9f);
            UnityEngine.Object.DestroyImmediate(capsule.GetComponent<Collider>());

            GameObject marker = CreateBox("Forward marker", player.transform,
                new Vector3(0f, 1.25f, 0.45f), new Vector3(0.3f, 0.2f, 0.25f));
            UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());

            GameObject cameraObject = new GameObject("Orbit Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.AddComponent<AudioListener>();
            OrbitCamera orbit = cameraObject.AddComponent<OrbitCamera>();
            Camera view = cameraObject.GetComponent<Camera>();
            view.nearClipPlane = 0.1f;
            targetLock.View = view;
            orbit.Target = player.transform;
            orbit.Input = input;
            orbit.Lock = targetLock;
            orbit.SnapToTarget();
            motor.MovementCamera = cameraObject.transform;
            return health;
        }

        private static void ConfigureController(CharacterController controller)
        {
            controller.height = 2f;
            controller.radius = 0.45f;
            controller.center = Vector3.up;
            controller.skinWidth = 0.045f;
            controller.stepOffset = 0.3f;
            controller.slopeLimit = 45f;
            controller.minMoveDistance = 0f;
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

        private static GameObject CreateVisualBox(string name, Transform parent, Vector3 position, Vector3 scale)
        {
            GameObject box = CreateBox(name, parent, position, scale);
            UnityEngine.Object.DestroyImmediate(box.GetComponent<Collider>());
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
