using UnityEngine;

public class SalaHDRPGenerator : MonoBehaviour
{
    [Header("Dimensiones de la sala")]
    public float ancho = 12f;
    public float largo = 12f;
    public float alto = 4f;
    public float grosorPared = 0.5f;

    [Header("Suelo Checkers PBR")]
    [Tooltip("Tamano en metros de cada baldosa blanca o negra")]
    public float tamanoBaldosa = 0.65f;
    [Range(0.2f, 1.0f)] public float brilloBaldosa = 0.84f;

    [Header("Paredes de Marmol PBR")]
    [Tooltip("Tamano en metros de cada modulo de placas de marmol")]
    public float tamanoModuloMarmol = 2.4f;
    [Range(0.3f, 0.98f)] public float brilloMarmol = 0.88f;

    [Header("Carteles Neon Voxel en Paredes")]
    public float tamanoVoxelNeon = 0.042f;
    public float intensidadEmisionNeon = 18f;
    public float intensidadLuzGlowNeon = 420f;

    [Header("Iluminacion HDRP Equilibrada")]
    public float intensidadLuz = 1400f;
    public Color colorLuz = new Color(1f, 0.94f, 0.86f);
    [SerializeField] private float exposicionFijaInterior = 7.4f;

    void Awake()
    {
        exposicionFijaInterior = 7.4f;
    }

    void Start()
    {
        SalaHDRPIluminacion.ApagarLucesDireccionalesExternas();
        GenerarSala();
        SalaHDRPIluminacion.ConfigurarIluminacion(
            this.transform, alto, intensidadLuz, colorLuz, exposicionFijaInterior);
    }

    void GenerarSala()
    {
        GameObject contenedorSala = new GameObject("Sala_Procedural");
        contenedorSala.transform.SetParent(this.transform);

        float anchoTotalSuelo = ancho + grosorPared * 2f;
        float largoTotalSuelo = largo + grosorPared * 2f;

        Material matSuelo = SalaHDRPSueloPBR.CrearMaterialSueloCheckersPBR(
            anchoTotalSuelo, largoTotalSuelo, tamanoBaldosa, brilloBaldosa);

        Material matMarmolBase = SalaHDRPMarmolPBR.CrearMaterialMarmolPBR(brilloMarmol);
        Material matParedNorteSur = SalaHDRPMarmolPBR.ClonarMaterialMarmolConTiling(
            matMarmolBase, anchoTotalSuelo, alto, tamanoModuloMarmol);
        Material matParedEsteOeste = SalaHDRPMarmolPBR.ClonarMaterialMarmolConTiling(
            matMarmolBase, largo, alto, tamanoModuloMarmol);

        Material matTecho = SalaHDRPConfig.CrearMaterialHDRP(new Color(0.28f, 0.28f, 0.31f), 0.1f, 0.0f);
        Material matColumna = SalaHDRPConfig.CrearMaterialHDRP(new Color(0.15f, 0.15f, 0.18f), 0.4f, 0.6f);

        // Suelo y Techo
        SalaHDRPConfig.CrearBloque("Suelo", new Vector3(0f, -grosorPared * 0.5f, 0f),
            new Vector3(anchoTotalSuelo, grosorPared, largoTotalSuelo),
            matSuelo, contenedorSala.transform);

        SalaHDRPConfig.CrearBloque("Techo", new Vector3(0f, alto + grosorPared * 0.5f, 0f),
            new Vector3(ancho + grosorPared * 2f, grosorPared, largo + grosorPared * 2f),
            matTecho, contenedorSala.transform);

        // Paredes Norte, Sur, Este y Oeste en Marmol PBR
        SalaHDRPConfig.CrearBloque("Pared_Norte", new Vector3(0f, alto * 0.5f, (largo + grosorPared) * 0.5f),
            new Vector3(anchoTotalSuelo, alto, grosorPared),
            matParedNorteSur, contenedorSala.transform);

        SalaHDRPConfig.CrearBloque("Pared_Sur", new Vector3(0f, alto * 0.5f, -(largo + grosorPared) * 0.5f),
            new Vector3(anchoTotalSuelo, alto, grosorPared),
            matParedNorteSur, contenedorSala.transform);

        SalaHDRPConfig.CrearBloque("Pared_Este", new Vector3((ancho + grosorPared) * 0.5f, alto * 0.5f, 0f),
            new Vector3(grosorPared, alto, largo),
            matParedEsteOeste, contenedorSala.transform);

        SalaHDRPConfig.CrearBloque("Pared_Oeste", new Vector3(-(ancho + grosorPared) * 0.5f, alto * 0.5f, 0f),
            new Vector3(grosorPared, alto, largo),
            matParedEsteOeste, contenedorSala.transform);

        // Columnas en las 4 esquinas
        float posX = (ancho * 0.5f) - 0.35f;
        float posZ = (largo * 0.5f) - 0.35f;
        Vector3 tamColumna = new Vector3(0.7f, alto, 0.7f);

        SalaHDRPConfig.CrearBloque("Columna_NE", new Vector3(posX, alto * 0.5f, posZ), tamColumna, matColumna, contenedorSala.transform);
        SalaHDRPConfig.CrearBloque("Columna_NO", new Vector3(-posX, alto * 0.5f, posZ), tamColumna, matColumna, contenedorSala.transform);
        SalaHDRPConfig.CrearBloque("Columna_SE", new Vector3(posX, alto * 0.5f, -posZ), tamColumna, matColumna, contenedorSala.transform);
        SalaHDRPConfig.CrearBloque("Columna_SO", new Vector3(-posX, alto * 0.5f, -posZ), tamColumna, matColumna, contenedorSala.transform);

        // Caracteres chinos de voxeles neon
        SalaHDRPNeonVoxel.GenerarCartelesNeonChinosVoxel(
            contenedorSala.transform, ancho, largo, alto,
            tamanoVoxelNeon, intensidadEmisionNeon, intensidadLuzGlowNeon);
    }
}