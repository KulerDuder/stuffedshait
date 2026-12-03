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
    private TragaperrasAudio.BancoSonidos sonidos;
    private TragaperrasConstructor.ReferenciasMaquina maquina;
    private TragaperrasConfig.TipoSimbolo[,] estadoGrid = new TragaperrasConfig.TipoSimbolo[3, 3];

    private Vector3[,] escalasBaseCeldas = new Vector3[3, 3];
    private float[,] pulsoEscalaCeldas = new float[3, 3];
    private bool[,] celdaGanadora = new bool[3, 3];

    private Transform jugadorTransform;
    private bool girando = false;
    private float tiempoFlash = 0f;
    private float intensidadShake = 0f;

    void Awake()
    {
        costeGiroActual = 5;
    }

    void Start()
    {
        texturas = TragaperrasTexturas.GenerarTodas();
        sonidos = TragaperrasAudio.GenerarTodos();

        maquina = TragaperrasConstructor.ConstruirMaquina(
            this.transform, posicionEnSala, rotacionEuler,
            costeGiroActual, intensidadLuzMarquesina, intensidadEmisionSimbolos);

        for (int f = 0; f < 3; f++)
        {
            for (int c = 0; c < 3; c++)
            {
                if (maquina.celdasGrid[f, c] != null)
                {
                    escalasBaseCeldas[f, c] = maquina.celdasGrid[f, c].transform.localScale;
                }
            }
        }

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
            ReproducirSFX(sonidos.sinFondos, 0.85f, 1.0f);
            intensidadShake = 0.012f;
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
        tiempoFlash = 0f;
        LimpiarCeldasGanadoras();

        ReproducirSFX(sonidos.palancaTiro, 0.90f, Random.Range(0.96f, 1.04f));
        intensidadShake = 0.014f;

        if (maquina.textoEstadoPantalla != null)
        {
            maquina.textoEstadoPantalla.text = "GIRANDO...";
            maquina.textoEstadoPantalla.color = new Color(1f, 0.85f, 0.25f);
        }

        float duracionPalanca = 0.18f;
        float t = 0f;
        while (t < duracionPalanca)
        {
            t += Time.deltaTime;
            float angulo = Mathf.Lerp(0f, 58f, t / duracionPalanca);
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

        float[] tiemposParada = new float[] { 0.78f, 1.25f, 1.75f };
        bool[] columnaDetenida = new bool[] { false, false, false };
        float cronometro = 0f;
        float timerCambio = 0f;

        while (!columnaDetenida[2])
        {
            cronometro += Time.deltaTime;
            timerCambio += Time.deltaTime;

            if (timerCambio >= 0.055f)
            {
                timerCambio = 0f;
                float pitchTick = Mathf.Lerp(0.92f, 1.28f, cronometro / tiemposParada[2]);
                ReproducirSFX(sonidos.tickRodillo, 0.45f, pitchTick);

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

                    // Golpe tactil y sonoro ascendente por columna
                    float pitchParada = 0.92f + (c * 0.14f);
                    ReproducirSFX(sonidos.paradaRodillo, 0.95f, pitchParada);
                    intensidadShake = 0.016f + (c * 0.004f);

                    for (int f = 0; f < 3; f++)
                    {
                        estadoGrid[f, c] = resultadoFinal[f, c];
                        AplicarSimboloACelda(f, c, resultadoFinal[f, c]);
                        pulsoEscalaCeldas[f, c] = 1.0f;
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
        float duracion = 0.30f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float angulo = Mathf.Lerp(58f, 0f, t / duracion);
            if (maquina.pivotePalanca != null) maquina.pivotePalanca.localRotation = Quaternion.Euler(angulo, 0f, 0f);
            yield return null;
        }
        if (maquina.pivotePalanca != null) maquina.pivotePalanca.localRotation = Quaternion.identity;
    }

    void EvaluarPremios()
    {
        int lineasGanadoras = 0;
        LimpiarCeldasGanadoras();

        // Filas horizontales
        for (int f = 0; f < 3; f++)
        {
            if (estadoGrid[f, 0] == estadoGrid[f, 1] && estadoGrid[f, 1] == estadoGrid[f, 2])
            {
                lineasGanadoras++;
                celdaGanadora[f, 0] = true;
                celdaGanadora[f, 1] = true;
                celdaGanadora[f, 2] = true;
            }
        }

        // Diagonal principal
        if (estadoGrid[0, 0] == estadoGrid[1, 1] && estadoGrid[1, 1] == estadoGrid[2, 2])
        {
            lineasGanadoras++;
            celdaGanadora[0, 0] = true;
            celdaGanadora[1, 1] = true;
            celdaGanadora[2, 2] = true;
        }

        // Diagonal secundaria
        if (estadoGrid[0, 2] == estadoGrid[1, 1] && estadoGrid[1, 1] == estadoGrid[2, 0])
        {
            lineasGanadoras++;
            celdaGanadora[0, 2] = true;
            celdaGanadora[1, 1] = true;
            celdaGanadora[2, 0] = true;
        }

        if (lineasGanadoras > 0)
        {
            int totalTicketsGanados = lineasGanadoras * ticketsPorLinea;
            tiempoFlash = 2.4f;
            intensidadShake = 0.032f;

            float pitchVictoria = 1.0f + (lineasGanadoras - 1) * 0.12f;
            ReproducirSFX(sonidos.victoria, 0.95f, pitchVictoria);

            // Chispas doradas en todas las celdas ganadoras
            for (int f = 0; f < 3; f++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (celdaGanadora[f, c] && maquina.celdasGrid[f, c] != null)
                    {
                        pulsoEscalaCeldas[f, c] = 1.4f;
                        TragaperrasPremios.GenerarRafagaChispas(
                            this,
                            maquina.celdasGrid[f, c].transform.position + maquina.raiz.forward * 0.04f,
                            maquina.raiz.forward,
                            10);
                    }
                }
            }

            if (maquina.textoEstadoPantalla != null)
            {
                maquina.textoEstadoPantalla.text = $"+{totalTicketsGanados} TICKETS!";
                maquina.textoEstadoPantalla.color = new Color(1.0f, 0.85f, 0.2f);
            }

            StartCoroutine(TragaperrasPremios.ExpulsarTicketsHaciaJugador(
                this, totalTicketsGanados, texturas.ticket,
                maquina.puntoSalidaTickets, this.transform, jugadorTransform,
                maquina.audioSource, sonidos.recogerTicket));
        }
        else
        {
            ReproducirSFX(sonidos.derrota, 0.70f, Random.Range(0.95f, 1.05f));
            if (maquina.textoEstadoPantalla != null)
            {
                maquina.textoEstadoPantalla.text = $"PULSA [E] (${costeGiroActual})";
                maquina.textoEstadoPantalla.color = new Color(0.9f, 0.9f, 0.85f);
            }
        }
    }

    void ActualizarEfectosVisuales()
    {
        // Vibracion tactil amortiguada de la cabina
        if (maquina.raiz != null)
        {
            if (intensidadShake > 0.0002f)
            {
                Vector3 offsetShake = new Vector3(
                    Random.Range(-intensidadShake, intensidadShake),
                    Random.Range(-intensidadShake * 0.5f, intensidadShake * 0.5f),
                    Random.Range(-intensidadShake, intensidadShake)
                );
                maquina.raiz.position = posicionEnSala + offsetShake;
                intensidadShake = Mathf.Lerp(intensidadShake, 0f, Time.deltaTime * 18f);
            }
            else
            {
                maquina.raiz.position = posicionEnSala;
                intensidadShake = 0f;
            }
        }

        bool enCelebracion = tiempoFlash > 0f;
        float pulsoCelebracion = 0f;

        if (enCelebracion)
        {
            tiempoFlash -= Time.deltaTime;
            pulsoCelebracion = Mathf.Abs(Mathf.Sin(Time.time * 20f));

            if (maquina.luzMarquesina != null)
            {
                maquina.luzMarquesina.intensity = Mathf.Lerp(240f, intensidadLuzMarquesina * 2.8f, pulsoCelebracion);
                maquina.luzMarquesina.color = Color.Lerp(Color.yellow, new Color(1f, 0.50f, 0.08f), pulsoCelebracion);
            }
            if (maquina.luzPantallaSimbolos != null)
            {
                maquina.luzPantallaSimbolos.intensity = Mathf.Lerp(80f, 220f, pulsoCelebracion);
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
                MeshRenderer mr = maquina.celdasGrid[f, c];
                if (mr == null) continue;

                // Rebote de escala al frenar o ganar
                if (pulsoEscalaCeldas[f, c] > 0.001f)
                {
                    pulsoEscalaCeldas[f, c] = Mathf.MoveTowards(pulsoEscalaCeldas[f, c], 0f, Time.deltaTime * 4.5f);
                }

                float extraEscala = Mathf.Sin(Mathf.Clamp01(pulsoEscalaCeldas[f, c]) * Mathf.PI) * 0.16f;
                if (enCelebracion && celdaGanadora[f, c])
                {
                    extraEscala += pulsoCelebracion * 0.10f;
                }

                mr.transform.localScale = escalasBaseCeldas[f, c] * (1f + extraEscala);

                // Brillo diferencial: resalta simbolos ganadores y atenua los demas durante la celebracion
                float brilloCelda = intensidadEmisionSimbolos;
                if (enCelebracion)
                {
                    brilloCelda = celdaGanadora[f, c]
                        ? Mathf.Lerp(intensidadEmisionSimbolos * 1.2f, intensidadEmisionSimbolos * 2.4f, pulsoCelebracion)
                        : intensidadEmisionSimbolos * 0.35f;
                }

                mr.material.SetColor("_EmissiveColor", Color.white * brilloCelda);
            }
        }
    }

    void LimpiarCeldasGanadoras()
    {
        for (int f = 0; f < 3; f++)
            for (int c = 0; c < 3; c++)
                celdaGanadora[f, c] = false;
    }

    void ReproducirSFX(AudioClip clip, float volumen, float pitch)
    {
        if (maquina.audioSource == null || clip == null) return;
        maquina.audioSource.pitch = pitch;
        maquina.audioSource.PlayOneShot(clip, volumen);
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