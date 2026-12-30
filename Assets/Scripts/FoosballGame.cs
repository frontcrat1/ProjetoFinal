using TMPro;
using UnityEngine;

/// Bola, golos e marcador.
public class FoosballGame : MonoBehaviour
{
    public Rigidbody ball;
    public Transform ballSpawn;

    int myGoals, theirGoals;
    float stuckTime, goalLock;
    TextMeshPro hud;

    void Awake() => Time.fixedDeltaTime = 1f / 180f; // física mais precisa para a bola

    void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            var go = new GameObject("Marcador");
            go.transform.SetParent(cam.transform, false);
            go.transform.localPosition = new Vector3(-0.2f, 0.17f, 0.8f); // canto superior esquerdo
            hud = go.AddComponent<TextMeshPro>();
            hud.rectTransform.sizeDelta = new Vector2(0.3f, 0.1f);
            hud.fontSize = 0.35f;
            hud.alignment = TextAlignmentOptions.TopLeft;
        }
        UpdateHud();
        ResetBall();
    }

    void FixedUpdate()
    {
        // Repõe a bola se ficar parada ou sair da mesa.
        Vector3 p = transform.InverseTransformPoint(ball.position);
        stuckTime = ball.linearVelocity.magnitude < 0.02f ? stuckTime + Time.fixedDeltaTime : 0f;
        if (Time.time < goalLock) return; // depois de um golo, o Invoke trata da bola
        if (stuckTime > 6f || p.y < -0.3f || Mathf.Abs(p.x) > 1f || Mathf.Abs(p.z) > 0.6f)
            ResetBall();
    }

    public void Goal(bool mine)
    {
        if (Time.time < goalLock) return;
        goalLock = Time.time + 1f;
        if (mine) myGoals++; else theirGoals++;
        UpdateHud();
        Invoke(nameof(ResetBall), 0.8f);
    }

    void UpdateHud()
    {
        if (hud != null) hud.text = $"Golos: {myGoals}\n<size=70%>Adversário: {theirGoals}</size>";
    }

    [ContextMenu("Teste: repor bola")]
    public void ResetBall()
    {
        stuckTime = 0f;
        ball.position = ballSpawn.position;
        ball.transform.position = ballSpawn.position;
        ball.angularVelocity = Vector3.zero;
        ball.linearVelocity = transform.TransformDirection(
            new Vector3(Random.Range(-0.1f, 0.1f), 0f, Random.Range(-0.15f, 0.15f)));
    }

    [ContextMenu("Teste: golo meu")]
    void TestGoal()
    {
        Vector3 p = transform.TransformPoint(new Vector3(0.575f, 0.02f, 0f));
        ball.position = p;
        ball.transform.position = p;
        ball.linearVelocity = transform.TransformDirection(Vector3.right * 1.5f);
    }

    [ContextMenu("Mostrar/esconder placeholder")]
    void TogglePlaceholder()
    {
        foreach (var item in GetComponentsInChildren<Placeholder>(true))
        {
            var r = item.GetComponent<Renderer>();
            r.enabled = !r.enabled;
        }
    }
}