using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

public class AlbumUI
{
    private readonly GameObject canvasObj;
    private readonly GameObject panelAlbum;
    private readonly Transform contenedorGrid;
    private readonly Text textoContadorHUD;
    private readonly Text textoContadorAlbum;
    private readonly Action<AlbumMunecos.EntradaCatalogo> onSeleccionarMuneco;

    public Transform CanvasTransform => canvasObj != null ? canvasObj.transform : null;
    public bool AlbumAbierto => panelAlbum != null && panelAlbum.activeSelf;

    public AlbumUI(Transform padre, Action<AlbumMunecos.EntradaCatalogo> alSeleccionar = null)
    {
        onSeleccionarMuneco = alSeleccionar;
        AsegurarEventSystem();

        canvasObj = new GameObject("Canvas_Album_Munecos");
        canvasObj.transform.SetParent(padre);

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
        rtContAlb.anchorMin = new Vector2(0.55f, 0f);
        rtContAlb.anchorMax = new Vector2(1f, 1f);
        rtContAlb.offsetMin = Vector2.zero;
        rtContAlb.offsetMax = new Vector2(-28f, 0f);

        textoContadorAlbum = contAlbumObj.AddComponent<Text>();
        textoContadorAlbum.font = fuente;
        textoContadorAlbum.fontSize = 19;
        textoContadorAlbum.fontStyle = FontStyle.Bold;
        textoContadorAlbum.alignment = TextAnchor.MiddleRight;
        textoContadorAlbum.color = new Color(0.18f, 0.48f, 0.36f);
        textoContadorAlbum.text = "DESBLOQUEADOS: 0 / 0   [TAB / ESC]";

        GameObject gridObj = new GameObject("Grid_Peluches");
        gridObj.transform.SetParent(ventana.transform, false);
        RectTransform rtGrid = gridObj.AddComponent<RectTransform>();
        rtGrid.anchorMin = new Vector2(0f, 0f);
        rtGrid.anchorMax = new Vector2(1f, 1f);
        rtGrid.offsetMin = new Vector2(22f, 16f);
        rtGrid.offsetMax = new Vector2(-22f, -76f);

        GridLayoutGroup grid = gridObj.AddComponent<GridLayoutGroup>();
        grid.cellSize = new Vector2(230f, 150f);
        grid.spacing = new Vector2(12f, 8f);
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 6;
        grid.childAlignment = TextAnchor.UpperCenter;

        contenedorGrid = gridObj.transform;
        panelAlbum.SetActive(false);
    }

    private static void AsegurarEventSystem()
    {
        if (UnityEngine.Object.FindAnyObjectByType<EventSystem>() != null) return;

        GameObject esObj = new GameObject("EventSystem_Album");
        esObj.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
        esObj.AddComponent<InputSystemUIInputModule>();
#else
        esObj.AddComponent<StandaloneInputModule>();
#endif
    }

    public void EstablecerVisible(bool visible)
    {
        if (panelAlbum != null)
        {
            panelAlbum.SetActive(visible);
        }
    }

