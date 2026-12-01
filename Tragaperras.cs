using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class Tragaperras : MonoBehaviour
{
    [Header("Ubicacion en la sala")]
    [Tooltip("Con sala de 12x12, Z = 5.35 la deja apoyada contra la pared norte mirando hacia el centro.")]
    public Vector3 posicionEnSala = new Vector3(0f, 0f, 5.35f);
    public Vector3 rotacionEuler = new Vector3(0f, 180f, 0f);

    [Header("Apuestas y Premios")]
    [SerializeField] private long costeGiroActual = 5;
    public int ticketsPorLinea = 3;
    public float distanciaInteraccion = 3.5f;

    [Header("Iluminacion Local y Glow Simbolos")]
    public float intensidadLuzMarquesina = 450f;
    [Range(1f, 16f)] public float intensidadEmisionSimbolos = 5.5f;

    private TragaperrasTexturas.BancoTexturas texturas;
    private TragaperrasConstructor.ReferenciasMaquina maquina;
    private TragaperrasConfig.TipoSimbolo[,] estadoGrid = new TragaperrasConfig.TipoSimbolo[3, 3];

    private Transform jugadorTransform;
    private AudioClip sonidoRecogerTicket;
    private bool girando = false;
    private float tiempoFlash = 0f;

    void Awake()
    {
        costeGiroActual = 5;
    }

    void Start()
    {
        texturas = TragaperrasTexturas.GenerarTodas();
        sonidoRecogerTicket = TragaperrasAudio.GenerarSonidoSatisfactorioTicket();

        maquina = TragaperrasConstructor.ConstruirMaquina(
            this.transform, posicionEnSala, rotacionEuler,
            costeGiroActual, intensidadLuzMarquesina, intensidadEmisionSimbolos);

        InicializarTableroAleatorio();
    }

    void Update()
    {
        if (jugadorTransform == null)
        {
            GameObject jugador = GameObject.Find("Jugador_FPS");
            if (jugador != null) jugadorTransform = jugador.transform;
        }

        ActualizarEfectosVisuales();
        ComprobarInteraccion();
    }

    void ComprobarInteraccion()
    {
        if (girando || jugadorTransform == null) return;

        float distancia = Vector3.Distance(
            new Vector3(jugadorTransform.position.x, 0f, jugadorTransform.position.z),
            new Vector3(posicionEnSala.x, 0f, posicionEnSala.z)
        );

        if (distancia <= distanciaInteraccion && SePulsoAccion())
        {
            IntentarGirar();
        }
    }

    bool SePulsoAccion()
    {
#if ENABLE_INPUT_SYSTEM
        bool teclaE = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked;
        return teclaE || clic;
#else
        return Input.GetKeyDown(KeyCode.E) || (Input.GetMouseButtonDown(0) && Cursor.lockState == CursorLockMode.Locked);
#endif
    }

    void IntentarGirar()
    {
        if (Money.Instance != null && !Money.Instance.GastarDinero(costeGiroActual))
        {
            if (maquina.textoEstadoPantalla != null)
            {
                maquina.textoEstadoPantalla.text = "SIN FONDOS";
                maquina.textoEstadoPantalla.color = Color.red;
            }
            return;
        }

        StartCoroutine(RutinaGiro());
    }

    IEnumerator RutinaGiro()
    {
        girando = true;
        if (maquina.textoEstadoPantalla != null)
        {
            maquina.textoEstadoPantalla.text = "GIRANDO...";
            maquina.textoEstadoPantalla.color = new Color(1f, 0.85f, 0.25f);
        }

        float duracionPalanca = 0.20f;
        float t = 0f;
        while (t < duracionPalanca)
        {
            t += Time.deltaTime;
            float angulo = Mathf.Lerp(0f, 55f, t / duracionPalanca);
            if (maquina.pivotePalanca != null) maquina.pivotePalanca.localRotation = Quaternion.Euler(angulo, 0f, 0f);
            yield return null;
        }

        StartCoroutine(RetornarPalanca());

        var catalogo = TragaperrasConfig.CATALOGO_SIMBOLOS;
        TragaperrasConfig.TipoSimbolo[,] resultadoFinal = new TragaperrasConfig.TipoSimbolo[3, 3];
        for (int f = 0; f < 3; f++)
        {
            for (int c = 0; c < 3; c++)
            {
                resultadoFinal[f, c] = catalogo[Random.Range(0, catalogo.Length)];
            }
        }

        float[] tiemposParada = new float[] { 0.80f, 1.25f, 1.70f };
        bool[] columnaDetenida = new bool[] { false, false, false };
        float cronometro = 0f;
        float timerCambio = 0f;

        while (!columnaDetenida[2])
        {
            cronometro += Time.deltaTime;
            timerCambio += Time.deltaTime;

            if (timerCambio >= 0.06f)
            {
                timerCambio = 0f;
                for (int c = 0; c < 3; c++)
                {
                    if (!columnaDetenida[c])
                    {
                        for (int f = 0; f < 3; f++)
                        {
                            AplicarSimboloACelda(f, c, catalogo[Random.Range(0, catalogo.Length)]);
                        }
                    }
                }
            }

            for (int c = 0; c < 3; c++)
            {
                if (!columnaDetenida[c] && cronometro >= tiemposParada[c])
                {
                    columnaDetenida[c] = true;
                    for (int f = 0; f < 3; f++)
                    {
                        estadoGrid[f, c] = resultadoFinal[f, c];
                        AplicarSimboloACelda(f, c, resultadoFinal[f, c]);
                    }
                }
            }

            yield return null;
        }

        EvaluarPremios();
        girando = false;
    }

    IEnumerator RetornarPalanca()
    {
        float duracion = 0.32f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float angulo = Mathf.Lerp(55f, 0f, t / duracion);
            if (maquina.pivotePalanca != null) maquina.pivotePalanca.localRotation = Quaternion.Euler(angulo, 0f, 0f);
            yield return null;
        }
        if (maquina.pivotePalanca != null) maquina.pivotePalanca.localRotation = Quaternion.identity;
    }

    void EvaluarPremios()
    {
        int lineasGanadoras = 0;

        for (int f = 0; f < 3; f++)
        {
            if (estadoGrid[f, 0] == estadoGrid[f, 1] && estadoGrid[f, 1] == estadoGrid[f, 2])
                lineasGanadoras++;
        }

        if (estadoGrid[0, 0] == estadoGrid[1, 1] && estadoGrid[1, 1] == estadoGrid[2, 2])
            lineasGanadoras++;

        if (estadoGrid[0, 2] == estadoGrid[1, 1] && estadoGrid[1, 1] == estadoGrid[2, 0])
            lineasGanadoras++;

        if (lineasGanadoras > 0)
        {
            int totalTicketsGanados = lineasGanadoras * ticketsPorLinea;
            tiempoFlash = 2.0f;
            if (maquina.textoEstadoPantalla != null)
            {
                maquina.textoEstadoPantalla.text = $"+{totalTicketsGanados} TICKETS!";
                maquina.textoEstadoPantalla.color = new Color(1.0f, 0.82f, 0.2f);
            }

            StartCoroutine(TragaperrasPremios.ExpulsarTicketsHaciaJugador(
                this, totalTicketsGanados, texturas.ticket,
                maquina.puntoSalidaTickets, this.transform, jugadorTransform,
                maquina.audioSource, sonidoRecogerTicket));
        }
        else if (maquina.textoEstadoPantalla != null)
        {
            maquina.textoEstadoPantalla.text = $"PULSA [E] (${costeGiroActual})";
            maquina.textoEstadoPantalla.color = new Color(0.9f, 0.9f, 0.85f);
        }
    }

    void ActualizarEfectosVisuales()
    {
        float factorBrilloSimbolos = intensidadEmisionSimbolos;

        if (tiempoFlash > 0f)
        {
            tiempoFlash -= Time.deltaTime;
            float pulso = Mathf.Abs(Mathf.Sin(Time.time * 18f));
            factorBrilloSimbolos = Mathf.Lerp(intensidadEmisionSimbolos, intensidadEmisionSimbolos * 1.9f, pulso);

            if (maquina.luzMarquesina != null)
            {
                maquina.luzMarquesina.intensity = Mathf.Lerp(200f, intensidadLuzMarquesina * 2.5f, pulso);
                maquina.luzMarquesina.color = Color.Lerp(Color.yellow, new Color(1f, 0.55f, 0.1f), pulso);
            }
            if (maquina.luzPantallaSimbolos != null)
            {
                maquina.luzPantallaSimbolos.intensity = Mathf.Lerp(65f, 180f, pulso);
            }
        }
        else
        {
            if (maquina.luzMarquesina != null)
            {
                maquina.luzMarquesina.intensity = intensidadLuzMarquesina;
                maquina.luzMarquesina.color = new Color(1f, 0.78f, 0.35f);
            }
            if (maquina.luzPantallaSimbolos != null)
            {
                maquina.luzPantallaSimbolos.intensity = 65f;
            }
        }

        if (maquina.celdasGrid == null) return;
        for (int f = 0; f < 3; f++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (maquina.celdasGrid[f, c] != null)
                {
                    maquina.celdasGrid[f, c].material.SetColor("_EmissiveColor", Color.white * factorBrilloSimbolos);
                }
            }
        }
    }

    void InicializarTableroAleatorio()
    {
        var catalogo = TragaperrasConfig.CATALOGO_SIMBOLOS;
        for (int f = 0; f < 3; f++)
        {
            for (int c = 0; c < 3; c++)
            {
                TragaperrasConfig.TipoSimbolo s = catalogo[Random.Range(0, catalogo.Length)];
                estadoGrid[f, c] = s;
                AplicarSimboloACelda(f, c, s);
            }
        }
    }

    void AplicarSimboloACelda(int fila, int columna, TragaperrasConfig.TipoSimbolo simbolo)
    {
        MeshRenderer renderer = maquina.celdasGrid[fila, columna];
        if (renderer == null) return;

        Material mat = renderer.material;
        mat.SetTexture("_BaseColorMap", texturas.baseSimbolos[simbolo]);
        mat.SetTexture("_MainTex", texturas.baseSimbolos[simbolo]);
        mat.SetTexture("_EmissiveColorMap", texturas.emisionSimbolos[simbolo]);
        mat.SetColor("_EmissiveColor", Color.white * intensidadEmisionSimbolos);
    }
}