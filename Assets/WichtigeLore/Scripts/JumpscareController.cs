using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using UnityStandardAssets.Characters.FirstPerson;

public class JumpscareController : MonoBehaviour
{
    const float ScareDuration = 2.2f;
    const float FadeToBlack = 0.3f;
    const float HoldBlack = 1.2f;
    const float FadeBack = 0.8f;
    const float HeadDistanceFactor = 1.6f;
    const float MinCameraDistance = 1f;
    const float ShakeStrength = 0.12f;
    const float StrobeInterval = 0.06f;
    const float StrobeIntensity = 60f;
    const int RoarLayers = 3;
    const float OtherSoundsVolume = 0f;
    const float FogDuringScare = 0.25f;

    static bool running;

    Image overlay;
    Light strobe;
    readonly List<AudioSource> roars = new List<AudioSource>();
    readonly Dictionary<AudioSource, float> duckedSources = new Dictionary<AudioSource, float>();
    float originalFogDensity = -1f;

    public static void Play(SpinoController spino, Action whileBlack)
    {
        Play(spino.transform, GetRoar(spino), whileBlack, true);
    }

    public static void Play(Transform target, AudioClip roarClip, Action whileBlack, bool fadeBack)
    {
        if (running) return;
        running = true;
        GameObject go = new GameObject("Jumpscare");
        JumpscareController js = go.AddComponent<JumpscareController>();
        js.StartCoroutine(js.Run(target, roarClip, whileBlack, fadeBack));
    }

    public static AudioClip GetRoar(SpinoController spino)
    {
        if (spino == null || spino.spinoAudioSource == null) return null;
        AudioClip clip = spino.spinoAudioSource.clip;
        if (clip == null) clip = spino.spinoAudioSource.resource as AudioClip;
        return clip;
    }

    IEnumerator Run(Transform target, AudioClip roarClip, Action whileBlack, bool fadeBack)
    {
        Camera cam = Camera.main;
        FirstPersonController fpc = FindFirstObjectByType<FirstPersonController>();
        if (fpc != null) fpc.enabled = false;

        AudioClip loudRoar = Resources.Load<AudioClip>("SpinoJumpscareSound");
        if (loudRoar != null) roarClip = loudRoar;

        BuildOverlayAndSound(roarClip);
        DuckOtherSounds();

        SpinoAnimationController walkAnimator = target.GetComponent<SpinoAnimationController>();
        if (walkAnimator != null) walkAnimator.enabled = false;
        ScarePlayerController turner = target.GetComponent<ScarePlayerController>();
        if (turner != null) turner.enabled = false;
        NavMeshAgent agent = target.GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }

        originalFogDensity = RenderSettings.fogDensity;
        RenderSettings.fogDensity = originalFogDensity * FogDuringScare;

        Vector3 camPos;
        Quaternion camRot;
        Vector3 face;
        GetCameraSpot(target, out camPos, out camRot, out face);

        Transform camT = cam != null ? cam.transform : null;
        Vector3 camStartLocalPos = camT != null ? camT.localPosition : Vector3.zero;
        if (camT != null)
        {
            camT.position = camPos;
            camT.rotation = camRot;
        }

        foreach (AudioSource r in roars) r.Play();

        float t = 0f;
        float nextStrobe = 0f;
        bool strobeOn = false;

        overlay.color = new Color(1f, 1f, 1f, 0.6f);

        while (t < ScareDuration)
        {
            if (camT != null)
            {
                float shake = ShakeStrength * (1f - t / ScareDuration * 0.5f);
                camT.position = camPos + UnityEngine.Random.insideUnitSphere * shake;
                camT.rotation = camRot *
                                Quaternion.Euler(UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-2f, 2f), UnityEngine.Random.Range(-3f, 3f));

                strobe.transform.position = Vector3.Lerp(camPos, face, 0.3f);
            }

            if (t >= nextStrobe)
            {
                nextStrobe = t + StrobeInterval * UnityEngine.Random.Range(0.7f, 1.6f);
                strobeOn = !strobeOn;
                strobe.intensity = strobeOn ? StrobeIntensity : 0f;
            }

            overlay.color = new Color(1f, 1f, 1f, Mathf.MoveTowards(overlay.color.a, 0f, Time.deltaTime * 4f));

