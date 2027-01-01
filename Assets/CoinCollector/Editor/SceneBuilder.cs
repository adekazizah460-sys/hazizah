using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

public static class SceneBuilder
{
    const string Root = "Assets/CoinCollector/";
    static readonly Dictionary<Color, Material> mats = new Dictionary<Color, Material>();

    [MenuItem("Tools/Coin Collector/Buat Scene Game")]
    public static void Build()
    {
#if !ENABLE_LEGACY_INPUT_MANAGER
        EditorUtility.DisplayDialog("Input", "Ubah Project Settings > Player > Active Input Handling menjadi Both, lalu restart Unity.", "OK");
        return;
#else
        if (Resources.Load("TMP Settings") == null)
        {
            EditorUtility.DisplayDialog("TextMeshPro", "Jalankan dulu Window > TextMeshPro > Import TMP Essential Resources.", "OK");
            return;
        }
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        mats.Clear();
        Random.InitState(7);

        Environment();
        var player = Player();

        var cam = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(CameraFollow));
        cam.tag = "MainCamera";
        cam.transform.position = new Vector3(0, 5, -8);
        cam.GetComponent<CameraFollow>().target = player.transform;
        player.cameraTransform = cam.transform;

        var gm = new GameObject("GameManager").AddComponent<GameManager>();
        gm.sfxSource = gm.gameObject.AddComponent<AudioSource>();
        gm.sfxSource.playOnAwake = false;
        gm.coinSound = Clip("coin");
        gm.uiManager = UI();

        var music = new GameObject("Music").AddComponent<AudioSource>();
        music.clip = Clip("music");
        music.loop = true;
        music.volume = 0.3f;

        Coins();

        EditorSceneManager.SaveScene(scene, Root + "Game.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(Root + "Game.unity", true) };
        Debug.Log("Scene selesai dibuat. Tekan Play!");
#endif
    }

    static AudioClip Clip(string n) => AssetDatabase.LoadAssetAtPath<AudioClip>(Root + "Audio/" + n + ".wav");

    static Material Mat(Color c)
    {
        if (mats.TryGetValue(c, out var m)) return m;
        var shader = Shader.Find(GraphicsSettings.currentRenderPipeline != null ? "Universal Render Pipeline/Lit" : "Standard");
        m = new Material(shader) { color = c };
        return mats[c] = m;
    }

    static GameObject Part(PrimitiveType type, string name, Transform parent, Vector3 pos, Vector3 scale, Color c, bool solid = false)
    {
        var g = GameObject.CreatePrimitive(type);
        g.name = name;
        g.transform.SetParent(parent, false);
        g.transform.localPosition = pos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        if (!solid) Object.DestroyImmediate(g.GetComponent<Collider>());
        return g;
    }

    static Transform Group(string name, Vector3 pos, Transform parent = null)
    {
        var t = new GameObject(name).transform;
        t.SetParent(parent, false);
        t.localPosition = pos;
        return t;
    }

