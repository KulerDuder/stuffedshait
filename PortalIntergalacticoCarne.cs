using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class PortalIntergalacticoCarne : MonoBehaviour
{
    public static PortalIntergalacticoCarne Instance { get; private set; }

    [Header("Activacion por Dinero Agotado")]
    public bool permitirTeclaPruebaF8 = true;

    [Header("Ubicacion de la Sala de Carne Viva")]
    public Vector3 centroSalaCarne = new Vector3(150f, 0f, 0f);
    public float tamanoSalaCarne = 24f;
    public float alturaSalaCarne = 9f;

    private bool tuvoDineroAlgunaVez = false;
    private bool portalAbierto = false;
    private bool jugadorEnSalaCarne = false;
    private float cooldownTeletransporte = 0f;

    private PortalCosmicoVisual portalArcade;
    private PortalCosmicoVisual portalRegreso;
    private SalaCarneVivaGenerator salaCarne;
    private Transform jugadorTransform;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void AutoInicializar()
    {
        if (FindAnyObjectByType<PortalIntergalacticoCarne>() != null) return;

        GameObject go = new GameObject("Sistema_Portal_Intergalactico_Carne");
        go.AddComponent<PortalIntergalacticoCarne>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    void Update()
    {
        if (cooldownTeletransporte > 0f)
        {
            cooldownTeletransporte -= Time.deltaTime;
        }

        if (jugadorTransform == null)
        {
            GameObject j = GameObject.Find("Jugador_FPS");
            if (j != null) jugadorTransform = j.transform;
        }

        if (permitirTeclaPruebaF8 && PulsoTeclaF8() && !portalAbierto)
        {
            AbrirPortalIntergalactico();
        }

        if (!portalAbierto)
        {
            ComprobarEstadoDinero();
        }
        else
        {
            ComprobarCrucePortal();
        }
    }

    private void ComprobarEstadoDinero()
    {
        Money gestorMoney = Money.Instance != null ? Money.Instance : FindAnyObjectByType<Money>();
        if (gestorMoney == null) return;

        long dineroActual = gestorMoney.DineroActual;

        if (dineroActual > 0)
        {
            tuvoDineroAlgunaVez = true;
            return;
        }

        if (tuvoDineroAlgunaVez && dineroActual <= 0)
        {
            AbrirPortalIntergalactico();
        }
    }

    public void AbrirPortalIntergalactico()
    {
        if (portalAbierto) return;
        portalAbierto = true;

        SalaHDRPGenerator salaArcade = FindAnyObjectByType<SalaHDRPGenerator>();
        Vector3 centroArcade = salaArcade != null ? salaArcade.transform.position : Vector3.zero;
        Vector3 posPortal = centroArcade + new Vector3(-1.6f, 1.45f, 0f);

        if (jugadorTransform != null)
        {
            Vector3 flatJugador = new Vector3(jugadorTransform.position.x, 0f, jugadorTransform.position.z);
            Vector3 flatPortal = new Vector3(posPortal.x, 0f, posPortal.z);
            if (Vector3.Distance(flatJugador, flatPortal) < 1.8f)
            {
                posPortal = centroArcade + new Vector3(-1.6f, 1.45f, 2.2f);
            }
        }

        Quaternion rotPortal = Quaternion.Euler(0f, 90f, 0f);
        if (jugadorTransform != null)
        {
            Vector3 dirAlJugador = jugadorTransform.position - posPortal;
            dirAlJugador.y = 0f;
            if (dirAlJugador.sqrMagnitude > 0.01f)
            {
                rotPortal = Quaternion.LookRotation(dirAlJugador.normalized, Vector3.up);
            }
        }

        GameObject objPortal = new GameObject("Portal_Intergalactico_Sala");
        objPortal.transform.SetParent(transform);
        objPortal.transform.position = posPortal;
        objPortal.transform.rotation = rotPortal;

        portalArcade = objPortal.AddComponent<PortalCosmicoVisual>();
        portalArcade.Inicializar(radioPortal: 1.25f, reproducirSonidoAparicion: true);
    }

    private void ComprobarCrucePortal()
    {
        if (jugadorTransform == null || cooldownTeletransporte > 0f) return;

        if (!jugadorEnSalaCarne && portalArcade != null)
        {
            float dist = Vector3.Distance(
                jugadorTransform.position + Vector3.up * 0.9f,
                portalArcade.transform.position
            );

            if (dist <= 1.25f)
            {
                EntrarASalaDeCarne();
            }
        }
        else if (jugadorEnSalaCarne && portalRegreso != null)
        {
            float distRegreso = Vector3.Distance(
                jugadorTransform.position + Vector3.up * 0.9f,
                portalRegreso.transform.position
            );

            if (distRegreso <= 1.25f)
            {
                RegresarASalaRecreativa();
            }
        }
    }

    private void EntrarASalaDeCarne()
    {
        if (salaCarne == null)
        {
            GameObject objSala = new GameObject("Camara_Carne_Viva_Latiente");
            objSala.transform.SetParent(transform);
            objSala.transform.position = centroSalaCarne;

            salaCarne = objSala.AddComponent<SalaCarneVivaGenerator>();
            salaCarne.ConstruirSalaCarne(tamanoSalaCarne, alturaSalaCarne);

            GameObject objRetorno = new GameObject("Portal_Retorno_Arcade");
            objRetorno.transform.SetParent(objSala.transform);
            objRetorno.transform.localPosition = new Vector3(0f, 1.45f, -(tamanoSalaCarne * 0.5f - 1.8f));
            objRetorno.transform.localRotation = Quaternion.identity;

            portalRegreso = objRetorno.AddComponent<PortalCosmicoVisual>();
            portalRegreso.Inicializar(radioPortal: 1.05f, reproducirSonidoAparicion: false);
        }

        Vector3 destino = centroSalaCarne + new Vector3(0f, 0.15f, -(tamanoSalaCarne * 0.5f - 4.5f));
        TeletransportarJugador(destino, Quaternion.identity);
        jugadorEnSalaCarne = true;
        cooldownTeletransporte = 1.5f;
    }

    private void RegresarASalaRecreativa()
    {
        SalaHDRPGenerator salaArcade = FindAnyObjectByType<SalaHDRPGenerator>();
        Vector3 centroArcade = salaArcade != null ? salaArcade.transform.position : Vector3.zero;
        Vector3 destino = centroArcade + new Vector3(0.5f, 0.15f, 0f);

        TeletransportarJugador(destino, Quaternion.Euler(0f, -90f, 0f));
        jugadorEnSalaCarne = false;
        cooldownTeletransporte = 1.5f;
    }

    private void TeletransportarJugador(Vector3 destino, Quaternion rotacion)
    {
        if (jugadorTransform == null) return;

        CharacterController cc = jugadorTransform.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;

        jugadorTransform.position = destino;
        jugadorTransform.rotation = rotacion;
        Physics.SyncTransforms();

        if (cc != null) cc.enabled = true;
    }

    private static bool PulsoTeclaF8()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.f8Key.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.F8);
#endif
    }
}