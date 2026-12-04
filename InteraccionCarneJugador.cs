using UnityEngine;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class InteraccionCarneJugador : MonoBehaviour
{
    public static InteraccionCarneJugador Instance { get; private set; }

    [Header("Recompensa por Caja")]
    public int dineroPorCarneEmpaquetada = 5;

    private CintasFabricaCarne sistemaCintas;
    private Transform jugadorTransform;
    private Camera camaraJugador;

    private GameObject carneEnManoObj;
    private bool llevandoCarne = false;

    private GameObject canvasHudObj;
    private Text textoPromptCentral;
    private Text textoNotificacionDinero;
    private float temporizadorNotificacion = 0f;

    private AudioSource audioSource;
    private AudioClip sonidoCogerCarne;
    private AudioClip sonidoCajaMonedas;

    public void Inicializar(CintasFabricaCarne cintas)
    {
        Instance = this;
        sistemaCintas = cintas;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        sonidoCogerCarne = GenerarSonidoCarneHumeda();
        sonidoCajaMonedas = GenerarSonidoPremioDinero();

        CrearHUDInteraccion();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
        if (carneEnManoObj != null) Destroy(carneEnManoObj);
        if (canvasHudObj != null) Destroy(canvasHudObj);
        if (sonidoCogerCarne != null) Destroy(sonidoCogerCarne);
        if (sonidoCajaMonedas != null) Destroy(sonidoCajaMonedas);
    }

    void Update()
    {
        if (jugadorTransform == null)
        {
            GameObject j = GameObject.Find("Jugador_FPS");
            if (j != null) jugadorTransform = j.transform;
        }

        if (camaraJugador == null || !camaraJugador.isActiveAndEnabled)
        {
            camaraJugador = Camera.main != null ? Camera.main : FindAnyObjectByType<Camera>();
        }

        if (jugadorTransform == null || sistemaCintas == null) return;

        float distCentroSala = Vector3.Distance(
            new Vector3(jugadorTransform.position.x, 0f, jugadorTransform.position.z),
            new Vector3(transform.position.x, 0f, transform.position.z)
        );
        bool enSalaCarne = distCentroSala < 18f;

        if (canvasHudObj != null && canvasHudObj.activeSelf != enSalaCarne)
        {
            canvasHudObj.SetActive(enSalaCarne);
            if (!enSalaCarne && llevandoCarne)
            {
                SoltarCarneDeMano(lanzarFisico: false);
            }
        }

        if (!enSalaCarne) return;

        if (AlbumMunecos.Instance != null && AlbumMunecos.Instance.AlbumAbierto) return;

        if (temporizadorNotificacion > 0f)
        {
            temporizadorNotificacion -= Time.deltaTime;
            if (temporizadorNotificacion <= 0f && textoNotificacionDinero != null)
            {
                textoNotificacionDinero.text = "";
            }
        }

        if (!llevandoCarne)
        {
            GestionarRecogidaDesdeSaco();
        }
        else
        {
            ActualizarPoseCarneEnMano();
            GestionarEntregaEnCaja();
        }
    }

    private void GestionarRecogidaDesdeSaco()
    {
        if (sistemaCintas.PuntoSacoCarne == null) return;

        float distSaco = Vector3.Distance(
            new Vector3(jugadorTransform.position.x, 0f, jugadorTransform.position.z),
            new Vector3(sistemaCintas.PuntoSacoCarne.position.x, 0f, sistemaCintas.PuntoSacoCarne.position.z)
        );

        bool cercaSaco = distSaco <= 2.45f;

        if (textoPromptCentral != null)
        {
            textoPromptCentral.text = cercaSaco
                ? "PULSA [E] O [CLIC] PARA COGER CARNE DEL SACO"
                : "ACÉRCATE AL SACO DE CARNE PARA RECOGER CARNE";
            textoPromptCentral.color = cercaSaco
                ? new Color(1.0f, 0.90f, 0.35f)
                : new Color(0.95f, 0.78f, 0.78f);
        }

        if (cercaSaco && PulsoAccionInteraccion())
        {
            CogerCarneEnMano();
        }
    }

    private void CogerCarneEnMano()
    {
        if (camaraJugador == null) return;

        llevandoCarne = true;
        carneEnManoObj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        carneEnManoObj.name = "Carne_En_Mano_Jugador";
        carneEnManoObj.transform.SetParent(camaraJugador.transform, false);
        carneEnManoObj.transform.localPosition = new Vector3(0.32f, -0.26f, 0.62f);
        carneEnManoObj.transform.localScale = new Vector3(0.24f, 0.16f, 0.22f);
        Destroy(carneEnManoObj.GetComponent<Collider>());
        carneEnManoObj.GetComponent<MeshRenderer>().sharedMaterial = sistemaCintas.MaterialCarneCruda;

        if (audioSource != null && sonidoCogerCarne != null)
        {
            audioSource.PlayOneShot(sonidoCogerCarne, 0.14f);
        }
    }

    private void ActualizarPoseCarneEnMano()
    {
        if (carneEnManoObj == null) return;
        float bob = Mathf.Sin(Time.time * 7f) * 0.012f;
        carneEnManoObj.transform.localPosition = new Vector3(0.32f, -0.26f + bob, 0.62f);
        carneEnManoObj.transform.localRotation = Quaternion.Euler(12f, Time.time * 35f, 8f);
    }

    private void GestionarEntregaEnCaja()
    {
        Vector3 puntoConsulta = camaraJugador != null
            ? camaraJugador.transform.position + camaraJugador.transform.forward * 1.45f
            : jugadorTransform.position + jugadorTransform.forward * 1.45f;

        CintasFabricaCarne.CajaCirculante cajaCercana = sistemaCintas.BuscarCajaInteractivaCercana(puntoConsulta, 1.65f);
        if (cajaCercana == null)
        {
            cajaCercana = sistemaCintas.BuscarCajaInteractivaCercana(jugadorTransform.position + Vector3.up * 0.9f, 2.15f);
        }

        if (textoPromptCentral != null)
        {
            if (cajaCercana != null)
            {
                textoPromptCentral.text = $"[E] / [CLIC] PONER CARNE EN LA CAJA (+${dineroPorCarneEmpaquetada})";
                textoPromptCentral.color = new Color(0.42f, 1.0f, 0.56f);
            }
            else
            {
                textoPromptCentral.text = "CARNE EN MANO — PONLA EN UNA CAJA DE LA CINTA [E / CLIC]";
                textoPromptCentral.color = new Color(1.0f, 0.88f, 0.42f);
            }
        }

        if (PulsoAccionInteraccion())
        {
            if (cajaCercana != null && sistemaCintas.DepositarCarneEnCaja(cajaCercana))
            {
                SoltarCarneDeMano(lanzarFisico: false);
                NotificarEntregaExitosa();
            }
            else
            {
                SoltarCarneDeMano(lanzarFisico: true);
            }
        }
    }

    private void SoltarCarneDeMano(bool lanzarFisico)
    {
        Vector3 posSalida = carneEnManoObj != null ? carneEnManoObj.transform.position : (jugadorTransform.position + Vector3.up * 1.2f);
        Vector3 dirLanzamiento = camaraJugador != null ? camaraJugador.transform.forward : jugadorTransform.forward;

        if (carneEnManoObj != null)
        {
            Destroy(carneEnManoObj);
            carneEnManoObj = null;
        }
        llevandoCarne = false;

        if (lanzarFisico && sistemaCintas != null)
        {
            GameObject trozoFisico = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            trozoFisico.name = "Trozo_Carne_Lanzado";
            trozoFisico.transform.position = posSalida;
            trozoFisico.transform.localScale = new Vector3(0.24f, 0.16f, 0.22f);
            trozoFisico.GetComponent<MeshRenderer>().sharedMaterial = sistemaCintas.MaterialCarneCruda;

            Rigidbody rb = trozoFisico.AddComponent<Rigidbody>();
            rb.mass = 0.4f;
            rb.linearVelocity = dirLanzamiento * 4.2f + Vector3.up * 1.8f;

            trozoFisico.AddComponent<TrozoCarneSuelto>();
        }
    }

    public void NotificarEntregaExitosa()
    {
        Money gestorMoney = Money.Instance != null ? Money.Instance : FindAnyObjectByType<Money>();
        bool sumado = false;

        if (gestorMoney != null)
        {
            gestorMoney.AgregarDinero(dineroPorCarneEmpaquetada);
            sumado = true;
        }

        if (audioSource != null && sonidoCajaMonedas != null)
        {
            audioSource.PlayOneShot(sonidoCajaMonedas, 0.16f);
        }

        if (textoNotificacionDinero != null)
        {
            textoNotificacionDinero.text = sumado
                ? $"+${dineroPorCarneEmpaquetada} GANADOS  •  ¡CRUZA EL PORTAL PARA VOLVER A JUGAR!"
                : $"+${dineroPorCarneEmpaquetada} (AVISO: NO SE ENCONTRÓ MONEY EN ESCENA)";
            temporizadorNotificacion = 3.2f;
        }
    }

    private void CrearHUDInteraccion()
    {
        canvasHudObj = new GameObject("HUD_Fabrica_Carne");
        Canvas canvas = canvasHudObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 95;

        CanvasScaler scaler = canvasHudObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null) fuente = Font.CreateDynamicFontFromOSFont("Arial", 24);

        GameObject barraObj = new GameObject("Barra_Prompt_Carne");
        barraObj.transform.SetParent(canvasHudObj.transform, false);
        RectTransform rtBarra = barraObj.AddComponent<RectTransform>();
        rtBarra.anchorMin = new Vector2(0.5f, 0f);
        rtBarra.anchorMax = new Vector2(0.5f, 0f);
        rtBarra.pivot = new Vector2(0.5f, 0f);
        rtBarra.anchoredPosition = new Vector2(0f, 34f);
        rtBarra.sizeDelta = new Vector2(780f, 48f);

        Image bg = barraObj.AddComponent<Image>();
        bg.color = new Color(0.14f, 0.03f, 0.05f, 0.82f);

        GameObject txtObj = new GameObject("Texto_Prompt");
        txtObj.transform.SetParent(barraObj.transform, false);
        RectTransform rtTxt = txtObj.AddComponent<RectTransform>();
        rtTxt.anchorMin = Vector2.zero;
        rtTxt.anchorMax = Vector2.one;
        rtTxt.offsetMin = new Vector2(16f, 4f);
        rtTxt.offsetMax = new Vector2(-16f, -4f);

        textoPromptCentral = txtObj.AddComponent<Text>();
        textoPromptCentral.font = fuente;
        textoPromptCentral.fontSize = 20;
        textoPromptCentral.fontStyle = FontStyle.Bold;
        textoPromptCentral.alignment = TextAnchor.MiddleCenter;
        textoPromptCentral.color = new Color(1.0f, 0.88f, 0.42f);

        GameObject notifObj = new GameObject("Notificacion_Dinero_Carne");
        notifObj.transform.SetParent(canvasHudObj.transform, false);
        RectTransform rtNotif = notifObj.AddComponent<RectTransform>();
        rtNotif.anchorMin = new Vector2(0.5f, 1f);
        rtNotif.anchorMax = new Vector2(0.5f, 1f);
        rtNotif.pivot = new Vector2(0.5f, 1f);
        rtNotif.anchoredPosition = new Vector2(0f, -84f);
        rtNotif.sizeDelta = new Vector2(820f, 46f);

        textoNotificacionDinero = notifObj.AddComponent<Text>();
        textoNotificacionDinero.font = fuente;
        textoNotificacionDinero.fontSize = 23;
        textoNotificacionDinero.fontStyle = FontStyle.Bold;
        textoNotificacionDinero.alignment = TextAnchor.MiddleCenter;
        textoNotificacionDinero.color = new Color(0.45f, 1.0f, 0.58f);
        textoNotificacionDinero.text = "";

        Shadow sombra = notifObj.AddComponent<Shadow>();
        sombra.effectColor = new Color(0f, 0f, 0f, 0.9f);
        sombra.effectDistance = new Vector2(2f, -2f);
    }

    private static bool PulsoAccionInteraccion()
    {
#if ENABLE_INPUT_SYSTEM
        bool teclaE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        return teclaE || clic;
#else
        return Input.GetKeyDown(KeyCode.E) || Input.GetMouseButtonDown(0);
#endif
    }

    private static AudioClip GenerarSonidoCarneHumeda()
    {
        int sr = 44100;
        float dur = 0.22f;
        int n = Mathf.CeilToInt(sr * dur);
        float[] data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float env = Mathf.Sin((t / dur) * Mathf.PI);
            float freq = 140f + Mathf.Sin(t * 95f) * 65f;
            float ruido = (Mathf.PerlinNoise(t * 420f, 1.7f) - 0.5f) * 0.6f;
            data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) * 0.5f + ruido) * env * 0.45f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Carne_Humeda", n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip GenerarSonidoPremioDinero()
    {
        int sr = 44100;
        float dur = 0.34f;
        int n = Mathf.CeilToInt(sr * dur);
        float[] data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float freq = t < 0.14f ? 987.77f : 1318.51f;
            float tLoc = t < 0.14f ? t : (t - 0.14f);
            float env = Mathf.Exp(-tLoc * 14f);
            data[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * env * 0.45f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Dinero_Carne", n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}