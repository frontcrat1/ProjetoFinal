using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public static class FoosballBuilder
{
    const string Folder = "Assets/Matraquilhos/Gerado";
    static PhysicsMaterial bounce;

    [MenuItem("Tools/Matraquilhos/Criar placeholder")]
    static void Build()
    {
        var existing = GameObject.Find("Matraquilhos");
        if (existing != null) { Selection.activeGameObject = existing; Debug.LogWarning("Já existe. Apaga-o para recriar."); return; }

        if (!AssetDatabase.IsValidFolder("Assets/Matraquilhos")) AssetDatabase.CreateFolder("Assets", "Matraquilhos");
        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Matraquilhos", "Gerado");

        bounce = new PhysicsMaterial("Ressalto")
        {
            bounciness = 0.5f,
            dynamicFriction = 0.15f,
            staticFriction = 0.15f,
            bounceCombine = PhysicsMaterialCombine.Average
        };
        AssetDatabase.CreateAsset(bounce, Folder + "/Ressalto.physicMaterial");

        Material green = Mat("Campo", new Color(0.1f, 0.5f, 0.2f)), wood = Mat("Madeira", new Color(0.35f, 0.2f, 0.1f)),
                 red = Mat("Vermelho", new Color(0.8f, 0.1f, 0.1f)), blue = Mat("Azul", new Color(0.1f, 0.25f, 0.8f)),
                 metal = Mat("Metal", new Color(0.7f, 0.7f, 0.72f)), white = Mat("Bola", Color.white);

        var root = new GameObject("Matraquilhos");
        var game = root.AddComponent<FoosballGame>();
        Empty("ModeloFinal", root.transform, Vector3.zero);
        var table = Empty("Mesa", root.transform, Vector3.zero);

        Box("Campo", table, new Vector3(0, -0.01f, 0), new Vector3(1.2f, 0.02f, 0.68f), green);
        foreach (int s in new[] { -1, 1 })
        {
            Box("ParedeLateral", table, new Vector3(0, 0.03f, s * 0.355f), new Vector3(1.26f, 0.08f, 0.03f), wood);
            foreach (int z in new[] { -1, 1 })
                Box("ParedeTopo", table, new Vector3(s * 0.615f, 0.03f, z * 0.22f), new Vector3(0.03f, 0.08f, 0.24f), wood);
            foreach (int z in new[] { -1, 1 })
            {
                var leg = Box("Perna", table, new Vector3(s * 0.55f, -0.44f, z * 0.3f), new Vector3(0.07f, 0.82f, 0.07f), wood);
                Object.DestroyImmediate(leg.GetComponent<Collider>());
            }

            var goal = Empty(s > 0 ? "BalizaAzul" : "BalizaVermelha", table, new Vector3(s * 0.66f, -0.02f, 0));
            var trigger = goal.gameObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(0.08f, 0.12f, 0.22f);
            var g = goal.gameObject.AddComponent<Goal>();
            g.game = game;
            g.countsForMe = s > 0;
        }

        // Tampa invisível para a bola não saltar para fora.
        var lid = Empty("Tampa", table, new Vector3(0, 0.15f, 0)).gameObject.AddComponent<BoxCollider>();
        lid.size = new Vector3(1.26f, 0.02f, 0.68f);

        int[] men = { 1, 2, 3, 5, 5, 3, 2, 1 };
        bool[] isRed = { true, true, false, true, false, true, false, false };
        float[] spacing = { 0, 0, 0.24f, 0.2f, 0, 0.125f };
        float[] travel = { 0, 0.12f, 0.2f, 0.12f, 0, 0.07f };

        for (int i = 0; i < 8; i++)
        {
            int n = men[i];
            var rod = Empty($"Varao{i + 1}_{(isRed[i] ? "Vermelho" : "Azul")}", root.transform,
                            new Vector3(-0.525f + i * 0.15f, 0.08f, 0));
            var rb = rod.gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;
            rb.interpolation = RigidbodyInterpolation.Interpolate;
            rb.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
            var visual = Empty("Visual", rod, Vector3.zero);
            var logic = rod.gameObject.AddComponent<FoosballRod>();
            logic.travel = travel[n];

            float half = 0.42f + travel[n];
            Cylinder("Barra", visual, Vector3.zero, 0.016f, half * 2f, metal, false);

            for (int m = 0; m < n; m++)
            {
                float z = (m - (n - 1) / 2f) * spacing[n];
                Box("Boneco", rod, new Vector3(0, -0.03f, z), new Vector3(0.022f, 0.09f, 0.03f), isRed[i] ? red : blue);
            }

            // Pegas vermelhas do lado -Z (jogador), azuis do lado +Z.
            var handle = Cylinder("Pega", rod, new Vector3(0, 0, (isRed[i] ? -1 : 1) * half), 0.04f, 0.12f,
                                  isRed[i] ? red : blue, true);
            logic.pega = handle.AddComponent<XRSimpleInteractable>();
        }

        var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ball.name = "Bola";
        ball.transform.SetParent(root.transform, false);
        ball.transform.localPosition = new Vector3(0, 0.02f, 0);
        ball.transform.localScale = Vector3.one * 0.035f;
        Paint(ball, white);
        var col = ball.GetComponent<Collider>();
        col.sharedMaterial = bounce;
        col.contactOffset = 0.002f;
        var body = ball.AddComponent<Rigidbody>();
        body.mass = 0.02f;
        body.linearDamping = 0.15f;
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode.ContinuousSpeculative;
        game.ball = body;
        game.ballSpawn = Empty("PontoBola", root.transform, new Vector3(0, 0.02f, 0));

        root.transform.position = new Vector3(0, 0.85f, 0.8f);
        Undo.RegisterCreatedObjectUndo(root, "Criar matraquilhos");
        Selection.activeGameObject = root;
        AssetDatabase.SaveAssets();
    }

    static Material Mat(string name, Color color)
    {
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        var m = new Material(shader != null ? shader : Shader.Find("Standard")) { color = color };
        AssetDatabase.CreateAsset(m, $"{Folder}/{name}.mat");
        return m;
    }

    static Transform Empty(string name, Transform parent, Vector3 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        return go.transform;
    }

    static void Paint(GameObject go, Material m)
    {
        go.GetComponent<Renderer>().sharedMaterial = m;
        go.AddComponent<Placeholder>();
    }

    static GameObject Box(string name, Transform parent, Vector3 pos, Vector3 size, Material m)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = size;
        var col = go.GetComponent<Collider>();
        col.sharedMaterial = bounce;
        col.contactOffset = 0.002f;
        Paint(go, m);
        return go;
    }

    // Cilindro deitado ao longo de Z.
    static GameObject Cylinder(string name, Transform parent, Vector3 pos, float diameter, float length, Material m, bool collider)
    {
        var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        go.name = name;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localRotation = Quaternion.Euler(90, 0, 0);
        go.transform.localScale = new Vector3(diameter, length / 2f, diameter);
        if (!collider) Object.DestroyImmediate(go.GetComponent<Collider>());
        Paint(go, m);
        return go;
    }
}