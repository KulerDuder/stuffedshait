using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class Money : MonoBehaviour
{
    public static Money Instance { get; private set; }

    [Header("Configuracion Economica")]
    public long dineroInicial = 1000000;
    public string simboloMoneda = "$";

    [Header("Estilo Visual HUD")]
    public int tamanoFuente = 52;
    public Color colorTexto = new Color(0.2f, 0.95f, 0.35f, 1f);
    public Color colorSombra = new Color(0f, 0f, 0f, 0.85f);
    public Vector2 margenSuperiorIzquierdo = new Vector2(36f, -32f);

    private long dineroActual;
    private Text textoDinero;

    public long DineroActual => dineroActual;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        dineroActual = dineroInicial;
    }

    void Start()
    {
        ConstruirHUD();
        ActualizarTexto();
    }

    void ConstruirHUD()
    {
        // Crear Canvas dedicado para el HUD economico
        GameObject canvasObj = new GameObject("HUD_Money_Canvas");
        canvasObj.transform.SetParent(this.transform);

        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // Crear objeto de texto anclado arriba a la izquierda
        GameObject textoObj = new GameObject("Texto_Dinero");
        textoObj.transform.SetParent(canvasObj.transform, false);

        RectTransform rect = textoObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0f, 1f);
        rect.anchorMax = new Vector2(0f, 1f);
        rect.pivot = new Vector2(0f, 1f);
        rect.anchoredPosition = margenSuperiorIzquierdo;
        rect.sizeDelta = new Vector2(850f, 120f);

        textoDinero = textoObj.AddComponent<Text>();
        textoDinero.font = ObtenerFuenteValida();
        textoDinero.fontSize = tamanoFuente;
        textoDinero.fontStyle = FontStyle.Bold;
        textoDinero.color = colorTexto;
        textoDinero.alignment = TextAnchor.UpperLeft;
        textoDinero.horizontalOverflow = HorizontalWrapMode.Overflow;
        textoDinero.verticalOverflow = VerticalWrapMode.Overflow;
        textoDinero.raycastTarget = false;

        // Sombra marcada para que se lea nitido sobre cualquier iluminacion HDRP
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
        if (textoDinero == null) return;
        string formateado = dineroActual.ToString("N0", CultureInfo.InvariantCulture);
        textoDinero.text = $"{simboloMoneda}{formateado}";
    }

    public void AgregarDinero(long cantidad)
    {
        if (cantidad <= 0) return;
        dineroActual += cantidad;
        ActualizarTexto();
    }

    public bool GastarDinero(long cantidad)
    {
        if (cantidad <= 0) return true;
        if (dineroActual < cantidad) return false;

        dineroActual -= cantidad;
        ActualizarTexto();
        return true;
    }

    public void EstablecerDinero(long nuevaCantidad)
    {
        dineroActual = nuevaCantidad < 0 ? 0 : nuevaCantidad;
        ActualizarTexto();
    }
}