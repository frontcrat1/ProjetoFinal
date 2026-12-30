using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

/// Um varão: desliza no eixo Z local da mesa e roda sobre si próprio.
[RequireComponent(typeof(Rigidbody))]
public class FoosballRod : MonoBehaviour
{
    public XRSimpleInteractable pega;      // vazio nos varões sem controlo
    public float travel = 0.1f;            // metros para cada lado
    public float twistMultiplier = 2.5f;   // rotação do pulso -> rotação do varão
    public float maxSpinSpeed = 1440f;     // graus por segundo

    Rigidbody rb;
    Vector3 startPos, lastHandPos;
    Quaternion lastHandRot;
    Transform hand;
    float offset, targetOffset, angle, targetAngle;

    Vector3 Axis => transform.parent.TransformDirection(Vector3.forward).normalized;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        startPos = transform.localPosition;
    }

    void OnEnable()
    {
        if (pega == null) return;
        pega.selectEntered.AddListener(Grab);
        pega.selectExited.AddListener(Release);
    }

    void OnDisable()
    {
        if (pega == null) return;
        pega.selectEntered.RemoveListener(Grab);
        pega.selectExited.RemoveListener(Release);
    }

    void Grab(SelectEnterEventArgs args)
    {
        hand = args.interactorObject.transform;
        lastHandPos = hand.position;
        lastHandRot = hand.rotation;
    }

    void Release(SelectExitEventArgs args) => hand = null;

    void Update()
    {
        if (hand == null) return;
        Vector3 axis = Axis;

        float move = Vector3.Dot(hand.position - lastHandPos, axis);
        targetOffset = Mathf.Clamp(targetOffset + move, -travel, travel);

        // Só conta a parte da rotação da mão que é em torno do varão.
        Quaternion d = hand.rotation * Quaternion.Inverse(lastHandRot);
        float twist = 2f * Mathf.Atan2(Vector3.Dot(new Vector3(d.x, d.y, d.z), axis), d.w) * Mathf.Rad2Deg;
        targetAngle += Mathf.DeltaAngle(0f, twist) * twistMultiplier;

        lastHandPos = hand.position;
        lastHandRot = hand.rotation;
    }

    void FixedUpdate()
    {
        offset = targetOffset;
        angle = Mathf.MoveTowards(angle, targetAngle, maxSpinSpeed * Time.fixedDeltaTime);
        rb.MovePosition(transform.parent.TransformPoint(startPos + Vector3.forward * offset));
        rb.MoveRotation(transform.parent.rotation * Quaternion.AngleAxis(angle, Vector3.forward));
    }

    [ContextMenu("Teste: rodar")]
    void TestSpin() => targetAngle += 360f;
}