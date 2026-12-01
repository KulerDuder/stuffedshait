using System.Collections;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class Tickets : MonoBehaviour
{
    public static Tickets Instance { get; private set; }

    [Header("Configuracion de Tickets")]
    public int ticketsIniciales = 0;
    public string etiqueta = "TICKETS: ";

    [Header("Estilo Visual HUD (Debajo de Money)")]
    public int tamanoFuente = 40;
    public Color colorTexto = new Color(1.0f, 0.78f, 0.18f, 1f);
    public Color colorSombra = new Color(0f, 0f, 0f, 0.85f);
    public Vector2 margenSuperiorIzquierdo = new Vector2(36f, -96f);

    private int ticketsActuales;
    private Text textoTickets;
    private RectTransform rectTexto;
    private Coroutine animacionPulso;

    public int TicketsActuales => ticketsActuales;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        ticketsActuales = ticketsIniciales;
    }

    void Start()
    {
        ConstruirHUD();
        ActualizarTexto();
    }

    void ConstruirHUD()
    {
        GameObject canvasObj = new GameObject("HUD_Tickets_Canvas");
        canvasObj.transform.SetParent(this.transform);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 101;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        GameObject textoObj = new GameObject("Texto_Tickets");
        textoObj.transform.SetParent(canvasObj.transform, false);

        rectTexto = textoObj.AddComponent<RectTransform>();
        rectTexto.anchorMin = new Vector2(0f, 1f);
        rectTexto.anchorMax = new Vector2(0f, 1f);
        rectTexto.pivot = new Vector2(0f, 1f);
        rectTexto.anchoredPosition = margenSuperiorIzquierdo;
        rectTexto.sizeDelta = new Vector2(850f, 100f);

        textoTickets = textoObj.AddComponent<Text>();
        textoTickets.font = ObtenerFuenteValida();
        textoTickets.fontSize = tamanoFuente;
        textoTickets.fontStyle = FontStyle.Bold;
        textoTickets.color = colorTexto;
        textoTickets.alignment = TextAnchor.UpperLeft;
        textoTickets.horizontalOverflow = HorizontalWrapMode.Overflow;
        textoTickets.verticalOverflow = VerticalWrapMode.Overflow;
        textoTickets.raycastTarget = false;

        Shadow sombra = textoObj.AddComponent<Shadow>();
        sombra.effectColor = colorSombra;
        sombra.effectDistance = new Vector2(3f, -3f);
    }

    Font ObtenerFuenteValida()
    {
        Font fuente = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (fuente == null)
        {
            fuente = Font.CreateDynamicFontFromOSFont("Arial", tamanoFuente);
        }
        return fuente;
    }

    void ActualizarTexto()
    {
        if (textoTickets == null) return;
        string formateado = ticketsActuales.ToString("N0", CultureInfo.InvariantCulture);
        textoTickets.text = $"{etiqueta}{formateado}";
    }

    public void AgregarTickets(int cantidad)
    {
        if (cantidad <= 0) return;
        ticketsActuales += cantidad;
        ActualizarTexto();

        if (rectTexto != null)
        {
            if (animacionPulso != null) StopCoroutine(animacionPulso);
            animacionPulso = StartCoroutine(AnimarPulsoHUD());
        }
    }

    public bool GastarTickets(int cantidad)
    {
        if (cantidad <= 0) return true;
        if (ticketsActuales < cantidad) return false;

        ticketsActuales -= cantidad;
        ActualizarTexto();
        return true;
    }

    IEnumerator AnimarPulsoHUD()
    {
        float duracion = 0.18f;
        float t = 0f;
        while (t < duracion)
        {
            t += Time.deltaTime;
            float factor = Mathf.Sin((t / duracion) * Mathf.PI);
            float escala = 1f + factor * 0.22f;
            rectTexto.localScale = new Vector3(escala, escala, 1f);
            yield return null;
        }
        rectTexto.localScale = Vector3.one;
    }
}