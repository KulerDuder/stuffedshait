using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public class AlbumVisorDetalle
{
    private const int CAPA_VITRINA = 31;

    private readonly GameObject panelDetalle;
    private readonly Text txtTitulo;
    private readonly Text txtCategoria;
    private readonly Text txtDescripcion;
    private readonly Text txtBtnGiro;
    private readonly RawImage visorRawImage;

    private readonly GameObject slotDetalleObj;
    private readonly Transform pivoteRotacion;
    private readonly Camera camaraDetalle;
    private readonly RenderTexture texturaDetalle;

    private GameObject munecoActualObj;
    private float radioBaseEncuadre = 0.42f;
    private float factorZoom = 1.0f;
    private float rotacionYaw = 180f;
    private float rotacionPitch = 0f;
    private bool giroAutomatico = true;

    public bool EstaAbierto => panelDetalle != null && panelDetalle.activeSelf;

    public AlbumVisorDetalle(Transform canvasPadre, Transform estudioPadre)
    {
        // 1. Escenario 3D dedicado dentro del estudio aislado (a la izquierda del catalogo)
        slotDetalleObj = new GameObject("Slot_Detalle_Inspeccion_3D");
        if (estudioPadre != null)
        {
            slotDetalleObj.transform.SetParent(estudioPadre, false);
            slotDetalleObj.transform.localPosition = new Vector3(-10f, 0f, 0f);
        }
        else
        {
            slotDetalleObj.transform.position = new Vector3(-10f, -150f, 0f);
        }
        slotDetalleObj.layer = CAPA_VITRINA;

        GameObject pivoteObj = new GameObject("Pivote_Inspeccion_3D");
        pivoteObj.transform.SetParent(slotDetalleObj.transform, false);
        pivoteObj.transform.localPosition = Vector3.zero;
        pivoteObj.layer = CAPA_VITRINA;
        pivoteRotacion = pivoteObj.transform;

        texturaDetalle = new RenderTexture(640, 640, 16, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
        texturaDetalle.antiAliasing = 4;
        texturaDetalle.Create();

        GameObject camObj = new GameObject("Camara_Detalle_Inspeccion");
        camObj.transform.SetParent(slotDetalleObj.transform, false);
        camObj.transform.localPosition = new Vector3(0f, 0.03f, -1.8f);
        camObj.transform.LookAt(slotDetalleObj.transform.position);
        camObj.layer = CAPA_VITRINA;

        camaraDetalle = camObj.AddComponent<Camera>();
        camaraDetalle.cullingMask = 1 << CAPA_VITRINA;
        camaraDetalle.orthographic = true;
        camaraDetalle.orthographicSize = radioBaseEncuadre;
        camaraDetalle.nearClipPlane = 0.1f;
        camaraDetalle.farClipPlane = 5.0f;
        camaraDetalle.targetTexture = texturaDetalle;
        camaraDetalle.clearFlags = CameraClearFlags.SolidColor;
        Color bgCrema = new Color(1.00f, 0.96f, 0.90f, 1f);
        camaraDetalle.backgroundColor = bgCrema;

        HDAdditionalCameraData hdCam = camObj.AddComponent<HDAdditionalCameraData>();
        hdCam.clearColorMode = HDAdditionalCameraData.ClearColorMode.Color;
        hdCam.backgroundColorHDR = bgCrema;
        hdCam.volumeLayerMask = 1 << CAPA_VITRINA;

        slotDetalleObj.SetActive(false);

        // 2. Interfaz UI del visor de inspeccion
        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont("Arial", 22);

        panelDetalle = new GameObject("Panel_Detalle_Muneco");
        panelDetalle.transform.SetParent(canvasPadre, false);
        RectTransform rtPanel = panelDetalle.AddComponent<RectTransform>();
        rtPanel.anchorMin = Vector2.zero;
        rtPanel.anchorMax = Vector2.one;
        rtPanel.offsetMin = Vector2.zero;
        rtPanel.offsetMax = Vector2.zero;

        Image veloOscuro = panelDetalle.AddComponent<Image>();
        veloOscuro.color = new Color(0.14f, 0.09f, 0.20f, 0.72f);

        // Tarjeta central
        GameObject tarjeta = new GameObject("Tarjeta_Inspeccion");
        tarjeta.transform.SetParent(panelDetalle.transform, false);
        RectTransform rtTarjeta = tarjeta.AddComponent<RectTransform>();
        rtTarjeta.anchorMin = new Vector2(0.5f, 0.5f);
        rtTarjeta.anchorMax = new Vector2(0.5f, 0.5f);
        rtTarjeta.pivot = new Vector2(0.5f, 0.5f);
        rtTarjeta.sizeDelta = new Vector2(760f, 760f);

        Image bgTarjeta = tarjeta.AddComponent<Image>();
        bgTarjeta.color = new Color(0.99f, 0.96f, 0.99f, 1f);

        // Cabecera
        GameObject cabecera = new GameObject("Cabecera_Detalle");
        cabecera.transform.SetParent(tarjeta.transform, false);
        RectTransform rtCab = cabecera.AddComponent<RectTransform>();
        rtCab.anchorMin = new Vector2(0f, 1f);
        rtCab.anchorMax = new Vector2(1f, 1f);
        rtCab.pivot = new Vector2(0.5f, 1f);
        rtCab.anchoredPosition = Vector2.zero;
        rtCab.sizeDelta = new Vector2(0f, 68f);

        Image bgCab = cabecera.AddComponent<Image>();
        bgCab.color = new Color(1.00f, 0.86f, 0.93f, 1f);

        GameObject titObj = new GameObject("Titulo_Detalle");
        titObj.transform.SetParent(cabecera.transform, false);
        RectTransform rtTit = titObj.AddComponent<RectTransform>();
        rtTit.anchorMin = new Vector2(0f, 0f);
        rtTit.anchorMax = new Vector2(0.72f, 1f);
        rtTit.offsetMin = new Vector2(24f, 0f);
        rtTit.offsetMax = Vector2.zero;

        txtTitulo = titObj.AddComponent<Text>();
        txtTitulo.font = fuente;
        txtTitulo.fontSize = 26;
        txtTitulo.fontStyle = FontStyle.Bold;
        txtTitulo.alignment = TextAnchor.MiddleLeft;
        txtTitulo.color = new Color(0.42f, 0.16f, 0.36f);

        GameObject catObj = new GameObject("Categoria_Detalle");
        catObj.transform.SetParent(cabecera.transform, false);
        RectTransform rtCat = catObj.AddComponent<RectTransform>();
        rtCat.anchorMin = new Vector2(0.70f, 0f);
        rtCat.anchorMax = new Vector2(1f, 1f);
        rtCat.offsetMin = Vector2.zero;
        rtCat.offsetMax = new Vector2(-24f, 0f);

        txtCategoria = catObj.AddComponent<Text>();
        txtCategoria.font = fuente;
        txtCategoria.fontSize = 17;
        txtCategoria.fontStyle = FontStyle.Bold;
        txtCategoria.alignment = TextAnchor.MiddleRight;
        txtCategoria.color = new Color(0.56f, 0.28f, 0.48f);

        // Visor interactivo 3D (arrastrar para girar + rueda para zoom)
        GameObject visorObj = new GameObject("Visor_3D_Interactivo");
        visorObj.transform.SetParent(tarjeta.transform, false);
        RectTransform rtVisor = visorObj.AddComponent<RectTransform>();
        rtVisor.anchorMin = new Vector2(0.5f, 1f);
        rtVisor.anchorMax = new Vector2(0.5f, 1f);
        rtVisor.pivot = new Vector2(0.5f, 1f);
        rtVisor.anchoredPosition = new Vector2(0f, -84f);
        rtVisor.sizeDelta = new Vector2(460f, 460f);

        visorRawImage = visorObj.AddComponent<RawImage>();
        visorRawImage.texture = texturaDetalle;
        visorRawImage.color = Color.white;

        Visor3DArrastreUI detectorArrastre = visorObj.AddComponent<Visor3DArrastreUI>();
        detectorArrastre.Inicializar(this);

        // Indicacion de control
        GameObject ayudaObj = new GameObject("Ayuda_Controles");
        ayudaObj.transform.SetParent(tarjeta.transform, false);
        RectTransform rtAyuda = ayudaObj.AddComponent<RectTransform>();
        rtAyuda.anchorMin = new Vector2(0f, 1f);
        rtAyuda.anchorMax = new Vector2(1f, 1f);
        rtAyuda.pivot = new Vector2(0.5f, 1f);
        rtAyuda.anchoredPosition = new Vector2(0f, -550f);
        rtAyuda.sizeDelta = new Vector2(0f, 26f);

        Text txtAyuda = ayudaObj.AddComponent<Text>();
        txtAyuda.font = fuente;
        txtAyuda.fontSize = 14;
        txtAyuda.fontStyle = FontStyle.Italic;
        txtAyuda.alignment = TextAnchor.MiddleCenter;
        txtAyuda.color = new Color(0.48f, 0.36f, 0.54f);
        txtAyuda.text = "Arrastra con el ratón para girar 360°  •  Rueda del ratón para hacer zoom";

        // Descripcion del peluche
        GameObject descObj = new GameObject("Descripcion_Detalle");
        descObj.transform.SetParent(tarjeta.transform, false);
        RectTransform rtDesc = descObj.AddComponent<RectTransform>();
        rtDesc.anchorMin = new Vector2(0f, 1f);
        rtDesc.anchorMax = new Vector2(1f, 1f);
        rtDesc.pivot = new Vector2(0.5f, 1f);
        rtDesc.anchoredPosition = new Vector2(0f, -582f);
        rtDesc.sizeDelta = new Vector2(-64f, 78f);

        txtDescripcion = descObj.AddComponent<Text>();
        txtDescripcion.font = fuente;
        txtDescripcion.fontSize = 17;
        txtDescripcion.alignment = TextAnchor.MiddleCenter;
        txtDescripcion.color = new Color(0.24f, 0.20f, 0.28f);

        // Barra inferior de botones
        CrearBoton(tarjeta.transform, fuente, "Reiniciar vista", new Vector2(-220f, 44f), new Vector2(190f, 44f),
            new Color(0.88f, 0.82f, 0.96f), new Color(0.30f, 0.20f, 0.42f), ReiniciarVista);

        txtBtnGiro = CrearBoton(tarjeta.transform, fuente, "Giro auto: ON", new Vector2(0f, 44f), new Vector2(190f, 44f),
            new Color(0.82f, 0.94f, 0.88f), new Color(0.16f, 0.42f, 0.30f), AlternarGiroAutomatico);

        CrearBoton(tarjeta.transform, fuente, "Volver [ESC]", new Vector2(220f, 44f), new Vector2(190f, 44f),
            new Color(0.98f, 0.78f, 0.84f), new Color(0.48f, 0.14f, 0.26f), Cerrar);

        panelDetalle.SetActive(false);
    }

    private Text CrearBoton(
        Transform padre,
        Font fuente,
        string etiqueta,
        Vector2 posAnclada,
        Vector2 tamano,
        Color colorFondo,
        Color colorTexto,
        UnityEngine.Events.UnityAction accion)
    {
        GameObject btnObj = new GameObject($"Btn_{etiqueta}");
        btnObj.transform.SetParent(padre, false);
        RectTransform rt = btnObj.AddComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = posAnclada;
        rt.sizeDelta = tamano;

        Image img = btnObj.AddComponent<Image>();
        img.color = colorFondo;

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;
        btn.onClick.AddListener(accion);

        GameObject txtObj = new GameObject("Texto");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform rtTxt = txtObj.AddComponent<RectTransform>();
        rtTxt.anchorMin = Vector2.zero;
        rtTxt.anchorMax = Vector2.one;
        rtTxt.offsetMin = Vector2.zero;
        rtTxt.offsetMax = Vector2.zero;

        Text txt = txtObj.AddComponent<Text>();
        txt.font = fuente;
        txt.fontSize = 16;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAnchor.MiddleCenter;
        txt.color = colorTexto;
        txt.text = etiqueta;

        return txt;
    }

    public void Abrir(AlbumMunecos.EntradaCatalogo entrada)
    {
        if (entrada == null || !entrada.desbloqueado) return;

        if (munecoActualObj != null)
        {
            Object.Destroy(munecoActualObj);
            munecoActualObj = null;
        }

        txtTitulo.text = entrada.nombre;
        txtCategoria.text = entrada.categoria.ToUpperInvariant();
        txtDescripcion.text = entrada.descripcion;

        pivoteRotacion.localRotation = Quaternion.Euler(0f, 180f, 0f);

        MunecoRagdollSack muneco = MunecoRagdollSack.CrearMunecoSack(
            entrada.id,
            entrada.nombre,
            pivoteRotacion.position,
            entrada.colorTela,
            entrada.colorOjos,
            entrada.tipoAccesorio,
            pivoteRotacion,
            modoExhibicion: true
        );
        muneco.transform.localPosition = Vector3.zero;
        muneco.transform.localRotation = Quaternion.identity;
        munecoActualObj = muneco.gameObject;

        AsignarCapaRecursiva(munecoActualObj, CAPA_VITRINA);

        MeshRenderer[] renderers = munecoActualObj.GetComponentsInChildren<MeshRenderer>();
        Bounds bounds = new Bounds(munecoActualObj.transform.position, Vector3.zero);
        bool primerBound = true;

        for (int i = 0; i < renderers.Length; i++)
        {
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
            Vector3 offsetCentro = munecoActualObj.transform.position - bounds.center;
            munecoActualObj.transform.position += offsetCentro;
        }

        float maxExtension = primerBound ? 0.35f : Mathf.Max(bounds.extents.x, bounds.extents.y, bounds.extents.z);
        radioBaseEncuadre = Mathf.Clamp(maxExtension * 1.32f, 0.24f, 0.56f);

        giroAutomatico = true;
        if (txtBtnGiro != null) txtBtnGiro.text = "Giro auto: ON";
        ReiniciarVista();

        slotDetalleObj.SetActive(true);
        panelDetalle.SetActive(true);
    }

    public void Cerrar()
    {
        if (panelDetalle != null) panelDetalle.SetActive(false);
        if (slotDetalleObj != null) slotDetalleObj.SetActive(false);

        if (munecoActualObj != null)
        {
            Object.Destroy(munecoActualObj);
            munecoActualObj = null;
        }
    }

    public void Actualizar()
    {
        if (!EstaAbierto || pivoteRotacion == null) return;

        if (giroAutomatico)
        {
            rotacionYaw = (rotacionYaw + 28f * Time.unscaledDeltaTime) % 360f;
            AplicarTransformacionCamaraYModelo();
        }
    }

    public void RotarPorArrastre(Vector2 deltaPixeles)
    {
        if (giroAutomatico)
        {
            giroAutomatico = false;
            if (txtBtnGiro != null) txtBtnGiro.text = "Giro auto: OFF";
        }

        rotacionYaw -= deltaPixeles.x * 0.55f;
        rotacionPitch = Mathf.Clamp(rotacionPitch + deltaPixeles.y * 0.45f, -65f, 65f);
        AplicarTransformacionCamaraYModelo();
    }

    public void AjustarZoom(float deltaScroll)
    {
        factorZoom = Mathf.Clamp(factorZoom - deltaScroll * 0.08f, 0.55f, 1.45f);
        AplicarTransformacionCamaraYModelo();
    }

    private void ReiniciarVista()
    {
        rotacionYaw = 180f;
        rotacionPitch = 0f;
        factorZoom = 1.0f;
        AplicarTransformacionCamaraYModelo();
    }

    private void AlternarGiroAutomatico()
    {
        giroAutomatico = !giroAutomatico;
        if (txtBtnGiro != null)
        {
            txtBtnGiro.text = giroAutomatico ? "Giro auto: ON" : "Giro auto: OFF";
        }
    }

    private void AplicarTransformacionCamaraYModelo()
    {
        if (pivoteRotacion != null)
        {
            pivoteRotacion.localRotation = Quaternion.Euler(rotacionPitch, rotacionYaw, 0f);
        }
        if (camaraDetalle != null)
        {
            camaraDetalle.orthographicSize = radioBaseEncuadre * factorZoom;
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

    public void LiberarRecursos()
    {
        Cerrar();
        if (texturaDetalle != null)
        {
            texturaDetalle.Release();
            Object.Destroy(texturaDetalle);
        }
        if (slotDetalleObj != null) Object.Destroy(slotDetalleObj);
        if (panelDetalle != null) Object.Destroy(panelDetalle);
    }

    private class Visor3DArrastreUI : MonoBehaviour, IPointerDownHandler, IDragHandler, IScrollHandler
    {
        private AlbumVisorDetalle visor;

        public void Inicializar(AlbumVisorDetalle propietario)
        {
            visor = propietario;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            // Captura el inicio del clic para permitir arrastre inmediato
        }

        public void OnDrag(PointerEventData eventData)
        {
            visor?.RotarPorArrastre(eventData.delta);
        }

        public void OnScroll(PointerEventData eventData)
        {
            visor?.AjustarZoom(eventData.scrollDelta.y);
        }
    }
}