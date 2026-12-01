using UnityEngine;

public static class SalaHDRPConfig
{
    public static GameObject CrearBloque(string nombre, Vector3 posicion, Vector3 escala, Material mat, Transform padre)
    {
        GameObject bloque = GameObject.CreatePrimitive(PrimitiveType.Cube);
        bloque.name = nombre;
        bloque.transform.SetParent(padre);
        bloque.transform.localPosition = posicion;
        bloque.transform.localScale = escala;

        MeshRenderer renderer = bloque.GetComponent<MeshRenderer>();
        renderer.sharedMaterial = mat;
        return bloque;
    }

    public static Material CrearMaterialHDRP(Color colorBase, float suavidad, float metalico)
    {
        Shader hdrpLit = Shader.Find("HDRP/Lit");
        if (hdrpLit == null) hdrpLit = Shader.Find("Standard");

        Material mat = new Material(hdrpLit);
        mat.SetColor("_BaseColor", colorBase);
        mat.SetFloat("_Smoothness", suavidad);
        mat.SetFloat("_Metallic", metalico);
        return mat;
    }
}