    public void RefrescarUI(List<AlbumMunecos.EntradaCatalogo> catalogo)
    {
        int desbloqueados = 0;
        for (int i = 0; i < catalogo.Count; i++)
        {
            if (catalogo[i].desbloqueado) desbloqueados++;
        }

        if (textoContadorHUD != null)
            textoContadorHUD.text = $"[TAB] ÁLBUM: {desbloqueados} / {catalogo.Count}";

        if (textoContadorAlbum != null)
        {
            string pistaClic = desbloqueados > 0 ? "CLIC PARA INSPECCIONAR  •  " : "";
            textoContadorAlbum.text = $"{pistaClic}DESBLOQUEADOS: {desbloqueados} / {catalogo.Count}   [TAB / ESC]";
        }

        if (contenedorGrid == null) return;

        for (int i = contenedorGrid.childCount - 1; i >= 0; i--)
        {
            UnityEngine.Object.Destroy(contenedorGrid.GetChild(i).gameObject);
        }

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont("Arial", 16);

        foreach (AlbumMunecos.EntradaCatalogo item in catalogo)
        {
            AlbumMunecos.EntradaCatalogo entradaCaptura = item;

            GameObject tarjeta = new GameObject($"Tarjeta_{item.id}");
            tarjeta.transform.SetParent(contenedorGrid, false);

            Image bg = tarjeta.AddComponent<Image>();
            bg.color = item.desbloqueado
                ? new Color(1.00f, 0.98f, 0.92f, 1f)
                : new Color(0.90f, 0.86f, 0.95f, 1f);

            if (item.desbloqueado)
            {
                Button btn = tarjeta.AddComponent<Button>();
                btn.targetGraphic = bg;
                ColorBlock colores = btn.colors;
                colores.normalColor = Color.white;
                colores.highlightedColor = new Color(1.00f, 0.92f, 0.96f, 1f);
                colores.pressedColor = new Color(0.95f, 0.84f, 0.90f, 1f);
                btn.colors = colores;
                btn.onClick.AddListener(() => onSeleccionarMuneco?.Invoke(entradaCaptura));
            }

            GameObject visorObj = new GameObject("Visor_Muneco_3D");
            visorObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtVisor = visorObj.AddComponent<RectTransform>();
            rtVisor.anchorMin = new Vector2(0.5f, 1f);
            rtVisor.anchorMax = new Vector2(0.5f, 1f);
            rtVisor.pivot = new Vector2(0.5f, 1f);
            rtVisor.anchoredPosition = new Vector2(0f, -5f);
            rtVisor.sizeDelta = new Vector2(76f, 76f);

            RawImage raw = visorObj.AddComponent<RawImage>();
            raw.texture = item.texturaRender3D;
            raw.color = Color.white;

            if (!item.desbloqueado)
            {
                GameObject signoObj = new GameObject("Interrogacion_Misteriosa");
                signoObj.transform.SetParent(visorObj.transform, false);
                RectTransform rtSigno = signoObj.AddComponent<RectTransform>();
                rtSigno.anchorMin = Vector2.zero;
                rtSigno.anchorMax = Vector2.one;
                rtSigno.offsetMin = Vector2.zero;
                rtSigno.offsetMax = Vector2.zero;

                Text txtSigno = signoObj.AddComponent<Text>();
                txtSigno.font = fuente;
                txtSigno.fontSize = 38;
                txtSigno.fontStyle = FontStyle.Bold;
                txtSigno.alignment = TextAnchor.MiddleCenter;
                txtSigno.color = new Color(1.0f, 0.88f, 0.36f, 0.95f);
                txtSigno.text = "?";

                Shadow sombraSigno = signoObj.AddComponent<Shadow>();
                sombraSigno.effectColor = new Color(0.15f, 0.08f, 0.22f, 0.95f);
                sombraSigno.effectDistance = new Vector2(2f, -2f);
            }

            GameObject nomObj = new GameObject("Nombre");
            nomObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtNom = nomObj.AddComponent<RectTransform>();
            rtNom.anchorMin = new Vector2(0f, 1f);
            rtNom.anchorMax = new Vector2(1f, 1f);
            rtNom.pivot = new Vector2(0.5f, 1f);
            rtNom.anchoredPosition = new Vector2(0f, -83f);
            rtNom.sizeDelta = new Vector2(-12f, 20f);

            Text txtNom = nomObj.AddComponent<Text>();
            txtNom.font = fuente;
            txtNom.fontSize = 13;
            txtNom.fontStyle = FontStyle.Bold;
            txtNom.alignment = TextAnchor.MiddleCenter;
            txtNom.color = item.desbloqueado ? new Color(0.76f, 0.24f, 0.44f) : new Color(0.46f, 0.40f, 0.56f);
            txtNom.text = item.desbloqueado ? item.nombre : "???";

            GameObject descObj = new GameObject("Descripcion");
            descObj.transform.SetParent(tarjeta.transform, false);
            RectTransform rtDesc = descObj.AddComponent<RectTransform>();
            rtDesc.anchorMin = new Vector2(0f, 0f);
            rtDesc.anchorMax = new Vector2(1f, 1f);
            rtDesc.offsetMin = new Vector2(8f, 4f);
            rtDesc.offsetMax = new Vector2(-8f, -103f);

            Text txtDesc = descObj.AddComponent<Text>();
            txtDesc.font = fuente;
            txtDesc.fontSize = 10;
            txtDesc.alignment = TextAnchor.UpperCenter;
            txtDesc.color = item.desbloqueado ? new Color(0.24f, 0.20f, 0.28f) : new Color(0.52f, 0.47f, 0.60f);
            txtDesc.text = item.desbloqueado
                ? item.descripcion
                : "Consigue este peluche en la máquina de garras para desbloquearlo.";
        }
    }
}