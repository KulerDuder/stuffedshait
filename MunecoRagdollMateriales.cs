using UnityEngine;
#if UNITY_RENDER_PIPELINE_HIGH_DEFINITION
using UnityEngine.Rendering.HighDefinition;
#endif

public static class MunecoRagdollMateriales
{
    public static void ValidarMaterialHDRP(Material mat)
    {
#if UNITY_RENDER_PIPELINE_HIGH_DEFINITION
        if (mat != null)
        {
            HDMaterial.ValidateMaterial(mat);
        }
#endif
    }

    public static Material CrearMaterialTelaSackPBR(Color colorBase)
    {
        int res = 256;
        Texture2D albedoMap = new Texture2D(res, res, TextureFormat.RGBA32, true);
        Texture2D normalMap = new Texture2D(res, res, TextureFormat.RGBA32, true, true);
        Texture2D maskMap = new Texture2D(res, res, TextureFormat.RGBA32, true, true);

        float[,] alturas = new float[res, res];

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res * 24f;
                float v = (float)y / res * 24f;

                int celdaX = Mathf.FloorToInt(u);
                int celdaY = Mathf.FloorToInt(v);
                float fx = (u - celdaX) * 2f - 1f;
                float fy = (v - celdaY) * 2f - 1f;

                bool par = ((celdaX + celdaY) % 2) == 0;
                float hiloA = par
                    ? Mathf.Cos(fx * Mathf.PI * 0.5f) * Mathf.Cos(fy * Mathf.PI * 0.35f)
                    : Mathf.Cos(fy * Mathf.PI * 0.5f) * Mathf.Cos(fx * Mathf.PI * 0.35f);

                float microFibra = Mathf.PerlinNoise(x * 0.35f, y * 0.35f) * 0.25f;
                float variacionHilo = Mathf.PerlinNoise(celdaX * 0.7f, celdaY * 0.7f) * 0.20f;

                float h = Mathf.Clamp01(hiloA * 0.75f + microFibra + variacionHilo);
                alturas[x, y] = h;

                float sombraSurco = Mathf.Lerp(0.42f, 1.12f, h);
                Color colPixel = colorBase * sombraSurco;
                colPixel.a = 1f;
                albedoMap.SetPixel(x, y, colPixel);

                float ao = Mathf.Lerp(0.25f, 1.0f, h);
                float smoothness = Mathf.Lerp(0.06f, 0.22f, h);
                maskMap.SetPixel(x, y, new Color(0f, ao, 0f, smoothness));
            }
        }

        float fuerzaBump = 5.5f;
        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                int xIzq = (x - 1 + res) % res;
                int xDer = (x + 1) % res;
                int yAba = (y - 1 + res) % res;
                int yArr = (y + 1) % res;

                float dX = (alturas[xDer, y] - alturas[xIzq, y]) * fuerzaBump;
                float dY = (alturas[x, yArr] - alturas[x, yAba]) * fuerzaBump;

                Vector3 normal = new Vector3(-dX, -dY, 1f).normalized;
                Color nCol = new Color(normal.x * 0.5f + 0.5f, normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, 1f);
                normalMap.SetPixel(x, y, nCol);
            }
        }

        albedoMap.Apply();
        normalMap.Apply();
        maskMap.Apply();

        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BaseColorMap", albedoMap);
        mat.SetTexture("_MainTex", albedoMap);

        mat.SetTexture("_NormalMap", normalMap);
        mat.SetTexture("_BumpMap", normalMap);
        mat.SetFloat("_NormalScale", 1.8f);
        mat.EnableKeyword("_NORMALMAP");
        mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");

        mat.SetTexture("_MaskMap", maskMap);
        mat.EnableKeyword("_MASKMAP");
        mat.SetFloat("_Metallic", 0f);
        mat.SetFloat("_Smoothness", 0.22f);

        mat.SetTextureScale("_BaseColorMap", new Vector2(2.2f, 2.2f));
        mat.SetTextureScale("_NormalMap", new Vector2(2.2f, 2.2f));
        mat.SetTextureScale("_MaskMap", new Vector2(2.2f, 2.2f));

        ValidarMaterialHDRP(mat);
        return mat;
    }

    public static Material CrearMaterialCosturaPBR()
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", new Color(0.95f, 0.93f, 0.88f));
        mat.SetFloat("_Smoothness", 0.15f);
        mat.SetFloat("_Metallic", 0f);
        ValidarMaterialHDRP(mat);
        return mat;
    }

    public static Material CrearMaterialBotonPBR(Color color)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.85f);
        mat.SetFloat("_Metallic", 0.05f);
        ValidarMaterialHDRP(mat);
        return mat;
    }

    public static Material CrearMaterialMetalPBR(Color color)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.78f);
        mat.SetFloat("_Metallic", 0.92f);
        ValidarMaterialHDRP(mat);
        return mat;
    }
}