            t += Time.deltaTime;
            yield return null;
        }

        strobe.intensity = 0f;

        yield return Fade(new Color(0f, 0f, 0f, 0f), Color.black, FadeToBlack);

        RenderSettings.fogDensity = originalFogDensity;
        RestoreOtherSounds();
        if (camT != null) camT.localPosition = camStartLocalPos;
        if (walkAnimator != null) walkAnimator.enabled = true;
        whileBlack?.Invoke();

        float holdT = 0f;
        while (holdT < HoldBlack)
        {
            holdT += Time.deltaTime;
            foreach (AudioSource r in roars) r.volume = Mathf.Lerp(1f, 0f, holdT / HoldBlack);
            yield return null;
        }
        foreach (AudioSource r in roars) r.Stop();

        if (!fadeBack)
        {
            yield break;
        }

        if (fpc != null) fpc.enabled = true;

        yield return Fade(Color.black, new Color(0f, 0f, 0f, 0f), FadeBack);

        Destroy(gameObject);
    }

    public static void GetCameraSpot(Transform target, out Vector3 camPos, out Quaternion camRot, out Vector3 face)
    {
        Transform point = FindDeep(target, "JumpscareCamPoint");
        if (point != null)
        {
            camPos = point.position;
            camRot = point.rotation;
            face = point.position + point.forward * 3f;
            return;
        }

        Vector3 bodyCenter;
        float height;
        Vector3 headForward;
        float headSize;
        face = EstimateFace(target, out bodyCenter, out height, out headForward, out headSize);
        float distance = Mathf.Max(MinCameraDistance, headSize * HeadDistanceFactor);
        camPos = face + headForward * distance;
        camRot = Quaternion.LookRotation(face - camPos);
    }

    public static Vector3 EstimateFace(Transform target, out Vector3 bodyCenter, out float height)
    {
        Vector3 forward;
        float headSize;
        return EstimateFace(target, out bodyCenter, out height, out forward, out headSize);
    }

    public static Vector3 EstimateFace(Transform target, out Vector3 bodyCenter, out float height, out Vector3 headForward, out float headSize)
    {
        bodyCenter = target.position + Vector3.up * 3f;
        height = 6f;
        headForward = target.forward;
        headSize = 2f;

        Bounds body = new Bounds();
        Bounds head = new Bounds();
        bool hasBody = false, hasHead = false;
        foreach (Renderer r in target.GetComponentsInChildren<Renderer>())
        {
            if (!r.enabled) continue;
            if (!hasBody) { body = r.bounds; hasBody = true; } else body.Encapsulate(r.bounds);

            string n = r.gameObject.name.ToLowerInvariant();
            if (n.Contains("eye") || n.Contains("teeth") || n.Contains("tooth"))
            {
                if (!hasHead) { head = r.bounds; hasHead = true; } else head.Encapsulate(r.bounds);
            }
        }
        if (!hasBody) return target.position + Vector3.up * 5f;

        bodyCenter = body.center;
        height = body.size.y;

        if (hasHead)
        {
            Vector3 dir = head.center - body.center;
            dir.y = 0f;
            if (dir.sqrMagnitude > 0.0001f) headForward = dir.normalized;
            headSize = Mathf.Max(head.size.x, head.size.y, head.size.z);
            return head.center;
        }

        Vector3 f = target.forward;
        f.y = 0f;
        f.Normalize();
        headForward = f;
        float forwardExtent = Mathf.Abs(Vector3.Dot(body.extents, new Vector3(Mathf.Abs(f.x), 0f, Mathf.Abs(f.z))));
        headSize = height * 0.2f;
        return body.center + f * forwardExtent * 0.75f + Vector3.up * body.extents.y * 0.45f;
    }

    static Transform FindDeep(Transform parent, string name)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == name) return child;
        }
        return null;
    }

    void DuckOtherSounds()
    {
        foreach (AudioSource src in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (roars.Contains(src)) continue;
            duckedSources[src] = src.volume;
            src.volume *= OtherSoundsVolume;
        }
    }

    void RestoreOtherSounds()
    {
        foreach (KeyValuePair<AudioSource, float> pair in duckedSources)
        {
            if (pair.Key != null) pair.Key.volume = pair.Value;
        }
        duckedSources.Clear();
    }

    IEnumerator Fade(Color from, Color to, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            overlay.color = Color.Lerp(from, to, t / duration);
            yield return null;
        }
        overlay.color = to;
    }

    void BuildOverlayAndSound(AudioClip clip)
    {
        Canvas canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 999;

        GameObject img = new GameObject("Overlay");
        img.transform.SetParent(transform, false);
        overlay = img.AddComponent<Image>();
        overlay.raycastTarget = false;
        overlay.color = new Color(0f, 0f, 0f, 0f);
        RectTransform rt = overlay.rectTransform;
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;

        for (int i = 0; i < RoarLayers && clip != null; i++)
        {
            AudioSource src = gameObject.AddComponent<AudioSource>();
            src.clip = clip;
            src.spatialBlend = 0f;
            src.volume = 1f;
            src.priority = 0;
            src.playOnAwake = false;
            src.pitch = i == 0 ? 0.85f : (i == 1 ? 0.7f : 1f);
            roars.Add(src);
        }

        GameObject lightGo = new GameObject("Strobe");
        lightGo.transform.SetParent(transform, false);
        strobe = lightGo.AddComponent<Light>();
        strobe.type = LightType.Point;
        strobe.color = Color.white;
        strobe.range = 40f;
        strobe.intensity = 0f;
        strobe.shadows = LightShadows.None;
    }

    void OnDestroy()
    {
        running = false;
        if (originalFogDensity > 0f) RenderSettings.fogDensity = originalFogDensity;
        RestoreOtherSounds();
    }
}
