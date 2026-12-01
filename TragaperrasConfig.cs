using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class TragaperrasConfig
{
    public enum TipoSimbolo
    {
        Tirita,
        Corazon,
        Estrella,
        Trebol,
        Campana,
        Calavera
    }

    public static readonly TipoSimbolo[] CATALOGO_SIMBOLOS = new TipoSimbolo[]
    {
        TipoSimbolo.Tirita,
        TipoSimbolo.Corazon,
        TipoSimbolo.Estrella,
        TipoSimbolo.Trebol,
        TipoSimbolo.Campana,
        TipoSimbolo.Calavera
    };

    public static GameObject CrearPieza(string nombre, Vector3 posLocal, Vector3 escala, Material mat, Transform padre)
    {
        GameObject pieza = GameObject.CreatePrimitive(PrimitiveType.Cube);
        pieza.name = nombre;
        pieza.transform.SetParent(padre);
        pieza.transform.localPosition = posLocal;
        pieza.transform.localScale = escala;
        pieza.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return pieza;
    }

    public static Material CrearMaterialHDRP(Color color, float suavidad, float metalico)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", suavidad);
        mat.SetFloat("_Metallic", metalico);
        return mat;
    }

    public static Material CrearMaterialCeldaHDRP(float intensidadEmision)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetFloat("_Smoothness", 0.35f);
        mat.SetFloat("_Metallic", 0.0f);
        mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
        mat.SetColor("_EmissiveColor", Color.white * intensidadEmision);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        HDMaterial.ValidateMaterial(mat);
        return mat;
    }
}