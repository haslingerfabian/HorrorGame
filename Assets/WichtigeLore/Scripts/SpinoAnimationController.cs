using UnityEngine;
using UnityEngine.AI;

public class SpinoAnimationController : MonoBehaviour
{
    [Header("Speed (match SpinoController)")]
    public float fullSpeed = 22f;
    public float strideLength = 5f;

    [Header("Bobbing (up / down)")]
    public float bobHeight = 0.8f;

    [Header("Side sway")]
    public float swayDistance = 0.4f;
    public float swayRoll = 4f;
    public float swayYaw = 3f;

    [Header("Leaning")]
    public float runLean = 6f;
    public float turnLean = 0.08f;
    public float maxTurnLean = 12f;

    [Header("Looking at the player")]
    public float maxLookAngle = 25f;
    public float lookDistance = 60f;

    [Header("Lunge (when very close)")]
    public float lungeDistance = 30f;
    public float lungePitch = 14f;
    public float lungeForward = 2f;

    [Header("Smoothing")]
    public float smoothing = 8f;

    [Header("Optional footsteps")]
    public AudioSource footstepSource;
    public Vector2 footstepPitch = new Vector2(0.85f, 1.1f);

    NavMeshAgent agent;
    Transform player;
    Transform visual;

    float stepPhase;
    float speed01;
    float lastYaw;
    float turnLeanCurrent;
    float lookCurrent;
    float lungeCurrent;
    int lastStepIndex;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        visual = new GameObject("SpinoVisual").transform;
        visual.SetParent(transform, false);
        visual.localPosition = Vector3.zero;
        visual.localRotation = Quaternion.identity;
        visual.localScale = Vector3.one;

        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child == visual) continue;
            if (child.GetComponent<AudioSource>() != null) continue;
            child.SetParent(visual, true);
        }

        MeshRenderer rootRenderer = GetComponent<MeshRenderer>();
        MeshFilter rootFilter = GetComponent<MeshFilter>();
        if (rootRenderer != null && rootFilter != null && rootRenderer.enabled)
        {
            Transform body = new GameObject("SpinoBody").transform;
            body.SetParent(visual, false);
            body.gameObject.AddComponent<MeshFilter>().sharedMesh = rootFilter.sharedMesh;
            MeshRenderer bodyRenderer = body.gameObject.AddComponent<MeshRenderer>();
            bodyRenderer.sharedMaterials = rootRenderer.sharedMaterials;
            bodyRenderer.shadowCastingMode = rootRenderer.shadowCastingMode;
            bodyRenderer.receiveShadows = rootRenderer.receiveShadows;
            rootRenderer.enabled = false;
        }

        SkinnedMeshRenderer rootSkinned = GetComponent<SkinnedMeshRenderer>();
        if (rootSkinned != null && rootSkinned.enabled)
        {
            Transform body = new GameObject("SpinoBody").transform;
            body.SetParent(visual, false);
            body.gameObject.AddComponent<MeshFilter>().sharedMesh = rootSkinned.sharedMesh;
            MeshRenderer bodyRenderer = body.gameObject.AddComponent<MeshRenderer>();
            bodyRenderer.sharedMaterials = rootSkinned.sharedMaterials;
            bodyRenderer.shadowCastingMode = rootSkinned.shadowCastingMode;
            bodyRenderer.receiveShadows = rootSkinned.receiveShadows;
            rootSkinned.enabled = false;
        }

        lastYaw = transform.eulerAngles.y;
    }

    void LateUpdate()
    {
        float dt = Time.deltaTime;
        if (dt <= 0f) return;

        float speed = agent != null ? agent.velocity.magnitude : 0f;
        float targetSpeed01 = Mathf.Clamp01(speed / Mathf.Max(0.01f, fullSpeed));
        speed01 = Mathf.Lerp(speed01, targetSpeed01, 1f - Mathf.Exp(-smoothing * dt));

        float stepsPerSecond = speed / Mathf.Max(0.1f, strideLength);
        stepPhase += stepsPerSecond * Mathf.PI * dt;
        stepPhase = Mathf.Repeat(stepPhase, Mathf.PI * 2f);

        float side = Mathf.Sin(stepPhase);
        float bob = Mathf.Abs(Mathf.Sin(stepPhase));

        int stepIndex = Mathf.FloorToInt(stepPhase / Mathf.PI);
        if (stepIndex != lastStepIndex)
        {
            lastStepIndex = stepIndex;
            if (footstepSource != null && speed01 > 0.1f)
            {
                footstepSource.pitch = Random.Range(footstepPitch.x, footstepPitch.y);
                footstepSource.PlayOneShot(footstepSource.clip, Mathf.Lerp(0.4f, 1f, speed01));
            }
        }

        float yaw = transform.eulerAngles.y;
        float yawSpeed = Mathf.DeltaAngle(lastYaw, yaw) / dt;
        lastYaw = yaw;
        float targetTurnLean = Mathf.Clamp(-yawSpeed * turnLean * speed01, -maxTurnLean, maxTurnLean);
        turnLeanCurrent = Mathf.Lerp(turnLeanCurrent, targetTurnLean, 1f - Mathf.Exp(-smoothing * 0.5f * dt));

        float targetLook = 0f;
        float targetLunge = 0f;
        if (player != null)
        {
            Vector3 toPlayer = player.position - transform.position;
            toPlayer.y = 0f;
            float dist = toPlayer.magnitude;

            if (dist < lookDistance && dist > 0.01f)
            {
                float angle = Vector3.SignedAngle(transform.forward, toPlayer, Vector3.up);
                targetLook = Mathf.Clamp(angle, -maxLookAngle, maxLookAngle);
            }
            if (dist < lungeDistance)
            {
                targetLunge = 1f - Mathf.Clamp01(dist / lungeDistance);
                targetLunge = Mathf.Sqrt(targetLunge);
            }
        }
        lookCurrent = Mathf.Lerp(lookCurrent, targetLook, 1f - Mathf.Exp(-smoothing * 0.5f * dt));
        lungeCurrent = Mathf.Lerp(lungeCurrent, targetLunge, 1f - Mathf.Exp(-smoothing * dt));

        Vector3 worldOffset =
            transform.up * (bob * bobHeight * speed01) +
            transform.right * (side * swayDistance * speed01) +
            transform.forward * (lungeCurrent * lungeForward);
        visual.localPosition = transform.InverseTransformVector(worldOffset);

        float pitch = runLean * speed01 + lungePitch * lungeCurrent;
        float roll = -side * swayRoll * speed01 + turnLeanCurrent;
        float twist = side * swayYaw * speed01 + lookCurrent;
        visual.localRotation = Quaternion.Euler(pitch, twist, roll);
    }
}
