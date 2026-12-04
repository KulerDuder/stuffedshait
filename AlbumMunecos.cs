using System.Collections.Generic;
using UnityEngine;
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
        public string tipoAccesorio;
        public Color colorTela;
        public Color colorOjos;
        public bool desbloqueado;

        // Vitrina 3D real
        public RenderTexture texturaRender3D;
        public Camera camaraVitrina;
        public Transform pivoteRotacion3D;
        public MeshRenderer[] renderersPiezas;
        public Material[] materialesOriginales;
    }

    private readonly List<EntradaCatalogo> catalogo = new List<EntradaCatalogo>();
    private readonly Dictionary<string, EntradaCatalogo> mapaPorId = new Dictionary<string, EntradaCatalogo>();

    private AlbumEstudio3D estudio3D;
    private AlbumMarco3DCandy marcoCandy;
    private AlbumUI uiAlbum;
    private AlbumVisorDetalle visorDetalle;
    private Camera camaraActiva;

    public bool AlbumAbierto => uiAlbum != null && uiAlbum.AlbumAbierto;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;

        estudio3D = new AlbumEstudio3D(this.transform);
        uiAlbum = new AlbumUI(this.transform, OnSeleccionarMuneco);
        visorDetalle = new AlbumVisorDetalle(uiAlbum.CanvasTransform, estudio3D.TransformEstudio);
        marcoCandy = new AlbumMarco3DCandy(this.transform);
    }

    void OnDestroy()
    {
        visorDetalle?.LiberarRecursos();
        estudio3D?.LiberarRecursos(catalogo);
    }

    void Update()
    {
        if (PulsoTeclaTab())
        {
            AlternarAlbum();
            return;
        }

        if (AlbumAbierto && PulsoTeclaEscape())
        {
            if (visorDetalle != null && visorDetalle.EstaAbierto)
            {
                visorDetalle.Cerrar();
            }
            else
            {
                CerrarAlbum();
            }
            return;
        }

        if (AlbumAbierto)
        {
            estudio3D?.ActualizarRotacion(catalogo);
            visorDetalle?.Actualizar();
        }
    }

    void LateUpdate()
    {
        if (AlbumAbierto && marcoCandy != null)
        {
            marcoCandy.SincronizarConCamara(ObtenerCamara());
        }
    }

    private void OnSeleccionarMuneco(EntradaCatalogo entrada)
    {
        if (entrada != null && entrada.desbloqueado && visorDetalle != null)
        {
            visorDetalle.Abrir(entrada);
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

    public void RegistrarEnCatalogo(
        string id,
        string nombre,
        string descripcion,
        Color colorTela,
        Color colorOjos,
        string categoria = "General",
        string tipoAccesorio = "Ninguno")
    {
        if (mapaPorId.ContainsKey(id)) return;

        int indiceSlot = catalogo.Count;
        EntradaCatalogo entrada = new EntradaCatalogo
        {
            id = id,
            nombre = nombre,
            categoria = categoria,
            descripcion = descripcion,
            tipoAccesorio = tipoAccesorio,
            colorTela = colorTela,
            colorOjos = colorOjos,
            desbloqueado = false
        };

        estudio3D.ConstruirSlotVitrina3D(entrada, indiceSlot);

        catalogo.Add(entrada);
        mapaPorId[id] = entrada;
        uiAlbum.RefrescarUI(catalogo);
    }

    public void DesbloquearMuneco(string id)
    {
        if (!mapaPorId.TryGetValue(id, out EntradaCatalogo entrada)) return;
        if (entrada.desbloqueado) return;

        entrada.desbloqueado = true;
        estudio3D.AplicarAparienciaEstado(entrada);
        uiAlbum.RefrescarUI(catalogo);
    }

    public void AlternarAlbum()
    {
        if (uiAlbum == null) return;
        bool nuevoEstado = !uiAlbum.AlbumAbierto;

        if (!nuevoEstado)
        {
            visorDetalle?.Cerrar();
        }

        uiAlbum.EstablecerVisible(nuevoEstado);
        estudio3D?.EstablecerActivo(nuevoEstado);

        if (marcoCandy != null)
        {
            marcoCandy.EstablecerActivo(nuevoEstado);
            if (nuevoEstado) marcoCandy.SincronizarConCamara(ObtenerCamara());
        }

        JugadorFPSProcedural fps = FindAnyObjectByType<JugadorFPSProcedural>();
        if (fps != null) fps.enabled = !nuevoEstado;

        Cursor.lockState = nuevoEstado ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = nuevoEstado;

        if (nuevoEstado) uiAlbum.RefrescarUI(catalogo);
    }

    public void CerrarAlbum()
    {
        if (!AlbumAbierto) return;

        visorDetalle?.Cerrar();
        uiAlbum.EstablecerVisible(false);
        estudio3D?.EstablecerActivo(false);
        marcoCandy?.EstablecerActivo(false);

        JugadorFPSProcedural fps = FindAnyObjectByType<JugadorFPSProcedural>();
        if (fps != null) fps.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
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