    static void Environment()
    {
        var env = Group("Environment", Vector3.zero);
        Part(PrimitiveType.Cube, "Rumput", env, new Vector3(0, -0.5f, 0), new Vector3(80, 1, 80), new Color(0.3f, 0.65f, 0.2f), true);
        var road = new Color(0.65f, 0.5f, 0.32f);
        Part(PrimitiveType.Cube, "Jalan Utara-Selatan", env, new Vector3(0, 0.01f, 0), new Vector3(5, 0.02f, 80), road);
        Part(PrimitiveType.Cube, "Jalan Timur-Barat", env, new Vector3(0, 0.015f, 8), new Vector3(80, 0.02f, 4), road);

        // Dinding tak terlihat di tepi map
        for (int i = 0; i < 4; i++)
        {
            var wall = Group("Batas", Quaternion.Euler(0, i * 90, 0) * new Vector3(0, 5, 40.5f), env);
            wall.rotation = Quaternion.Euler(0, i * 90, 0);
            wall.gameObject.AddComponent<BoxCollider>().size = new Vector3(82, 10, 1);
        }

        Vector3[] houses = { new Vector3(-13, 0, 18), new Vector3(14, 0, 20), new Vector3(-16, 0, -12), new Vector3(17, 0, -16) };
        foreach (var p in houses)
        {
            var h = Group("Rumah", p, env);
            Part(PrimitiveType.Cube, "Dinding", h, new Vector3(0, 1.5f, 0), new Vector3(6, 3, 5), new Color(0.95f, 0.85f, 0.65f), true);
            for (int s = -1; s <= 1; s += 2)
            {
                var roof = Part(PrimitiveType.Cube, "Atap", h, new Vector3(s * 1.6f, 3.8f, 0), new Vector3(3.9f, 0.3f, 5.6f), new Color(0.75f, 0.2f, 0.15f), true);
                roof.transform.localRotation = Quaternion.Euler(0, 0, -s * 30);
            }
            Part(PrimitiveType.Cube, "Pintu", h, new Vector3(0, 1, -2.52f), new Vector3(1.2f, 2, 0.1f), new Color(0.4f, 0.22f, 0.1f));
            for (int s = -1; s <= 1; s += 2)
                Part(PrimitiveType.Cube, "Jendela", h, new Vector3(s * 2, 1.7f, -2.52f), new Vector3(1, 1, 0.1f), new Color(0.4f, 0.75f, 1f));
        }

        for (int i = 0; i < 45; i++)
        {
            var t = Group("Pohon", FreeSpot(), env);
            Part(PrimitiveType.Cylinder, "Batang", t, new Vector3(0, 1.2f, 0), new Vector3(0.6f, 1.2f, 0.6f), new Color(0.45f, 0.28f, 0.12f), true);
            var leaf = new Color(0.1f, 0.42f, 0.14f);
            Part(PrimitiveType.Sphere, "Daun", t, new Vector3(0, 3, 0), Vector3.one * 2.6f, leaf);
            Part(PrimitiveType.Sphere, "Daun", t, new Vector3(0, 4.2f, 0), Vector3.one * 1.7f, leaf);
        }

        for (int i = 0; i < 25; i++)
        {
            var size = new Vector3(Random.Range(1f, 2f), Random.Range(0.6f, 1.2f), Random.Range(1f, 2f));
            var rock = Part(PrimitiveType.Sphere, "Batu", env, FreeSpot() + Vector3.up * size.y * 0.2f, size, Color.gray);
            rock.AddComponent<MeshCollider>().convex = true;
        }

        Color[] flowers = { Color.red, Color.yellow, Color.white, Color.magenta };
        for (int i = 0; i < 200; i++)
            Part(PrimitiveType.Sphere, "Bunga", env, FreeSpot() + Vector3.up * 0.15f, Vector3.one * 0.25f, flowers[i % 4]);

        var sun = new GameObject("Matahari").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.color = new Color(1f, 0.93f, 0.78f);
        sun.intensity = 1.2f;
        sun.shadows = LightShadows.Soft;
        sun.transform.rotation = Quaternion.Euler(35, -30, 0);

        var sky = new Material(Shader.Find("Skybox/Procedural"));
        sky.SetFloat("_SunSize", 0.07f);
        RenderSettings.skybox = sky;
        RenderSettings.sun = sun;
        RenderSettings.ambientMode = AmbientMode.Trilight;
        RenderSettings.ambientSkyColor = new Color(0.6f, 0.7f, 0.9f);
        RenderSettings.ambientEquatorColor = new Color(0.5f, 0.55f, 0.5f);
        RenderSettings.ambientGroundColor = new Color(0.25f, 0.25f, 0.2f);
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.7f, 0.82f, 0.95f);
        RenderSettings.fogStartDistance = 35;
        RenderSettings.fogEndDistance = 110;
    }

    // Posisi acak di luar jalan, area rumah, dan titik awal pemain
    static Vector3 FreeSpot()
    {
        while (true)
        {
            var p = new Vector3(Random.Range(-37f, 37f), 0, Random.Range(-37f, 37f));
            bool road = Mathf.Abs(p.x) < 5 || Mathf.Abs(p.z - 8) < 4.5f;
            bool house = Vector3.Distance(p, new Vector3(-13, 0, 18)) < 7 || Vector3.Distance(p, new Vector3(14, 0, 20)) < 7
                      || Vector3.Distance(p, new Vector3(-16, 0, -12)) < 7 || Vector3.Distance(p, new Vector3(17, 0, -16)) < 7;
            if (!road && !house) return p;
        }
    }

    static PlayerMovement Player()
    {
        var root = Group("Player", new Vector3(0, 0.05f, -5));
        root.gameObject.tag = "Player";
        var col = root.gameObject.AddComponent<CapsuleCollider>();
        col.center = Vector3.up;
        col.height = 2;
        col.radius = 0.4f;
        // Material tanpa gesekan agar pemain tidak menempel di dinding
#if UNITY_6000_0_OR_NEWER
        var slick = new PhysicsMaterial { dynamicFriction = 0, staticFriction = 0, frictionCombine = PhysicsMaterialCombine.Minimum };
#else
        var slick = new PhysicMaterial { dynamicFriction = 0, staticFriction = 0, frictionCombine = PhysicMaterialCombine.Minimum };
#endif
        col.sharedMaterial = slick;
        root.gameObject.AddComponent<Rigidbody>();
        var move = root.gameObject.AddComponent<PlayerMovement>();
        move.audioSource = root.gameObject.AddComponent<AudioSource>();
        move.audioSource.playOnAwake = false;
        move.jumpSound = Clip("jump");

        var skin = new Color(1f, 0.78f, 0.6f);
        var shirt = new Color(0.1f, 0.4f, 0.9f);
        var pants = new Color(0.15f, 0.15f, 0.3f);
        var anim = root.gameObject.AddComponent<PlayerAnimator>();
        anim.movement = move;
        anim.body = Group("Body", new Vector3(0, 0.85f, 0), root);
        Part(PrimitiveType.Cube, "Badan", anim.body, new Vector3(0, 0.35f, 0), new Vector3(0.65f, 0.7f, 0.4f), shirt);
        Part(PrimitiveType.Sphere, "Kepala", anim.body, new Vector3(0, 0.98f, 0), Vector3.one * 0.55f, skin);
        Part(PrimitiveType.Cylinder, "Topi", anim.body, new Vector3(0, 1.23f, 0), new Vector3(0.5f, 0.08f, 0.5f), Color.red);
        for (int s = -1; s <= 1; s += 2)
            Part(PrimitiveType.Sphere, "Mata", anim.body, new Vector3(s * 0.11f, 1.03f, 0.25f), Vector3.one * 0.08f, Color.black);
        anim.leftArm = Limb("LenganKiri", anim.body, new Vector3(-0.44f, 0.65f, 0), skin);
        anim.rightArm = Limb("LenganKanan", anim.body, new Vector3(0.44f, 0.65f, 0), skin);
        anim.leftLeg = Limb("KakiKiri", root, new Vector3(-0.18f, 0.85f, 0), pants);
        anim.rightLeg = Limb("KakiKanan", root, new Vector3(0.18f, 0.85f, 0), pants);
        return move;
    }

    static Transform Limb(string name, Transform parent, Vector3 pivot, Color c)
    {
        var t = Group(name, pivot, parent);
        Part(PrimitiveType.Cube, "Mesh", t, new Vector3(0, -0.4f, 0), new Vector3(0.23f, 0.8f, 0.25f), c);
        return t;
    }

    static void Coins()
    {
        var group = Group("Koin", Vector3.zero);
        var gold = Mat(new Color(1f, 0.78f, 0.05f));
        gold.SetFloat("_Metallic", 0.6f);
        gold.EnableKeyword("_EMISSION");
        gold.SetColor("_EmissionColor", new Color(0.35f, 0.22f, 0f));

        var spots = new List<Vector3>();
        for (int z = -35; z <= 35; z += 5) if (z != -5) spots.Add(new Vector3(0, 0, z));
        for (int x = -35; x <= 35; x += 5) if (x != 0) spots.Add(new Vector3(x, 0, 8));
        for (int i = 0; i < 35; i++)
        {
            var p = FreeSpot();
            // Hindari koin tertanam di pohon atau batu
            Physics.SyncTransforms();
            if (!Physics.CheckSphere(p + Vector3.up, 0.7f)) spots.Add(p);
        }

        foreach (var p in spots)
        {
            var coin = Group("Coin", p + Vector3.up, group);
            var trigger = coin.gameObject.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 0.6f;
            coin.gameObject.AddComponent<Coin>();
            var disc = Part(PrimitiveType.Cylinder, "Model", coin, Vector3.zero, new Vector3(0.9f, 0.07f, 0.9f), gold.color);
            disc.transform.localRotation = Quaternion.Euler(90, 0, 0);
        }
    }

    static UIManager UI()
    {
        var go = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        go.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = go.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

        var ui = go.AddComponent<UIManager>();
        var tl = new Vector2(0, 1);
        ui.scoreText = Text(go.transform, "ScoreText", "Koin: 0", tl, new Vector2(280, -70), 56);
        ui.timerText = Text(go.transform, "TimerText", "Waktu: 02:00", Vector2.one, new Vector2(-280, -70), 56);
        Text(go.transform, "Info", "WASD/Panah: gerak | Shift: lari | Space: lompat | Q/E: kamera", new Vector2(0.5f, 0), new Vector2(0, 40), 30);

        var panel = new GameObject("GameOverPanel", typeof(Image));
        panel.transform.SetParent(go.transform, false);
        var rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.sizeDelta = Vector2.zero;
        panel.GetComponent<Image>().color = new Color(0, 0, 0, 0.75f);
        var mid = new Vector2(0.5f, 0.5f);
        Text(panel.transform, "Title", "GAME OVER", mid, new Vector2(0, 180), 110);
        ui.finalScoreText = Text(panel.transform, "FinalScoreText", "Total Koin: 0", mid, new Vector2(0, 30), 60);

        var button = new GameObject("RestartButton", typeof(Image), typeof(Button));
        button.transform.SetParent(panel.transform, false);
        var br = button.GetComponent<RectTransform>();
        br.sizeDelta = new Vector2(360, 110);
        br.anchoredPosition = new Vector2(0, -130);
        button.GetComponent<Image>().color = new Color(0.15f, 0.65f, 0.25f);
        Text(button.transform, "Label", "RESTART (R)", mid, Vector2.zero, 42);
        ui.restartButton = button.GetComponent<Button>();
        ui.gameOverPanel = panel;
        panel.SetActive(false);
        return ui;
    }

    static TMP_Text Text(Transform parent, string name, string value, Vector2 anchor, Vector2 pos, float size)
    {
        var t = new GameObject(name).AddComponent<TextMeshProUGUI>();
        t.transform.SetParent(parent, false);
        t.text = value;
        t.fontSize = size;
        t.alignment = TextAlignmentOptions.Center;
        t.raycastTarget = false;
        var r = t.rectTransform;
        r.anchorMin = r.anchorMax = anchor;
        r.anchoredPosition = pos;
        r.sizeDelta = new Vector2(name == "Info" ? 1500 : 800, 140);
        return t;
    }
}
