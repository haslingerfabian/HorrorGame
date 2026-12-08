using UnityEngine;

public class LightBeamController : MonoBehaviour
{
    public Color color = Color.red;
    public float height = 300f;
    public float width = 1.5f;
    public float hideBelowStartBy = 20f;

    GameObject beam;
    float startY;

    public static LightBeamController Add(GameObject target, Color color, float width)
    {
        LightBeamController controller = target.GetComponent<LightBeamController>();
        if (controller == null) controller = target.AddComponent<LightBeamController>();
        controller.color = color;
        controller.width = width;
        return controller;
    }

    void Start()
    {
        startY = transform.position.y;

        Shader shader = Resources.Load<Shader>("LightBeam");
        if (shader == null) shader = Shader.Find("Custom/LightBeam");
        if (shader == null) return;

        beam = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        beam.name = name + "_LightBeam";
        Destroy(beam.GetComponent<Collider>());

        Material material = new Material(shader);
        material.SetColor("_Color", new Color(color.r, color.g, color.b, 0.6f));
        material.SetFloat("_Intensity", 2.5f);

        MeshRenderer meshRenderer = beam.GetComponent<MeshRenderer>();
        meshRenderer.sharedMaterial = material;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;

        beam.transform.localScale = new Vector3(width, height * 0.5f, width);
        UpdateBeam();
    }

    void LateUpdate()
    {
        UpdateBeam();
    }

    void UpdateBeam()
    {
        if (beam == null) return;

        bool visible = transform.position.y > startY - hideBelowStartBy;
        if (beam.activeSelf != visible) beam.SetActive(visible);

        beam.transform.position = new Vector3(transform.position.x, transform.position.y + height * 0.5f, transform.position.z);
        beam.transform.rotation = Quaternion.identity;
    }

    void OnEnable()
    {
        if (beam != null) beam.SetActive(true);
    }

    void OnDisable()
    {
        if (beam != null) beam.SetActive(false);
    }

    void OnDestroy()
    {
        if (beam != null) Destroy(beam);
    }
}
