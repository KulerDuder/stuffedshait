using System.Collections;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class MaquinaGarras : MonoBehaviour
{
    [Header("Ubicacion en la pared")]
    public MaquinaGarrasConfig.ParedDestino paredObjetivo = MaquinaGarrasConfig.ParedDestino.ParedEste_MasX;
    [Tooltip("Desplazamiento lateral a lo largo de la pared elegida (0 = centrada en la pared)")]
    public float desplazamientoLateralEnPared = 0f;

    [Header("Parametros de Juego (En Tickets)")]
    [SerializeField] private int costeTickets = 1;
    public float distanciaInteraccion = 4.2f;

    [Header("Fisicas de la Garra")]
    public float velocidadCarro = 1.40f;
    public float fuerzaCierreDedos = 85f;

    private MaquinaGarrasConstructor.ReferenciasCabina cabina;
    private Transform jugadorTransform;
    private JugadorFPSProcedural scriptJugador;
    private AudioClip sonidoMunecoConseguido;

    private SpringJoint agarreAsistidoJoint;
    private bool jugadorControlando = false;
    private bool secuenciaAutoEnCurso = false;
    private float largoCableObjetivo = 0.25f;
    private float tiempoDesbloqueoSensor = 0f;

    void Awake()
    {
        costeTickets = 1;

        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        transform.localScale = Vector3.one;

        if (FindAnyObjectByType<AlbumMunecos>() == null)
        {
            gameObject.AddComponent<AlbumMunecos>();
        }
    }

    void Start()
    {
        sonidoMunecoConseguido = MaquinaGarrasAudio.GenerarSonidoCapturaMuneco();
        cabina = MaquinaGarrasConstructor.ConstruirMaquinaModular(this.transform, costeTickets, largoCableInicial: largoCableObjetivo);

        SensorDesnivelPremio sensor = cabina.raizMaquina.GetComponentInChildren<SensorDesnivelPremio>();
        if (sensor != null) sensor.maquinaPadre = this;

        MaquinaGarrasAlineacion.ColocarEspaldaContraPared(cabina.raizMaquina, paredObjetivo, desplazamientoLateralEnPared);
        MaquinaGarrasPeluches.GenerarTodosAmontonados(cabina.raizMaquina);

        tiempoDesbloqueoSensor = Time.time + 0.8f;
        StartCoroutine(MaquinaGarrasAlineacion.ReajustarTrasCargaSala(cabina.raizMaquina, paredObjetivo, desplazamientoLateralEnPared));
    }

    void Update()
    {
        if (jugadorTransform == null)
        {
            GameObject j = GameObject.Find("Jugador_FPS");
            if (j != null) jugadorTransform = j.transform;
            scriptJugador = FindAnyObjectByType<JugadorFPSProcedural>();
        }

        if (AlbumMunecos.Instance != null && AlbumMunecos.Instance.AlbumAbierto) return;

        if (!jugadorControlando)
            ComprobarEntradaAMaquina();
        else
            GestionarControlGarra();
    }

    void ComprobarEntradaAMaquina()
    {
        if (jugadorTransform == null || cabina.raizMaquina == null) return;

        float dist = Vector3.Distance(
            new Vector3(jugadorTransform.position.x, 0f, jugadorTransform.position.z),
            new Vector3(cabina.raizMaquina.position.x, 0f, cabina.raizMaquina.position.z)
        );

        if (dist <= distanciaInteraccion && PulsoTeclaE())
        {
            if (Tickets.Instance == null || !Tickets.Instance.GastarTickets(costeTickets))
            {
                if (cabina.textoDisplay != null)
                {
                    string etiquetaTickets = costeTickets == 1 ? "1 TICKET" : $"{costeTickets} TICKETS";
                    cabina.textoDisplay.text = $"NECESITAS {etiquetaTickets}";
                    cabina.textoDisplay.color = Color.red;
                }
                return;
            }
            ActivarModoControl(true);
        }
    }

    void ActivarModoControl(bool activar)
    {
        jugadorControlando = activar;
        if (scriptJugador != null) scriptJugador.enabled = !activar;

        if (cabina.textoDisplay != null)
        {
            string etiquetaTickets = costeTickets == 1 ? "1 TICKET" : $"{costeTickets} TICKETS";
            cabina.textoDisplay.text = activar
                ? "WASD: MOVER | ESPACIO: BAJAR GARRA"
                : $"PULSA [E] ({etiquetaTickets})";
            cabina.textoDisplay.color = activar ? new Color(0.3f, 1f, 0.5f) : new Color(1f, 0.88f, 0.35f);
        }
    }

    void GestionarControlGarra()
    {
        if (PulsoTeclaEscape() && !secuenciaAutoEnCurso)
        {
            ActivarModoControl(false);
            return;
        }

        if (secuenciaAutoEnCurso) return;

        Vector2 input = LeerInputWASD();
        Vector3 posLocal = cabina.carroSuperior.localPosition;

        posLocal.x = Mathf.Clamp(posLocal.x + input.x * velocidadCarro * Time.deltaTime, MaquinaGarrasConfig.LIMITE_X.x, MaquinaGarrasConfig.LIMITE_X.y);
        posLocal.z = Mathf.Clamp(posLocal.z + input.y * velocidadCarro * Time.deltaTime, MaquinaGarrasConfig.LIMITE_Z.x, MaquinaGarrasConfig.LIMITE_Z.y);
        cabina.carroSuperior.localPosition = posLocal;

        if (cabina.joystickPalanca != null)
        {
            cabina.joystickPalanca.localRotation = Quaternion.Euler(input.y * 22f, 0f, -input.x * 22f);
        }

        if (PulsoSoltarGarra())
        {
            StartCoroutine(SecuenciaCompletaGarra());
        }
    }

    IEnumerator SecuenciaCompletaGarra()
    {
        secuenciaAutoEnCurso = true;
        SoltarAgarreAsistido();
        if (cabina.textoDisplay != null) cabina.textoDisplay.text = "BAJANDO GARRA...";

        ConfigurarDedos(abrir: true, fuerza: 120f);
        yield return new WaitForSeconds(0.35f);

        float xDivision = -(MaquinaGarrasConfig.ANCHO_AREA_MUNECOS + MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL) * 0.5f + MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL;
        float profundidadBajada = cabina.carroSuperior.localPosition.x >= (xDivision - 0.12f) ? 0.96f : 1.33f;
        yield return StartCoroutine(MoverLongitudCable(profundidadBajada, 0.78f));
        yield return new WaitForSeconds(0.22f);

        if (cabina.textoDisplay != null) cabina.textoDisplay.text = "AGARRANDO...";
        ConfigurarDedos(abrir: false, fuerza: fuerzaCierreDedos);
        yield return new WaitForSeconds(0.55f);

        IntentarActivarAgarreAsistido();

        if (cabina.textoDisplay != null) cabina.textoDisplay.text = "SUBIENDO...";
        yield return StartCoroutine(MoverLongitudCable(0.22f, 0.68f));
        yield return new WaitForSeconds(0.2f);

        if (cabina.textoDisplay != null) cabina.textoDisplay.text = "LLEVANDO AL DESNIVEL...";
        Vector3 destinoCarro = new Vector3(MaquinaGarrasConfig.POS_ENTREGA_DESNIVEL.x, cabina.carroSuperior.localPosition.y, MaquinaGarrasConfig.POS_ENTREGA_DESNIVEL.y);
        float tiempoTraslado = 0f;
        while (Vector3.Distance(cabina.carroSuperior.localPosition, destinoCarro) > 0.02f && tiempoTraslado < 4.5f)
        {
            tiempoTraslado += Time.deltaTime;
            cabina.carroSuperior.localPosition = Vector3.MoveTowards(cabina.carroSuperior.localPosition, destinoCarro, velocidadCarro * 0.9f * Time.deltaTime);
            yield return null;
        }

        yield return new WaitForSeconds(0.25f);

        if (cabina.textoDisplay != null) cabina.textoDisplay.text = "SOLTANDO...";
        SoltarAgarreAsistido();
        ConfigurarDedos(abrir: true, fuerza: 120f);
        yield return new WaitForSeconds(0.95f);

        ConfigurarDedos(abrir: false, fuerza: 15f);
        Vector3 centroCarro = new Vector3(0.42f, cabina.carroSuperior.localPosition.y, 0f);
        float tiempoRetorno = 0f;
        while (Vector3.Distance(cabina.carroSuperior.localPosition, centroCarro) > 0.02f && tiempoRetorno < 4.5f)
        {
            tiempoRetorno += Time.deltaTime;
            cabina.carroSuperior.localPosition = Vector3.MoveTowards(cabina.carroSuperior.localPosition, centroCarro, velocidadCarro * Time.deltaTime);
            yield return null;
        }

        secuenciaAutoEnCurso = false;
        ActivarModoControl(false);
    }

    void IntentarActivarAgarreAsistido()
    {
        if (cabina.rbCabezalGarra == null) return;

        Vector3 centroPinza = cabina.rbCabezalGarra.transform.position - cabina.rbCabezalGarra.transform.up * 0.24f;
        Collider[] cercanos = Physics.OverlapSphere(centroPinza, 0.23f);

        MunecoRagdollSack mejorMuneco = null;
        float menorDist = float.MaxValue;

        foreach (Collider col in cercanos)
        {
            MunecoRagdollSack muneco = col.GetComponentInParent<MunecoRagdollSack>();
            if (muneco == null || muneco.Capturado || muneco.TorsoRb == null) continue;

            float d = Vector3.Distance(centroPinza, muneco.TorsoRb.worldCenterOfMass);
            if (d < menorDist)
            {
                menorDist = d;
                mejorMuneco = muneco;
            }
        }

        if (mejorMuneco != null)
        {
            agarreAsistidoJoint = cabina.rbCabezalGarra.gameObject.AddComponent<SpringJoint>();
            agarreAsistidoJoint.connectedBody = mejorMuneco.TorsoRb;
            agarreAsistidoJoint.autoConfigureConnectedAnchor = false;
            agarreAsistidoJoint.anchor = new Vector3(0f, -0.22f, 0f);
            agarreAsistidoJoint.connectedAnchor = Vector3.zero;
            agarreAsistidoJoint.spring = 650f;
            agarreAsistidoJoint.damper = 35f;
            agarreAsistidoJoint.minDistance = 0f;
            agarreAsistidoJoint.maxDistance = 0.03f;
            agarreAsistidoJoint.breakForce = 85f;
        }
    }

    void SoltarAgarreAsistido()
    {
        if (agarreAsistidoJoint != null)
        {
            Destroy(agarreAsistidoJoint);
            agarreAsistidoJoint = null;
        }
    }

    IEnumerator MoverLongitudCable(float objetivo, float velocidad)
    {
        float tiempoMax = 3.0f;
        float t = 0f;
        while (!Mathf.Approximately(largoCableObjetivo, objetivo) && t < tiempoMax)
        {
            t += Time.deltaTime;
            largoCableObjetivo = Mathf.MoveTowards(largoCableObjetivo, objetivo, velocidad * Time.deltaTime);
            if (cabina.cableJoint != null)
            {
                SoftJointLimit limit = cabina.cableJoint.linearLimit;
                limit.limit = largoCableObjetivo;
                cabina.cableJoint.linearLimit = limit;
            }
            if (cabina.rbCabezalGarra != null) cabina.rbCabezalGarra.WakeUp();
            yield return null;
        }
    }

    void ConfigurarDedos(bool abrir, float fuerza)
    {
        if (cabina.rbCabezalGarra != null) cabina.rbCabezalGarra.WakeUp();

        foreach (HingeJoint dedo in cabina.dedosJoints)
        {
            if (dedo == null) continue;
            JointMotor motor = dedo.motor;
            motor.force = fuerza;
            motor.targetVelocity = abrir ? 240f : -210f;
            dedo.motor = motor;
            dedo.useMotor = true;

            Rigidbody rbDedo = dedo.GetComponent<Rigidbody>();
            if (rbDedo != null) rbDedo.WakeUp();
        }
    }

    public void ProcesarMunecoCaidoEnDesnivel(MunecoRagdollSack muneco)
    {
        if (Time.time < tiempoDesbloqueoSensor) return;
        if (muneco == null || muneco.Capturado) return;
        muneco.MarcarCapturado();

        StartCoroutine(MaquinaGarrasPeluches.RutinaSalidaYAbsorcion(
            muneco,
            cabina.raizMaquina,
            cabina.puntoSalidaPremio,
            jugadorTransform,
            cabina.audioSource,
            sonidoMunecoConseguido));
    }

    Vector2 LeerInputWASD()
    {
        Vector2 move = Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) move.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) move.y -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) move.x += 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) move.x -= 1f;
        }
#else
        move.x = Input.GetAxisRaw("Horizontal");
        move.y = Input.GetAxisRaw("Vertical");
#endif
        return Vector2.ClampMagnitude(move, 1f);
    }

    bool PulsoTeclaE()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.E);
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

    bool PulsoSoltarGarra()
    {
#if ENABLE_INPUT_SYSTEM
        bool espacio = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool clic = Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
        return espacio || clic;
#else
        return Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0);
#endif
    }
}