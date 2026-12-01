using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class Ambient : MonoBehaviour
{
    [Header("Exposicion y Ambiente Arcade")]
    public float exposicionFija = 7.5f;
    public Color colorLuzPrincipal = new Color(1.0f, 0.93f, 0.84f);
    public Color colorLuzAcentoFrio = new Color(0.55f, 0.72f, 1.0f);
    public float intensidadLuzPrincipal = 2200f;

    [Header("Ray Tracing HDRP al Maximo")]
    public bool activarRayTracingMaximo = true;
    [Range(1, 16)] public int rebotesRayTracing = 4;
    [Range(1, 32)] public int muestrasPorPixel = 8;

    private GameObject contenedorAmbiente;
    private Volume volumenGlobal;

    void Awake() => exposicionFija = 7.5f;

    void Start() => StartCoroutine(InicializarAmbienteConPrioridad());

    IEnumerator InicializarAmbienteConPrioridad()
    {
        yield return null;
        LimpiarIluminacionYVolumenesPrevios();
        ConstruirIluminacionSalaHDRP();
        CrearVolumenVacioParaRayTracing();   // <-- crea el Volume pero SIN tocar API frágil
        HabilitarSombrasRayTracedEnLucesLocales();
    }

    void LimpiarIluminacionYVolumenesPrevios()
    {
        foreach (Volume v in FindObjectsByType<Volume>())
            if (v.gameObject != this.gameObject) v.gameObject.SetActive(false);

        foreach (Light l in FindObjectsByType<Light>())
            if (l.type == LightType.Directional || l.gameObject.name.StartsWith("Luz_Techo_HDRP"))
                l.gameObject.SetActive(false);
    }

    void ConstruirIluminacionSalaHDRP()
    {
        contenedorAmbiente = new GameObject("Ambiente_Iluminacion_HDRP");
        contenedorAmbiente.transform.SetParent(this.transform);
        contenedorAmbiente.transform.localPosition = Vector3.zero;

        SalaHDRPGenerator sala = FindAnyObjectByType<SalaHDRPGenerator>();
        Vector3 centro = sala != null ? sala.transform.position : Vector3.zero;
        float ancho = sala != null ? sala.ancho : 12f;
        float largo = sala != null ? sala.largo : 12f;
        float alto = sala != null ? sala.alto : 4f;

        float yLuz = centro.y + alto - 0.32f;
        float offsetX = ancho * 0.26f;
        float offsetZ = largo * 0.26f;

        CrearLuzHDRP("Luz_RT_Central", new Vector3(centro.x, yLuz, centro.z),
            colorLuzPrincipal, intensidadLuzPrincipal, 13f, true);

        Vector3[] esquinas =
        {
            new Vector3(centro.x + offsetX, yLuz, centro.z + offsetZ),
            new Vector3(centro.x - offsetX, yLuz, centro.z + offsetZ),
            new Vector3(centro.x + offsetX, yLuz, centro.z - offsetZ),
            new Vector3(centro.x - offsetX, yLuz, centro.z - offsetZ)
        };

        for (int i = 0; i < esquinas.Length; i++)
        {
            Color tinte = (i % 2 == 0) ? colorLuzPrincipal
                : Color.Lerp(colorLuzPrincipal, colorLuzAcentoFrio, 0.35f);
            CrearLuzHDRP($"Luz_RT_Relleno_{i}", esquinas[i], tinte,
                intensidadLuzPrincipal * 0.58f, 10f, false);
        }
    }

    void CrearLuzHDRP(string nombre, Vector3 pos, Color color, float intensidad, float rango, bool conSombrasRT)
    {
        GameObject obj = new GameObject(nombre);
        obj.transform.SetParent(contenedorAmbiente.transform);
        obj.transform.position = pos;

        Light luz = obj.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = color;
        luz.intensity = intensidad;
        luz.range = rango;
        luz.shapeRadius = conSombrasRT ? 0.22f : 0.05f;
        luz.shadows = conSombrasRT ? LightShadows.Soft : LightShadows.None;

        HDAdditionalLightData hdLight = obj.AddComponent<HDAdditionalLightData>();
        hdLight.EnableShadows(conSombrasRT);

        if (conSombrasRT && activarRayTracingMaximo)
        {
            hdLight.useRayTracedShadows = true;
            hdLight.numRayTracingSamples = Mathf.Clamp(muestrasPorPixel, 1, 32);
            hdLight.filterTracedShadow = true;
            hdLight.filterSizeTraced = 3;
            hdLight.semiTransparentShadow = true;
        }
    }

    void HabilitarSombrasRayTracedEnLucesLocales()
    {
        if (!activarRayTracingMaximo) return;
        foreach (HDAdditionalLightData hd in FindObjectsByType<HDAdditionalLightData>())
        {
            if (hd.gameObject.name.Contains("Urna") || hd.gameObject.name.Contains("Tragaperras"))
            {
                hd.useRayTracedShadows = true;
                hd.numRayTracingSamples = 4;
                hd.filterTracedShadow = true;
                if (hd.TryGetComponent<Light>(out var luzLocal))
                    luzLocal.shapeRadius = 0.08f;
            }
        }
    }

    // ⚠️ Crea el Volume con un perfil vacío. Los overrides (GI, SSR, SSAO,
    // RecursiveRendering, Exposure, Fog, etc.) los añades TÚ desde el Inspector
    // del Volume en el editor. Así ves los nombres y tipos REALES de tu versión
    // de HDRP y no dependes de que yo adivine la API.
    void CrearVolumenVacioParaRayTracing()
    {
        GameObject volObj = new GameObject("Volume_Maestro_RayTracing_HDRP");
        volObj.transform.SetParent(contenedorAmbiente.transform);

        volumenGlobal = volObj.AddComponent<Volume>();
        volumenGlobal.isGlobal = true;
        volumenGlobal.priority = 1000f;

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        profile.name = "VolumeProfile_RayTracing_Runtime";
        volumenGlobal.profile = profile;

        Debug.Log("[Ambient] Volume creado vacío. Añade los overrides de Ray Tracing " +
                  "(GI, SSR, SSAO, RecursiveRendering...) desde el Inspector del Volume.");
    }
}