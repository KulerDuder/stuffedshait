using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public static class TragaperrasOroPBR
{
    public static Material CrearMaterialOroPBR(bool pulidoEspejo)
    {
        int res = 512;
        Texture2D albedoMap = new Texture2D(res, res, TextureFormat.RGBA32, true);
        Texture2D normalMap = new Texture2D(res, res, TextureFormat.RGBA32, true, true);
        Texture2D maskMap = new Texture2D(res, res, TextureFormat.RGBA32, true, true);

        albedoMap.filterMode = FilterMode.Trilinear;
        normalMap.filterMode = FilterMode.Trilinear;
        maskMap.filterMode = FilterMode.Trilinear;
        albedoMap.anisoLevel = 8;
        normalMap.anisoLevel = 8;
        maskMap.anisoLevel = 8;

        float[,] alturas = new float[res, res];

        // Reflectancia especular fisica del oro puro (24K pulido vs 18K cepillado)
        Color oroRico = pulidoEspejo
            ? new Color(1.00f, 0.83f, 0.36f, 1f)
            : new Color(0.95f, 0.76f, 0.31f, 1f);

        Color oroSombraCalida = pulidoEspejo
            ? new Color(0.86f, 0.65f, 0.22f, 1f)
            : new Color(0.76f, 0.56f, 0.18f, 1f);

        float smoothnessBase = pulidoEspejo ? 0.92f : 0.74f;
        float fuerzaCepillado = pulidoEspejo ? 0.18f : 0.65f;

        for (int y = 0; y < res; y++)
        {
            // Lineas finas de cepillado horizontal del metal
            float lineaCepillado = Mathf.PerlinNoise(y * 0.85f, 3.7f);
            float microSurco = Mathf.PerlinNoise(y * 2.4f, 11.2f);

            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / res;
                float ny = (float)y / res;

                float granoFino = PerlinTileable(nx, ny, 24f, 4.1f);
                float ondaFundicion = PerlinTileable(nx, ny, 4f, 8.9f);
                float patinaSutil = PerlinTileable(nx, ny, 2f, 1.5f);

                float trazaHorizontal = Mathf.Lerp(lineaCepillado, microSurco, 0.4f) * fuerzaCepillado;
                float h = 0.5f
                        + (ondaFundicion - 0.5f) * 0.25f
                        + (granoFino - 0.5f) * 0.12f
                        + (trazaHorizontal - 0.3f) * 0.35f;

                alturas[x, y] = h;

                // Variacion cromatica metalica
                float mezclaTono = Mathf.Clamp01(ondaFundicion * 0.55f + patinaSutil * 0.30f + granoFino * 0.15f);
                Color colOro = Color.Lerp(oroSombraCalida, oroRico, mezclaTono);
                colOro *= Mathf.Lerp(0.96f, 1.04f, trazaHorizontal);
                colOro.a = 1f;
                albedoMap.SetPixel(x, y, colOro);

                // MaskMap HDRP: R=Metallic (1.0 puro), G=AO, B=Detail, A=Smoothness
                float ao = Mathf.Lerp(0.88f, 1.0f, mezclaTono);
                float varPulido = (granoFino - 0.5f) * 0.08f - (trazaHorizontal * 0.10f) + (ondaFundicion - 0.5f) * 0.06f;
                float smoothness = Mathf.Clamp(smoothnessBase + varPulido, 0.55f, 0.97f);

                maskMap.SetPixel(x, y, new Color(1.0f, ao, 0f, smoothness));
            }
        }

        float fuerzaBump = pulidoEspejo ? 1.1f : 2.4f;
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
                normalMap.SetPixel(x, y, new Color(
                    normal.x * 0.5f + 0.5f,
                    normal.y * 0.5f + 0.5f,
                    normal.z * 0.5f + 0.5f,
                    1f
                ));
            }
        }

        albedoMap.Apply();
        normalMap.Apply();
        maskMap.Apply();

        Shader hdrpLit = Shader.Find("HDRP/Lit");
        if (hdrpLit == null) hdrpLit = Shader.Find("Standard");

        Material mat = new Material(hdrpLit);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BaseColorMap", albedoMap);
        mat.SetTexture("_MainTex", albedoMap);

        mat.SetTexture("_NormalMap", normalMap);
        mat.SetTexture("_BumpMap", normalMap);
        mat.SetFloat("_NormalScale", pulidoEspejo ? 0.65f : 1.05f);
        mat.EnableKeyword("_NORMALMAP");
        mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");

        mat.SetTexture("_MaskMap", maskMap);
        mat.EnableKeyword("_MASKMAP");
        mat.SetFloat("_Metallic", 1.0f);
        mat.SetFloat("_Smoothness", smoothnessBase);

        Vector2 tiling = new Vector2(2f, 2f);
        mat.SetTextureScale("_BaseColorMap", tiling);
        mat.SetTextureScale("_NormalMap", tiling);
        mat.SetTextureScale("_MaskMap", tiling);

        HDMaterial.ValidateMaterial(mat);
        return mat;
    }

    static float PerlinTileable(float u, float v, float frecuencia, float semilla)
    {
        float x = u * frecuencia;
        float y = v * frecuencia;

        float n00 = Mathf.PerlinNoise(x + semilla, y + semilla);
        float n10 = Mathf.PerlinNoise(x - frecuencia + semilla, y + semilla);
        float n01 = Mathf.PerlinNoise(x + semilla, y - frecuencia + semilla);
        float n11 = Mathf.PerlinNoise(x - frecuencia + semilla, y - frecuencia + semilla);

        float nx0 = Mathf.Lerp(n00, n10, u);
        float nx1 = Mathf.Lerp(n01, n11, u);
        return Mathf.Lerp(nx0, nx1, v);
    }
}