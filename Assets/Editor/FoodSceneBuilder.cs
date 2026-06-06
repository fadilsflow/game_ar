using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class FoodSceneBuilder
{
    private const string DatasetPath = "Vuforia/barang_di_meja.xml";

    private const string KalengDescription = "Kaleng adalah wadah berbahan logam yang biasa digunakan untuk menyimpan minuman atau makanan. Bentuknya tabung, kuat, dan mudah didaur ulang.";
    private const string BotolDescription = "Botol adalah wadah untuk menyimpan cairan seperti air minum, saus, atau minyak. Botol memiliki badan utama, leher botol, dan tutup.";
    private const string AkiDescription = "Aki adalah baterai kendaraan yang menyimpan energi listrik. Komponen ini membantu menyalakan mesin dan memberi daya pada sistem kelistrikan.";

    [MenuItem("AR/Barang Di Meja/Build Study Case")]
    public static void Build()
    {
        var arCamera = SetupCamera();
        SetupEventSystem();
        SetupInfoCanvas();

        var kalengTarget = PrepareTarget("Target_Kaleng", "kaleng", new Vector2(10f, 19.016394f), -14f);
        var botolTarget = PrepareTarget("Target_Botol", "botol", new Vector2(10f, 29.906542f), 0f);
        var akiTarget = PrepareTarget("Target_Aki", "aki", new Vector2(10f, 6.418967f), 14f);
        RemoveOldTargets();

        BuildKaleng(kalengTarget.transform);
        BuildBotol(botolTarget.transform);
        BuildAki(akiTarget.transform);

        if (arCamera != null)
        {
            Selection.activeGameObject = arCamera.gameObject;
        }

        var scene = SceneManager.GetActiveScene();
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        Debug.Log("Study case barang_di_meja selesai: target kaleng, botol, aki sudah memakai database Vuforia barang_di_meja dan object interaktif sudah dibuat.");
    }

    private static Camera SetupCamera()
    {
        var arCameraObject = GameObject.Find("ARCamera");
        var arCamera = arCameraObject != null ? arCameraObject.GetComponent<Camera>() : Camera.main;

        var defaultCamera = GameObject.Find("Main Camera");
        if (defaultCamera != null && arCameraObject != null && defaultCamera != arCameraObject)
        {
            UnityEngine.Object.DestroyImmediate(defaultCamera);
        }

        if (arCamera == null)
        {
            var cameraObject = new GameObject("ARCamera");
            arCamera = cameraObject.AddComponent<Camera>();
            cameraObject.AddComponent<AudioListener>();
        }

        arCamera.gameObject.tag = "MainCamera";
        arCamera.clearFlags = CameraClearFlags.SolidColor;
        arCamera.backgroundColor = new Color(0.05f, 0.07f, 0.09f);

        if (arCamera.GetComponent<PhysicsRaycaster>() == null)
        {
            arCamera.gameObject.AddComponent<PhysicsRaycaster>();
        }

        return arCamera;
    }

    private static void SetupEventSystem()
    {
        var eventSystem = UnityEngine.Object.FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var eventSystemObject = new GameObject("EventSystem");
            eventSystem = eventSystemObject.AddComponent<EventSystem>();
        }

        var inputSystemModuleType = Type.GetType("UnityEngine.InputSystem.UI.InputSystemUIInputModule, Unity.InputSystem");
        if (inputSystemModuleType != null && eventSystem.GetComponent(inputSystemModuleType) == null)
        {
            eventSystem.gameObject.AddComponent(inputSystemModuleType);
        }
        else if (inputSystemModuleType == null && eventSystem.GetComponent<StandaloneInputModule>() == null)
        {
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
        }
    }

    private static void SetupInfoCanvas()
    {
        DestroyIfExists("FoodInfoCanvas");

        var canvasObject = new GameObject("FoodInfoCanvas");
        var canvas = canvasObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        canvasObject.AddComponent<GraphicRaycaster>();

        var scaler = canvasObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1080f, 1920f);
        scaler.matchWidthOrHeight = 0.5f;

        var panel = CreateUiObject("InfoPanel", canvasObject.transform);
        var panelImage = panel.AddComponent<Image>();
        panelImage.color = new Color(0.06f, 0.07f, 0.09f, 0.94f);
        var panelRect = panel.GetComponent<RectTransform>();
        panelRect.anchorMin = new Vector2(0.06f, 0.05f);
        panelRect.anchorMax = new Vector2(0.94f, 0.30f);
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        var titleText = CreateText("TitleText", panel.transform, "Pilih Object Barang", 46, FontStyle.Bold, TextAnchor.UpperLeft);
        var titleRect = titleText.GetComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.06f, 0.62f);
        titleRect.anchorMax = new Vector2(0.82f, 0.92f);
        titleRect.offsetMin = Vector2.zero;
        titleRect.offsetMax = Vector2.zero;

        var descriptionText = CreateText("DescriptionText", panel.transform, "Tap object kaleng, botol, atau aki untuk melihat penjelasan.", 30, FontStyle.Normal, TextAnchor.UpperLeft);
        var descriptionRect = descriptionText.GetComponent<RectTransform>();
        descriptionRect.anchorMin = new Vector2(0.06f, 0.12f);
        descriptionRect.anchorMax = new Vector2(0.94f, 0.60f);
        descriptionRect.offsetMin = Vector2.zero;
        descriptionRect.offsetMax = Vector2.zero;

        var closeButtonObject = CreateUiObject("CloseButton", panel.transform);
        var closeButtonImage = closeButtonObject.AddComponent<Image>();
        closeButtonImage.color = new Color(0.82f, 0.20f, 0.14f, 1f);
        var closeButton = closeButtonObject.AddComponent<Button>();
        var closeRect = closeButtonObject.GetComponent<RectTransform>();
        closeRect.anchorMin = new Vector2(0.84f, 0.66f);
        closeRect.anchorMax = new Vector2(0.96f, 0.90f);
        closeRect.offsetMin = Vector2.zero;
        closeRect.offsetMax = Vector2.zero;

        var closeText = CreateText("CloseText", closeButtonObject.transform, "X", 36, FontStyle.Bold, TextAnchor.MiddleCenter);
        var closeTextRect = closeText.GetComponent<RectTransform>();
        closeTextRect.anchorMin = Vector2.zero;
        closeTextRect.anchorMax = Vector2.one;
        closeTextRect.offsetMin = Vector2.zero;
        closeTextRect.offsetMax = Vector2.zero;

        var controller = canvasObject.AddComponent<FoodInfoPanel>();
        controller.Configure(panel, titleText, descriptionText, closeButton);
    }

    private static GameObject PrepareTarget(string objectName, string trackableName, Vector2 size, float xPosition)
    {
        var target = GameObject.Find(objectName);
        if (target == null)
        {
            var template = FindImageTargetTemplate();
            target = template != null ? UnityEngine.Object.Instantiate(template) : new GameObject(objectName);
        }

        target.name = objectName;
        target.transform.position = new Vector3(xPosition, 0f, 0f);
        target.transform.rotation = Quaternion.identity;
        target.transform.localScale = Vector3.one;

        ClearGeneratedChildren(target.transform);
        ConfigurePredefinedTarget(target, trackableName, size);
        CreateTargetLabel(target.transform, "Target " + UppercaseFirst(trackableName));
        return target;
    }

    private static GameObject FindImageTargetTemplate()
    {
        var imageTarget = UnityEngine.Object.FindFirstObjectByType<Vuforia.ImageTargetBehaviour>(FindObjectsInactive.Include);
        return imageTarget != null ? imageTarget.gameObject : null;
    }

    private static void ConfigurePredefinedTarget(GameObject target, string trackableName, Vector2 size)
    {
        var imageTarget = target.GetComponent<Vuforia.ImageTargetBehaviour>();
        if (imageTarget == null)
        {
            imageTarget = target.AddComponent<Vuforia.ImageTargetBehaviour>();
        }

        imageTarget.ImageTargetType = Vuforia.ImageTargetType.PREDEFINED;
        imageTarget.SetWidth(size.x);
        imageTarget.SetHeight(size.y);

        SetPrivateField(typeof(Vuforia.ImageTargetBehaviour), imageTarget, "mImageTargetType", Vuforia.ImageTargetType.PREDEFINED);
        SetPrivateField(typeof(Vuforia.ImageTargetBehaviour), imageTarget, "mRuntimeTexture", null);
        SetPrivateField(typeof(Vuforia.ImageTargetBehaviour), imageTarget, "mWidth", size.x);
        SetPrivateField(typeof(Vuforia.ImageTargetBehaviour), imageTarget, "mHeight", size.y);
        SetPrivateField(typeof(Vuforia.DataSetTrackableBehaviour), imageTarget, "mDataSetPath", DatasetPath);
        SetPrivateField(typeof(Vuforia.ObserverBehaviour), imageTarget, "mTrackableName", trackableName);
        EditorUtility.SetDirty(imageTarget);
    }

    private static void SetPrivateField(Type ownerType, object target, string fieldName, object value)
    {
        var field = ownerType.GetField(fieldName, System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (field != null)
        {
            field.SetValue(target, value);
        }
    }

    private static void BuildKaleng(Transform parent)
    {
        var root = CreateObjectRoot(parent, "Object_Kaleng", "Kaleng", KalengDescription, new Vector3(0f, 0.95f, 0f), new Vector3(2.2f, 2.4f, 2.2f));
        CreatePrimitive("Badan_Kaleng", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 0.95f, 0f), Vector3.zero, new Vector3(0.9f, 0.95f, 0.9f), CanMaterial());
        CreatePrimitive("Tutup_Atas", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 1.92f, 0f), Vector3.zero, new Vector3(0.96f, 0.06f, 0.96f), MetalMaterial());
        CreatePrimitive("Tutup_Bawah", PrimitiveType.Cylinder, root.transform, new Vector3(0f, -0.02f, 0f), Vector3.zero, new Vector3(0.96f, 0.06f, 0.96f), MetalMaterial());
        CreatePrimitive("Label_Kaleng", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.95f, -0.92f), Vector3.zero, new Vector3(1.05f, 0.75f, 0.05f), LabelRedMaterial());
        CreateWorldText("Text_Kaleng", root.transform, "KALENG", new Vector3(0f, 1.0f, -0.98f), new Vector3(75f, 0f, 0f), 26, Color.white);
        FinalizeObject(root, "Kaleng", KalengDescription);
    }

    private static void BuildBotol(Transform parent)
    {
        var root = CreateObjectRoot(parent, "Object_Botol", "Botol", BotolDescription, new Vector3(0f, 1.6f, 0f), new Vector3(1.8f, 3.6f, 1.8f));
        CreatePrimitive("Badan_Botol", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 1.05f, 0f), Vector3.zero, new Vector3(0.65f, 1.05f, 0.65f), BottleMaterial());
        CreatePrimitive("Leher_Botol", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 2.35f, 0f), Vector3.zero, new Vector3(0.30f, 0.38f, 0.30f), BottleMaterial());
        CreatePrimitive("Tutup_Botol", PrimitiveType.Cylinder, root.transform, new Vector3(0f, 2.82f, 0f), Vector3.zero, new Vector3(0.36f, 0.12f, 0.36f), CapBlueMaterial());
        CreatePrimitive("Label_Botol", PrimitiveType.Cube, root.transform, new Vector3(0f, 1.05f, -0.67f), Vector3.zero, new Vector3(0.95f, 0.55f, 0.05f), LabelBlueMaterial());
        CreateWorldText("Text_Botol", root.transform, "BOTOL", new Vector3(0f, 1.08f, -0.73f), new Vector3(75f, 0f, 0f), 24, Color.white);
        FinalizeObject(root, "Botol", BotolDescription);
    }

    private static void BuildAki(Transform parent)
    {
        var root = CreateObjectRoot(parent, "Object_Aki", "Aki", AkiDescription, new Vector3(0f, 0.55f, 0f), new Vector3(2.8f, 1.5f, 1.8f));
        CreatePrimitive("Badan_Aki", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.55f, 0f), Vector3.zero, new Vector3(2.2f, 1.1f, 1.35f), BatteryBodyMaterial());
        CreatePrimitive("Label_Aki", PrimitiveType.Cube, root.transform, new Vector3(0f, 0.58f, -0.70f), Vector3.zero, new Vector3(1.45f, 0.55f, 0.05f), LabelYellowMaterial());
        CreatePrimitive("Terminal_Plus", PrimitiveType.Cylinder, root.transform, new Vector3(-0.62f, 1.22f, 0.28f), Vector3.zero, new Vector3(0.22f, 0.16f, 0.22f), PositiveTerminalMaterial());
        CreatePrimitive("Terminal_Minus", PrimitiveType.Cylinder, root.transform, new Vector3(0.62f, 1.22f, 0.28f), Vector3.zero, new Vector3(0.22f, 0.16f, 0.22f), NegativeTerminalMaterial());
        CreateWorldText("Text_Aki", root.transform, "AKI", new Vector3(0f, 0.62f, -0.76f), new Vector3(75f, 0f, 0f), 30, Color.black);
        CreateWorldText("Plus", root.transform, "+", new Vector3(-0.62f, 1.42f, 0.28f), new Vector3(90f, 0f, 0f), 24, Color.red);
        CreateWorldText("Minus", root.transform, "-", new Vector3(0.62f, 1.42f, 0.28f), new Vector3(90f, 0f, 0f), 24, Color.blue);
        FinalizeObject(root, "Aki", AkiDescription);
    }

    private static GameObject CreateObjectRoot(Transform parent, string objectName, string title, string description, Vector3 colliderCenter, Vector3 colliderSize)
    {
        var root = new GameObject(objectName);
        root.transform.SetParent(parent, false);
        root.transform.localPosition = new Vector3(0f, 0.05f, 0f);
        root.transform.localRotation = Quaternion.identity;
        root.transform.localScale = Vector3.one;
        root.AddComponent<FoodItem>().Configure(title, description);

        var collider = root.AddComponent<BoxCollider>();
        collider.center = colliderCenter;
        collider.size = colliderSize;
        return root;
    }

    private static void FinalizeObject(GameObject root, string title, string description)
    {
        var colliders = root.GetComponentsInChildren<Collider>();
        foreach (var objectCollider in colliders)
        {
            var item = objectCollider.GetComponent<FoodItem>();
            if (item == null)
            {
                item = objectCollider.gameObject.AddComponent<FoodItem>();
            }

            item.Configure(title, description);
        }
    }

    private static GameObject CreatePrimitive(string objectName, PrimitiveType primitiveType, Transform parent, Vector3 localPosition, Vector3 localRotation, Vector3 localScale, Material material)
    {
        var primitive = GameObject.CreatePrimitive(primitiveType);
        primitive.name = objectName;
        primitive.transform.SetParent(parent, false);
        primitive.transform.localPosition = localPosition;
        primitive.transform.localEulerAngles = localRotation;
        primitive.transform.localScale = localScale;

        var renderer = primitive.GetComponent<Renderer>();
        if (renderer != null)
        {
            renderer.sharedMaterial = material;
        }

        return primitive;
    }

    private static TextMesh CreateWorldText(string objectName, Transform parent, string text, Vector3 localPosition, Vector3 localRotation, int fontSize, Color color)
    {
        var textObject = new GameObject(objectName);
        textObject.transform.SetParent(parent, false);
        textObject.transform.localPosition = localPosition;
        textObject.transform.localEulerAngles = localRotation;
        textObject.transform.localScale = Vector3.one * 0.08f;

        var mesh = textObject.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = fontSize;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = color;
        return mesh;
    }

    private static void CreateTargetLabel(Transform parent, string text)
    {
        var label = new GameObject("TargetLabel");
        label.transform.SetParent(parent, false);
        label.transform.localPosition = new Vector3(0f, 0.02f, -4.7f);
        label.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
        label.transform.localScale = Vector3.one * 0.5f;

        var mesh = label.AddComponent<TextMesh>();
        mesh.text = text;
        mesh.fontSize = 48;
        mesh.anchor = TextAnchor.MiddleCenter;
        mesh.alignment = TextAlignment.Center;
        mesh.color = Color.white;
    }

    private static Text CreateText(string objectName, Transform parent, string text, int fontSize, FontStyle fontStyle, TextAnchor alignment)
    {
        var textObject = CreateUiObject(objectName, parent);
        var uiText = textObject.AddComponent<Text>();
        uiText.text = text;
        uiText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        uiText.fontSize = fontSize;
        uiText.fontStyle = fontStyle;
        uiText.alignment = alignment;
        uiText.color = Color.white;
        uiText.horizontalOverflow = HorizontalWrapMode.Wrap;
        uiText.verticalOverflow = VerticalWrapMode.Overflow;
        return uiText;
    }

    private static GameObject CreateUiObject(string objectName, Transform parent)
    {
        var uiObject = new GameObject(objectName);
        uiObject.transform.SetParent(parent, false);
        uiObject.AddComponent<RectTransform>();
        return uiObject;
    }

    private static void ClearGeneratedChildren(Transform target)
    {
        for (var i = target.childCount - 1; i >= 0; i--)
        {
            var child = target.GetChild(i);
            if (child.name.StartsWith("Food_") || child.name.StartsWith("Object_") || child.name == "Cube" || child.name == "Root" || child.name == "ImageTargetPreviewRoot" || child.name == "TargetLabel")
            {
                UnityEngine.Object.DestroyImmediate(child.gameObject);
            }
        }
    }

    private static void RemoveOldTargets()
    {
        DestroyIfExists("ImageTarget");
        DestroyIfExists("Target_Bakso");
        DestroyIfExists("Target_MieAyam");
        DestroyIfExists("Target_Soto");
    }

    private static void DestroyIfExists(string objectName)
    {
        var found = GameObject.Find(objectName);
        if (found != null)
        {
            UnityEngine.Object.DestroyImmediate(found);
        }
    }

    private static string UppercaseFirst(string value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return value;
        }

        return char.ToUpperInvariant(value[0]) + value.Substring(1);
    }

    private static Material CanMaterial()
    {
        return GetMaterial("Object_Can_Red", new Color(0.80f, 0.09f, 0.06f));
    }

    private static Material BottleMaterial()
    {
        return GetMaterial("Object_Bottle_Clear", new Color(0.34f, 0.72f, 0.95f, 0.72f));
    }

    private static Material MetalMaterial()
    {
        return GetMaterial("Object_Metal", new Color(0.72f, 0.72f, 0.68f));
    }

    private static Material LabelRedMaterial()
    {
        return GetMaterial("Object_Label_Red", new Color(0.98f, 0.32f, 0.18f));
    }

    private static Material LabelBlueMaterial()
    {
        return GetMaterial("Object_Label_Blue", new Color(0.08f, 0.32f, 0.88f));
    }

    private static Material LabelYellowMaterial()
    {
        return GetMaterial("Object_Label_Yellow", new Color(1f, 0.82f, 0.12f));
    }

    private static Material CapBlueMaterial()
    {
        return GetMaterial("Object_Cap_Blue", new Color(0.02f, 0.12f, 0.78f));
    }

    private static Material BatteryBodyMaterial()
    {
        return GetMaterial("Object_Battery_Body", new Color(0.08f, 0.08f, 0.08f));
    }

    private static Material PositiveTerminalMaterial()
    {
        return GetMaterial("Object_Terminal_Positive", new Color(0.90f, 0.05f, 0.04f));
    }

    private static Material NegativeTerminalMaterial()
    {
        return GetMaterial("Object_Terminal_Negative", new Color(0.04f, 0.18f, 0.90f));
    }

    private static Material GetMaterial(string materialName, Color color)
    {
        var folder = "Assets/Materials";
        if (!AssetDatabase.IsValidFolder(folder))
        {
            AssetDatabase.CreateFolder("Assets", "Materials");
        }

        var path = folder + "/" + materialName + ".mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
            AssetDatabase.CreateAsset(material, path);
        }

        material.color = color;
        EditorUtility.SetDirty(material);
        return material;
    }
}
