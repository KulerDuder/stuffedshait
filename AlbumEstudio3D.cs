using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class AlbumEstudio3D
{
    private const int CAPA_VITRINA = 31;

    private readonly GameObject estudio3DObj;
    private readonly Material matSiluetaMisteriosa;
    private readonly VolumeProfile perfilVolumenEstudio;

    public Transform TransformEstudio => estudio3DObj != null ? estudio3DObj.transform : null;

    public AlbumEstudio3D(Transform padre)
    {
        estudio3DObj = new GameObject("Estudio_3D_Vitrina_Album");
        estudio3DObj.transform.SetParent(padre);
        estudio3DObj.transform.position = new Vector3(0f, -150f, 0f);
        estudio3DObj.layer = CAPA_VITRINA;

        // Material Unlit negro puro: garantiza silueta 100% negra sin verse afectada por luces ni cielo HDRP
        Shader shaderUnlit = Shader.Find("HDRP/Unlit");
        if (shaderUnlit == null) shaderUnlit = Shader.Find("Unlit/Color");
        matSiluetaMisteriosa = new Material(shaderUnlit);
        matSiluetaMisteriosa.SetColor("_UnlitColor", Color.black);
        matSiluetaMisteriosa.SetColor("_Color", Color.black);
        HDMaterial.ValidateMaterial(matSiluetaMisteriosa);

        // Volumen exclusivo para la capa de la vitrina: apaga el cielo ambiental de 10.000 Lux y fija EV100 = 0
        Volume vol = estudio3DObj.AddComponent<Volume>();
        vol.isGlobal = true;
        vol.priority = 100f;
        perfilVolumenEstudio = ScriptableObject.CreateInstance<VolumeProfile>();

        VisualEnvironment visEnv = perfilVolumenEstudio.Add<VisualEnvironment>(true);
        visEnv.skyType.Override(0);
        visEnv.skyAmbientMode.Override(SkyAmbientMode.Static);

        Exposure exp = perfilVolumenEstudio.Add<Exposure>(true);
        exp.mode.Override(ExposureMode.Fixed);
        exp.fixedExposure.Override(0f);

        Bloom bloom = perfilVolumenEstudio.Add<Bloom>(true);
        bloom.intensity.Override(0f);

        Fog fog = perfilVolumenEstudio.Add<Fog>(true);
        fog.enabled.Override(false);

        vol.sharedProfile = perfilVolumenEstudio;

        // Iluminacion de estudio de 3 puntos calibrada para EV100 = 0 sin cielo ambiental
        CrearLuzEstudio("Luz_Estudio_Principal", Quaternion.Euler(24f, 22f, 0f), new Color(1.00f, 0.98f, 0.96f), 2.6f);
        CrearLuzEstudio("Luz_Estudio_Relleno_Frontal", Quaternion.Euler(-15f, -28f, 0f), new Color(0.95f, 0.97f, 1.00f), 1.3f);
        CrearLuzEstudio("Luz_Estudio_Contorno", Quaternion.Euler(20f, 160f, 0f), new Color(1.00f, 0.95f, 0.98f), 0.9f);

        AislarLucesEscena();
        estudio3DObj.SetActive(false);
    }

    private void CrearLuzEstudio(string nombre, Quaternion rotacion, Color color, float intensidadLux)
    {
        GameObject luzObj = new GameObject(nombre);
        luzObj.transform.SetParent(estudio3DObj.transform, false);
        luzObj.transform.rotation = rotacion;
        luzObj.layer = CAPA_VITRINA;

        Light luz = luzObj.AddComponent<Light>();
        luz.type = LightType.Directional;
        luz.color = color;
        luz.lightUnit = LightUnit.Lux;
        luz.intensity = intensidadLux;
        luz.shadows = LightShadows.None;
        luz.cullingMask = 1 << CAPA_VITRINA;

        HDAdditionalLightData hdLuz = luzObj.AddComponent<HDAdditionalLightData>();
        hdLuz.EnableShadows(false);
    }

    private void AislarLucesEscena()
    {
        int mascaraExcluirVitrina = ~(1 << CAPA_VITRINA);
        Light[] todasLasLuces = Object.FindObjectsByType<Light>();

        for (int i = 0; i < todasLasLuces.Length; i++)
        {
            Light l = todasLasLuces[i];
            if (l == null) continue;
            if (estudio3DObj != null && l.transform.IsChildOf(estudio3DObj.transform)) continue;

            l.cullingMask &= mascaraExcluirVitrina;
        }
    }

    private static void AsignarCapaRecursiva(GameObject obj, int capa)
    {
        obj.layer = capa;
        Transform t = obj.transform;
        for (int i = 0; i < t.childCount; i++)
        {
            AsignarCapaRecursiva(t.GetChild(i).gameObject, capa);
        }
    }

    public void EstablecerActivo(bool activo)
    {
        if (activo)
        {
            AislarLucesEscena();
        }

        if (estudio3DObj != null)
        {
            estudio3DObj.SetActive(activo);
        }
    }

    public void ActualizarRotacion(List<AlbumMunecos.EntradaCatalogo> catalogo)
    {
        for (int i = 0; i < catalogo.Count; i++)
        {
            AlbumMunecos.EntradaCatalogo item = catalogo[i];
            if (item.pivoteRotacion3D == null) continue;

            if (item.desbloqueado)
            {
                item.pivoteRotacion3D.Rotate(Vector3.up, 42f * Time.unscaledDeltaTime, Space.Self);
            }
            else
            {
                float angulo = Mathf.Sin(Time.unscaledTime * 2.2f + i * 0.7f) * 14f;
                item.pivoteRotacion3D.localRotation = Quaternion.Euler(0f, 180f + angulo, 0f);
            }
        }
    }

    public void ConstruirSlotVitrina3D(AlbumMunecos.EntradaCatalogo entrada, int indiceSlot)
    {
        GameObject slotObj = new GameObject($"Slot_Vitrina_{entrada.id}");
        slotObj.transform.SetParent(estudio3DObj.transform, false);
        slotObj.transform.localPosition = new Vector3(indiceSlot * 4.0f, 0f, 0f);
        slotObj.layer = CAPA_VITRINA;

        GameObject pivote = new GameObject("Pivote_Muneco_3D");
        pivote.transform.SetParent(slotObj.transform, false);
        pivote.transform.localPosition = Vector3.zero;
        pivote.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        pivote.layer = CAPA_VITRINA;
        entrada.pivoteRotacion3D = pivote.transform;

        MunecoRagdollSack munecoReal = MunecoRagdollSack.CrearMunecoSack(
            entrada.id,
            entrada.nombre,
            pivote.transform.position,
            entrada.colorTela,
            entrada.colorOjos,
            entrada.tipoAccesorio,
            pivote.transform,
            modoExhibicion: true
        );
        munecoReal.transform.localPosition = Vector3.zero;
        munecoReal.transform.localRotation = Quaternion.identity;
        AsignarCapaRecursiva(munecoReal.gameObject, CAPA_VITRINA);

        MeshRenderer[] renderers = munecoReal.GetComponentsInChildren<MeshRenderer>();
        entrada.renderersPiezas = renderers;
        entrada.materialesOriginales = new Material[renderers.Length];

        Bounds bounds = new Bounds(munecoReal.transform.position, Vector3.zero);
        bool primerBound = true;
        for (int i = 0; i < renderers.Length; i++)
        {
            Material matOrig = renderers[i].sharedMaterial;
            HDMaterial.ValidateMaterial(matOrig);
            entrada.materialesOriginales[i] = matOrig;

            renderers[i].shadowCastingMode = ShadowCastingMode.Off;
            renderers[i].receiveShadows = false;

            if (primerBound)
            {
                bounds = renderers[i].bounds;
                primerBound = false;
            }
            else
            {
                bounds.Encapsulate(renderers[i].bounds);
            }
        }

        if (!primerBound)
        {
            Vector3 offsetCentro = munecoReal.transform.position - bounds.center;
            munecoReal.transform.position += offsetCentro;
        }

        float maxExtension = primerBound ? 0.35f : Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);
        float radioEncuadre = Mathf.Clamp(maxExtension * 1.38f, 0.24f, 0.56f);

        RenderTexture rt = new RenderTexture(256, 256, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        rt.antiAliasing = 2;
        rt.Create();
        entrada.texturaRender3D = rt;

        GameObject camObj = new GameObject($"Camara_Vitrina_{entrada.id}");
        camObj.transform.SetParent(slotObj.transform, false);
        camObj.transform.localPosition = new Vector3(0f, 0.04f, -1.6f);
        camObj.transform.LookAt(slotObj.transform.position);
        camObj.layer = CAPA_VITRINA;

        Camera cam = camObj.AddComponent<Camera>();
        cam.cullingMask = 1 << CAPA_VITRINA;
        cam.orthographic = true;
        cam.orthographicSize = radioEncuadre;
        cam.nearClipPlane = 0.1f;
        cam.farClipPlane = 5.0f;
        cam.targetTexture = rt;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.94f, 0.90f, 0.97f, 1f);

        HDAdditionalCameraData hdCam = camObj.AddComponent<HDAdditionalCameraData>();
        hdCam.clearColorMode = HDAdditionalCameraData.ClearColorMode.Color;
        hdCam.backgroundColorHDR = new Color(0.94f, 0.90f, 0.97f, 1f);
        hdCam.volumeLayerMask = 1 << CAPA_VITRINA;

        entrada.camaraVitrina = cam;

        AplicarAparienciaEstado(entrada);
    }

    public void AplicarAparienciaEstado(AlbumMunecos.EntradaCatalogo entrada)
    {
        if (entrada.renderersPiezas == null) return;

        for (int i = 0; i < entrada.renderersPiezas.Length; i++)
        {
            if (entrada.renderersPiezas[i] == null) continue;
            Material matObjetivo = entrada.desbloqueado
                ? entrada.materialesOriginales[i]
                : matSiluetaMisteriosa;

            HDMaterial.ValidateMaterial(matObjetivo);
            entrada.renderersPiezas[i].sharedMaterial = matObjetivo;
        }

        if (entrada.camaraVitrina != null)
        {
            Color bg = entrada.desbloqueado
                ? new Color(1.00f, 0.96f, 0.90f, 1f)
                : new Color(0.86f, 0.81f, 0.92f, 1f);

            entrada.camaraVitrina.backgroundColor = bg;
            if (entrada.camaraVitrina.TryGetComponent<HDAdditionalCameraData>(out var hdCam))
            {
                hdCam.backgroundColorHDR = bg;
            }
        }
    }

    public void LiberarRecursos(List<AlbumMunecos.EntradaCatalogo> catalogo)
    {
        for (int i = 0; i < catalogo.Count; i++)
        {
            if (catalogo[i].texturaRender3D != null)
            {
                catalogo[i].texturaRender3D.Release();
                Object.Destroy(catalogo[i].texturaRender3D);
            }
        }

        if (matSiluetaMisteriosa != null) Object.Destroy(matSiluetaMisteriosa);
        if (perfilVolumenEstudio != null) Object.Destroy(perfilVolumenEstudio);
    }
}
