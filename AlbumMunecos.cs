using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class AlbumMunecos : MonoBehaviour
{
    public static AlbumMunecos Instance { get; private set; }

    public class EntradaCatalogo
    {
        public string id;
        public string nombre;
        public string categoria;
        public string descripcion;
        public Color colorTela;
        public Color colorOjos;
        public bool desbloqueado;
        public Texture2D iconoRetrato;
    }

    private readonly List<EntradaCatalogo> catalogo = new List<EntradaCatalogo>();
    private readonly Dictionary<string, EntradaCatalogo> mapaPorId = new Dictionary<string, EntradaCatalogo>();

    private GameObject canvasObj;
    private GameObject panelAlbum;
    private Transform contenedorGrid;
    private Text textoContadorHUD;
    private Text textoContadorAlbum;

    // Marco 3D cilindrico de baston de caramelo pastel brillante
    private GameObject marco3DCandyObj;
    private Material matCandy3D;
    private Texture2D texturaCandyPastel;
    private Camera camaraActiva;

    public bool AlbumAbierto => panelAlbum != null && panelAlbum.activeSelf;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        texturaCandyPastel = CrearTexturaCandyPastelBrillante();
        CrearInterfazAlbum();
        ConstruirMarco3DCilindricoCandy();
    }

    void Update()
    {
        if (PulsoTeclaTab())
        {
            AlternarAlbum();
        }
        else if (AlbumAbierto && PulsoTeclaEscape())
        {
            CerrarAlbum();
        }
    }

    void LateUpdate()
    {
        if (AlbumAbierto && marco3DCandyObj != null)
        {
            SincronizarMarco3DConCamara();
        }
    }

    Camera ObtenerCamara()
    {
        if (camaraActiva != null && camaraActiva.isActiveAndEnabled) return camaraActiva;
        if (Camera.main != null)
        {
            camaraActiva = Camera.main;
            return camaraActiva;
        }
        camaraActiva = FindAnyObjectByType<Camera>();
        return camaraActiva;
    }

    public void RegistrarEnCatalogo(string id, string nombre, string descripcion, Color colorTela, Color colorOjos, string categoria = "General")
    {
        if (mapaPorId.ContainsKey(id)) return;

        EntradaCatalogo entrada = new EntradaCatalogo
        {
            id = id,
            nombre = nombre,
            categoria = categoria,
            descripcion = descripcion,
            colorTela = colorTela,
            colorOjos = colorOjos,
            desbloqueado = false,
            iconoRetrato = GenerarRetratoPeluche(colorTela, colorOjos, id)
        };

        catalogo.Add(entrada);
        mapaPorId[id] = entrada;
        RefrescarUI();
    }

    public void DesbloquearMuneco(string id)
    {
        if (!mapaPorId.TryGetValue(id, out EntradaCatalogo entrada)) return;
        if (entrada.desbloqueado) return;

        entrada.desbloqueado = true;
        RefrescarUI();
    }

    public void AlternarAlbum()
    {
        if (panelAlbum == null) return;
        bool nuevoEstado = !panelAlbum.activeSelf;
        panelAlbum.SetActive(nuevoEstado);

        if (marco3DCandyObj != null)
        {
            marco3DCandyObj.SetActive(nuevoEstado);
            if (nuevoEstado) SincronizarMarco3DConCamara();
        }

        JugadorFPSProcedural fps = FindAnyObjectByType<JugadorFPSProcedural>();
        if (fps != null) fps.enabled = !nuevoEstado;

        Cursor.lockState = nuevoEstado ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = nuevoEstado;

        if (nuevoEstado) RefrescarUI();
    }

    public void CerrarAlbum()
    {
        if (panelAlbum == null || !panelAlbum.activeSelf) return;
        panelAlbum.SetActive(false);

        if (marco3DCandyObj != null)
            marco3DCandyObj.SetActive(false);

        JugadorFPSProcedural fps = FindAnyObjectByType<JugadorFPSProcedural>();
        if (fps != null) fps.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void ConstruirMarco3DCilindricoCandy()
    {
        marco3DCandyObj = new GameObject("Marco_3D_Candy_Cilindrico");
        marco3DCandyObj.transform.SetParent(this.transform);

        matCandy3D = CrearMaterialCandy3DHDRP(texturaCandyPastel);

        float medioAncho = 0.778f;
        float medioAlto = 0.466f;
        float radioCilindro = 0.028f;

        CrearBarraCilindrica("Barra_Superior", new Vector3(0f, medioAlto, 0f), Quaternion.Euler(0f, 0f, 90f),
            new Vector3(radioCilindro * 2f, medioAncho, radioCilindro * 2f), new Vector2(1f, 14f));

        CrearBarraCilindrica("Barra_Inferior", new Vector3(0f, -medioAlto, 0f), Quaternion.Euler(0f, 0f, 90f),
            new Vector3(radioCilindro * 2f, medioAncho, radioCilindro * 2f), new Vector2(1f, 14f));

        CrearBarraCilindrica("Barra_Izquierda", new Vector3(-medioAncho, 0f, 0f), Quaternion.identity,
            new Vector3(radioCilindro * 2f, medioAlto, radioCilindro * 2f), new Vector2(1f, 8.5f));

        CrearBarraCilindrica("Barra_Derecha", new Vector3(medioAncho, 0f, 0f), Quaternion.identity,
            new Vector3(radioCilindro * 2f, medioAlto, radioCilindro * 2f), new Vector2(1f, 8.5f));

        Vector3[] esquinas = new Vector3[]
        {
            new Vector3(-medioAncho,  medioAlto, 0f),
            new Vector3( medioAncho,  medioAlto, 0f),
            new Vector3(-medioAncho, -medioAlto, 0f),
            new Vector3( medioAncho, -medioAlto, 0f)
        };

        for (int i = 0; i < esquinas.Length; i++)
        {
            GameObject esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            esfera.name = $"Esquina_Candy_{i}";
            esfera.transform.SetParent(marco3DCandyObj.transform, false);
            esfera.transform.localPosition = esquinas[i];
            esfera.transform.localScale = Vector3.one * (radioCilindro * 2.15f);
            Destroy(esfera.GetComponent<Collider>());

            MeshRenderer mr = esfera.GetComponent<MeshRenderer>();
            mr.sharedMaterial = matCandy3D;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        GameObject luzObj = new GameObject("Luz_Brillo_Candy_3D");
        luzObj.transform.SetParent(marco3DCandyObj.transform, false);
        luzObj.transform.localPosition = new Vector3(0f, 0.15f, -0.45f);

        Light luz = luzObj.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.97f, 0.99f);
        luz.intensity = 420f;
        luz.range = 3.0f;
        luz.shadows = LightShadows.None;

        HDAdditionalLightData hdLight = luzObj.AddComponent<HDAdditionalLightData>();
        hdLight.EnableShadows(false);

        marco3DCandyObj.SetActive(false);
    }

    void CrearBarraCilindrica(string nombre, Vector3 posLocal, Quaternion rotLocal, Vector3 escalaLocal, Vector2 tilingUV)
    {
        GameObject cil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cil.name = nombre;
        cil.transform.SetParent(marco3DCandyObj.transform, false);
        cil.transform.localPosition = posLocal;
        cil.transform.localRotation = rotLocal;
        cil.transform.localScale = escalaLocal;
        Destroy(cil.GetComponent<Collider>());

        Material matInstancia = new Material(matCandy3D);
        matInstancia.SetTextureScale("_BaseColorMap", tilingUV);
        matInstancia.SetTextureScale("_MainTex", tilingUV);
        matInstancia.SetTextureScale("_EmissiveColorMap", tilingUV);
        HDMaterial.ValidateMaterial(matInstancia);

        MeshRenderer mr = cil.GetComponent<MeshRenderer>();
        mr.material = matInstancia;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    void SincronizarMarco3DConCamara()
    {
        Camera cam = ObtenerCamara();
        if (cam == null) return;

        float distancia = Mathf.Max(cam.nearClipPlane + 0.35f, 0.65f);
        float alturaFrustum = 2.0f * distancia * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float factorEscala = alturaFrustum / 1.08f;

        marco3DCandyObj.transform.position = cam.transform.position + cam.transform.forward * distancia;
        marco3DCandyObj.transform.rotation = cam.transform.rotation;
        marco3DCandyObj.transform.localScale = Vector3.one * factorEscala;
    }

    Material CrearMaterialCandy3DHDRP(Texture2D textura)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BaseColorMap", textura);
        mat.SetTexture("_MainTex", textura);
        mat.SetFloat("_Smoothness", 0.95f);
        mat.SetFloat("_Metallic", 0.02f);

        mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
        mat.SetTexture("_EmissiveColorMap", textura);
        mat.SetColor("_EmissiveColor", Color.white * 3.2f);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;

        HDMaterial.ValidateMaterial(mat);
        return mat;
    }

    void CrearInterfazAlbum()
    {
        canvasObj = new GameObject("Canvas_Album_Munecos");
        canvasObj.transform.SetParent(this.transform);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 120;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont("Arial", 24);

        GameObject hudObj = new GameObject("HUD_Contador_Album");
        hudObj.transform.SetParent(canvasObj.transform, false);
        RectTransform rtHud = hudObj.AddComponent<RectTransform>();
        rtHud.anchorMin = new Vector2(1f, 1f);
        rtHud.anchorMax = new Vector2(1f, 1f);
        rtHud.pivot = new Vector2(1f, 1f);
        rtHud.anchoredPosition = new Vector2(-28f, -24f);
        rtHud.sizeDelta = new Vector2(360f, 48f);

        Image fondoHud = hudObj.AddComponent<Image>();
        fondoHud.color = new Color(0.12f, 0.09f, 0.16f, 0.80f);

        GameObject txtHudObj = new GameObject("Texto_HUD");
        txtHudObj.transform.SetParent(hudObj.transform, false);
        RectTransform rtTxtHud = txtHudObj.AddComponent<RectTransform>();
        rtTxtHud.anchorMin = Vector2.zero;
        rtTxtHud.anchorMax = Vector2.one;
        rtTxtHud.offsetMin = new Vector2(12f, 4f);
        rtTxtHud.offsetMax = new Vector2(-12f, -4f);

        textoContadorHUD = txtHudObj.AddComponent<Text>();
        textoContadorHUD.font = fuente;
        textoContadorHUD.fontSize = 21;
        textoContadorHUD.fontStyle = FontStyle.Bold;
        textoContadorHUD.alignment = TextAnchor.MiddleCenter;
        textoContadorHUD.color = new Color(1f, 0.90f, 0.45f);
        textoContadorHUD.text = "[TAB] ÁLBUM: 0 / 0";

        panelAlbum = new GameObject("Panel_Modal_Album");
        panelAlbum.transform.SetParent(canvasObj.transform, false);
        RectTransform rtModal = panelAlbum.AddComponent<RectTransform>();
        rtModal.anchorMin = Vector2.zero;
        rtModal.anchorMax = Vector2.one;
        rtModal.offsetMin = Vector2.zero;
        rtModal.offsetMax = Vector2.zero;

        Image velo = panelAlbum.AddComponent<Image>();
        velo.color = new Color(0.22f, 0.16f, 0.28f, 0.42f);

        GameObject ventana = new GameObject("Ventana_Album");
        ventana.transform.SetParent(panelAlbum.transform, false);
        RectTransform rtVentana = ventana.AddComponent<RectTransform>();
        rtVentana.anchorMin = new Vector2(0.5f, 0.5f);
        rtVentana.anchorMax = new Vector2(0.5f, 0.5f);
        rtVentana.pivot = new Vector2(0.5f, 0.5f);
        rtVentana.sizeDelta = new Vector2(1490f, 890f);

        Image imgVentana = ventana.AddComponent<Image>();
        imgVentana.color = new Color(0.98f, 0.95f, 0.99f, 0.96f);

        GameObject cabecera = new GameObject("Cabecera");
        cabecera.transform.SetParent(ventana.transform, false);
        RectTransform rtCab = cabecera.AddComponent<RectTransform>();
        rtCab.anchorMin = new Vector2(0f, 1f);
        rtCab.anchorMax = new Vector2(1f, 1f);
        rtCab.pivot = new Vector2(0.5f, 1f);
        rtCab.anchoredPosition = Vector2.zero;
        rtCab.sizeDelta = new Vector2(0f, 70f);

        Image bgCabecera = cabecera.AddComponent<Image>();
        bgCabecera.color = new Color(1.00f, 0.88f, 0.94f, 1f);

        GameObject tituloObj = new GameObject("Titulo_Album");
        tituloObj.transform.SetParent(cabecera.transform, false);
        RectTransform rtTit = tituloObj.AddComponent<RectTransform>();
        rtTit.anchorMin = new Vector2(0f, 0f);
        rtTit.anchorMax = new Vector2(0.65f, 1f);
        rtTit.offsetMin = new Vector2(28f, 0f);
        rtTit.offsetMax = Vector2.zero;

        Text txtTitulo = tituloObj.AddComponent<Text>();
        txtTitulo.font = fuente;
        txtTitulo.fontSize = 28;
        txtTitulo.fontStyle = FontStyle.Bold;
        txtTitulo.alignment = TextAnchor.MiddleLeft;
        txtTitulo.color = new Color(0.42f, 0.16f, 0.36f);
        txtTitulo.text = "ÁLBUM DE PELUCHES COLECCIONABLES";

        GameObject contAlbumObj = new GameObject("Contador_Album");
        contAlbumObj.transform.SetParent(cabecera.transform, false);
        RectTransform rtContAlb = contAlbumObj.AddComponent<RectTransform>();
        rtContAlb.anchorMin = new Vector2(0.60f, 0f);
        rtContAlb.anchorMax = new Vector2(1f, 1f);
        rtContAlb.offsetMin = Vector2.zero;
        rtContAlb.offsetMax = new Vector2(-28f, 0f);

        textoContadorAlbum = contAlbumObj.AddComponent<Text>();
        textoContadorAlbum.font = fuente;
        textoContadorAlbum.fontSize = 20;
        textoContadorAlbum.fontStyle = FontStyle.Bold;
        textoContadorAlbum.alignment = TextAnchor.MiddleRight;
        textoContadorAlbum.color = new Color(0.18f, 0.48f, 0.36f);
        textoContadorAlbum.text = "DESBLOQUEADOS: 0 / 0   [TAB / ESC]";

        // Contenedor Grid (6 columnas x 4 filas = hasta 24 peluches)
        GameObject gridObj = new GameObject("Grid_Peluches");
        gridObj.transform.SetParent(ventana.transform, false);
        RectTransform rtGrid = gridObj.AddComponent<RectTransform>();
        rtGrid.anchorMin = new Vector2(0f, 0f);
        rtGrid.anchorMax = new Vector2(1f, 1f);
        rtGrid.offsetMin = new Vector2(22f, 18f);
        rtGrid.offsetMax = new Vector2(-22f, -78f);

        GridLayoutGroup grid = gridObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(230f, 188f);
        grid.spacing = new Vector2(12f, 10f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 6;
        grid.childAlignment = TextAnchor.UpperCenter;

        contenedorGrid = gridObj.transform;
        panelAlbum.SetActive(false);
    }

    void RefrescarUI()
    {
        int desbloqueados = 0;
        for (int i = 0; i < catalogo.Count; i++)
        {
            if (catalogo[i].desbloqueado) desbloqueados++;
        }

        if (textoContadorHUD != null)
            textoContadorHUD.text = $"[TAB] ÁLBUM: {desbloqueados} / {catalogo.Count}";

        if (textoContadorAlbum != null)
            textoContadorAlbum.text = $"DESBLOQUEADOS: {desbloqueados} / {catalogo.Count}   [TAB / ESC]";

        if (contenedorGrid == null) return;

        for (int i = contenedorGrid.childCount - 1; i >= 0; i--)
        {
            Destroy(contenedorGrid.GetChild(i).gameObject);
        }

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont("Arial", 16);

        foreach (EntradaCatalogo item in catalogo)
        {
            GameObject tarjeta = new GameObject($"Tarjeta_{item.id}");
            tarjeta.transform.SetParent(contenedorGrid, false);

            Image bg = tarjeta.AddComponent<Image>();
            bg.color = item.desbloqueado
                ? new Color(1.00f, 0.98f, 0.92f, 1f)
                : new Color(0.92f, 0.88f, 0.96f, 1f);

            // Retrato compacto
            GameObject retratoObj = new GameObject("Retrato");
            retratoObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtRet = retratoObj.AddComponent<RectTransform>();
            rtRet.anchorMin = new Vector2(0.5f, 1f);
            rtRet.anchorMax = new Vector2(0.5f, 1f);
            rtRet.pivot = new Vector2(0.5f, 1f);
            rtRet.anchoredPosition = new Vector2(0f, -8f);
            rtRet.sizeDelta = new Vector2(76f, 76f);

            RawImage raw = retratoObj.AddComponent<RawImage>();
            raw.texture = item.iconoRetrato;
            raw.color = item.desbloqueado ? Color.white : new Color(0.68f, 0.62f, 0.76f, 0.55f);

            // Nombre
            GameObject nomObj = new GameObject("Nombre");
            nomObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtNom = nomObj.AddComponent<RectTransform>();
            rtNom.anchorMin = new Vector2(0f, 1f);
            rtNom.anchorMax = new Vector2(1f, 1f);
            rtNom.pivot = new Vector2(0.5f, 1f);
            rtNom.anchoredPosition = new Vector2(0f, -88f);
            rtNom.sizeDelta = new Vector2(-12f, 24f);

            Text txtNom = nomObj.AddComponent<Text>();
            txtNom.font = fuente;
            txtNom.fontSize = 14;
            txtNom.fontStyle = FontStyle.Bold;
            txtNom.alignment = TextAnchor.MiddleCenter;
            txtNom.color = item.desbloqueado ? new Color(0.76f, 0.24f, 0.44f) : new Color(0.52f, 0.46f, 0.60f);
            txtNom.text = item.desbloqueado ? item.nombre : "???";

            // Descripcion
            GameObject descObj = new GameObject("Descripcion");
            descObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtDesc = descObj.AddComponent<RectTransform>();
            rtDesc.anchorMin = new Vector2(0f, 0f);
            rtDesc.anchorMax = new Vector2(1f, 1f);
            rtDesc.offsetMin = new Vector2(8f, 6f);
            rtDesc.offsetMax = new Vector2(-8f, -114f);

            Text txtDesc = descObj.AddComponent<Text>();
            txtDesc.font = fuente;
            txtDesc.fontSize = 11;
            txtDesc.alignment = TextAnchor.UpperCenter;
            txtDesc.color = item.desbloqueado ? new Color(0.24f, 0.20f, 0.28f) : new Color(0.55f, 0.50f, 0.62f);
            txtDesc.text = item.desbloqueado
                ? item.descripcion
                : "Consigue este peluche en la máquina de garras para desbloquearlo.";
        }
    }

    Texture2D CrearTexturaCandyPastelBrillante()
    {
        int res = 256;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        Color[] pastelBrillante = new Color[]
        {
            new Color(1.00f, 0.56f, 0.74f),
            new Color(1.00f, 0.76f, 0.52f),
            new Color(1.00f, 0.95f, 0.54f),
            new Color(0.54f, 0.98f, 0.78f),
            new Color(0.56f, 0.86f, 1.00f),
            new Color(0.82f, 0.64f, 1.00f)
        };

        Color blancoGlaseado = new Color(1.00f, 0.99f, 1.00f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res;
                float v = (float)y / res;

                float faseEspiral = (u + v) * 6f;
                int indiceColor = Mathf.FloorToInt(faseEspiral) % pastelBrillante.Length;
                if (indiceColor < 0) indiceColor += pastelBrillante.Length;

                float subCiclo = faseEspiral - Mathf.Floor(faseEspiral);
                float mezclaBlanco = Mathf.SmoothStep(0.46f, 0.52f, subCiclo) * (1f - Mathf.SmoothStep(0.94f, 1.00f, subCiclo));
                Color baseColor = Color.Lerp(pastelBrillante[indiceColor], blancoGlaseado, mezclaBlanco);

                float nacar = (Mathf.PerlinNoise((u + v) * 36f, (u - v) * 10f) - 0.5f) * 0.05f;

                Color finalCol = new Color(
                    Mathf.Clamp01(baseColor.r + nacar),
                    Mathf.Clamp01(baseColor.g + nacar),
                    Mathf.Clamp01(baseColor.b + nacar),
                    1f
                );

                tex.SetPixel(x, y, finalCol);
            }
        }

        tex.Apply();
        return tex;
    }

    Texture2D GenerarRetratoPeluche(Color colorTela, Color colorOjos, string id)
    {
        int res = 128;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        Color fondo = new Color(0.96f, 0.92f, 0.98f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float nx = (x - res * 0.5f) / (res * 0.5f);
                float ny = (y - res * 0.5f) / (res * 0.5f);

                Color c = fondo;

                float distCabeza = Vector2.Distance(new Vector2(nx, ny), new Vector2(0f, -0.05f));
                if (distCabeza < 0.54f)
                {
                    float tejido = Mathf.PerlinNoise(x * 0.35f, y * 0.35f);
                    float sombra = Mathf.Clamp01(1.15f - distCabeza * 0.65f);
                    c = colorTela * Mathf.Lerp(0.86f, 1.15f, tejido) * sombra;
                    c.a = 1f;
                }

                if (id == "sack_realeza")
                {
                    if (ny > 0.42f && ny < 0.72f && Mathf.Abs(nx) < 0.30f)
                        c = new Color(0.95f, 0.76f, 0.16f);
                }
                else if (id == "sack_conejo" || id == "cinnamoroll" || id == "pikachu" || id == "totoro")
                {
                    float orejaI = Vector2.Distance(new Vector2(nx * 1.6f, ny * 0.7f), new Vector2(-0.38f, 0.42f));
                    float orejaD = Vector2.Distance(new Vector2(nx * 1.6f, ny * 0.7f), new Vector2(0.38f, 0.42f));
                    if (orejaI < 0.24f || orejaD < 0.24f)
                        c = (id == "pikachu" && ny > 0.68f) ? new Color(0.08f, 0.08f, 0.09f)
                          : (id == "sack_conejo" ? new Color(0.94f, 0.92f, 0.88f) : colorTela);
                }
                else if (id == "stitch" || id == "grogu")
                {
                    float orejaLatI = Vector2.Distance(new Vector2(nx * 0.7f, ny * 1.6f), new Vector2(-0.46f, 0.06f));
                    float orejaLatD = Vector2.Distance(new Vector2(nx * 0.7f, ny * 1.6f), new Vector2(0.46f, 0.06f));
                    if (orejaLatI < 0.24f || orejaLatD < 0.24f)
                        c = colorTela;
                }
                else if (id == "chopper")
                {
                    if (ny > 0.28f && ny < 0.74f && Mathf.Abs(nx) < 0.46f)
                        c = new Color(0.95f, 0.42f, 0.62f);
                }
                else if (id == "hello_kitty")
                {
                    if (Vector2.Distance(new Vector2(nx, ny), new Vector2(0.28f, 0.36f)) < 0.16f)
                        c = new Color(0.92f, 0.12f, 0.18f);
                }
                else if (id == "pochita")
                {
                    if (ny > 0.45f && ny < 0.78f && Mathf.Abs(nx) < 0.12f)
                        c = new Color(0.75f, 0.78f, 0.82f);
                }
                else if (id == "peluche_ajolote")
                {
                    float brI = Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.55f, 0.08f));
                    float brD = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.55f, 0.08f));
                    if (brI < 0.20f || brD < 0.20f)
                        c = new Color(0.95f, 0.32f, 0.56f);
                }
                else if (id == "abeja_gordita")
                {
                    if (distCabeza < 0.54f && Mathf.Abs(ny + 0.05f) < 0.10f)
                        c = new Color(0.12f, 0.10f, 0.08f);
                }

                float ojoI = Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.20f, 0.02f));
                float ojoD = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.20f, 0.02f));
                if (ojoI < 0.085f || ojoD < 0.085f)
                {
                    c = colorOjos;
                }

                if (id == "pikachu")
                {
                    float mejI = Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.32f, -0.14f));
                    float mejD = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.32f, -0.14f));
                    if (mejI < 0.09f || mejD < 0.09f)
                        c = new Color(0.95f, 0.16f, 0.16f);
                }
                else if (id == "chopper")
                {
                    if (Vector2.Distance(new Vector2(nx, ny), new Vector2(0f, -0.10f)) < 0.09f)
                        c = new Color(0.14f, 0.46f, 0.92f);
                }

                if (id != "hello_kitty" && ny < -0.14f && ny > -0.22f && Mathf.Abs(nx) < 0.18f)
                {
                    c = new Color(0.12f, 0.09f, 0.08f);
                }

                tex.SetPixel(x, y, c);
            }
        }

        tex.Apply();
        return tex;
    }

    bool PulsoTeclaTab()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.tabKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Tab);
#endif
    }

    bool PulsoTeclaEscape()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.Escape);
#endif
    }
}