using UnityEngine;

public static class SalaHDRPMarmolPBR
{
    public static Material CrearMaterialMarmolPBR(float brilloMarmol = 0.88f)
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

        // Paleta mineral clasica tipo Marmol Crema Marfil / Botticino
        Color baseCalcitaCrema = new Color(0.92f, 0.86f, 0.75f, 1f);
        Color nubeMielSuave = new Color(0.83f, 0.74f, 0.60f, 1f);
        Color vetaSienaCalida = new Color(0.54f, 0.42f, 0.28f, 1f);
        Color vetaDoradaOcre = new Color(0.72f, 0.56f, 0.34f, 1f);
        Color colorJunta = new Color(0.46f, 0.39f, 0.30f, 1f);

        float anchoJunta = 0.008f;
        float biselPlaca = 0.024f;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float nx = (float)x / res;
                float ny = (float)y / res;

                // Placas arquitectonicas de marmol (2x2 por bloque UV)
                float uPlaca = nx * 2f;
                float vPlaca = ny * 2f;
                int idxX = Mathf.FloorToInt(uPlaca);
                int idxY = Mathf.FloorToInt(vPlaca);
                float fx = uPlaca - idxX;
                float fy = vPlaca - idxY;

                float distBordeX = Mathf.Min(fx, 1f - fx);
                float distBordeY = Mathf.Min(fy, 1f - fy);
                float distBorde = Mathf.Min(distBordeX, distBordeY);

                float factorJunta = Mathf.InverseLerp(anchoJunta * 0.5f, anchoJunta * 1.5f, distBorde);
                float factorBisel = Mathf.Clamp01((distBorde - anchoJunta) / biselPlaca);

                // Turbulencia FBM periodica para vetas organicas continuas entre placas
                float sx = Mathf.Cos(nx * Mathf.PI * 2f) * 1.4f + 3.1f;
                float sy = Mathf.Sin(nx * Mathf.PI * 2f) * 1.4f + 7.4f;
                float sz = Mathf.Cos(ny * Mathf.PI * 2f) * 1.4f + 5.2f;
                float sw = Mathf.Sin(ny * Mathf.PI * 2f) * 1.4f + 1.9f;

                float turb1 = PerlinTileable(nx, ny, 2f, 1.3f) * 0.55f
                            + PerlinTileable(nx, ny, 4f, 4.7f) * 0.28f
                            + PerlinTileable(nx, ny, 8f, 9.1f) * 0.12f
                            + PerlinTileable(nx, ny, 16f, 15.6f) * 0.05f;

                float turb2 = PerlinTileable(nx, ny, 3f, 8.2f) * 0.65f
                            + PerlinTileable(nx, ny, 9f, 2.4f) * 0.35f;

                // Desplazamiento de dominio (domain warping) para vetas naturales
                float campoPrincipal = (nx * 1.35f + ny * 0.85f) + (turb1 - 0.5f) * 1.65f + (sx - sw) * 0.03f;
                float ondaVeta = Mathf.Abs(Mathf.Sin(campoPrincipal * Mathf.PI * 2.2f));
                float vetaGruesa = Mathf.Pow(1f - Mathf.Clamp01(ondaVeta), 7.5f);

                float campoCapilar = (nx * 0.6f - ny * 1.7f) + (turb2 - 0.5f) * 2.1f + (sy - sz) * 0.02f;
                float ondaCapilar = Mathf.Abs(Mathf.Sin(campoCapilar * Mathf.PI * 4.5f));
                float vetaFina = Mathf.Pow(1f - Mathf.Clamp01(ondaCapilar), 14f);

                float cristalCalcita = PerlinTileable(nx, ny, 32f, 6.3f);

                // Mezcla cromatica mineral calida
                Color colMineral = Color.Lerp(baseCalcitaCrema, nubeMielSuave, Mathf.SmoothStep(0.32f, 0.78f, turb1) * 0.72f);
                colMineral = Color.Lerp(colMineral, vetaSienaCalida, vetaGruesa * 0.68f);
                colMineral = Color.Lerp(colMineral, vetaDoradaOcre, vetaFina * 0.55f);
                colMineral *= Mathf.Lerp(0.96f, 1.03f, cristalCalcita);

                Color colFinal = Color.Lerp(colorJunta, colMineral, factorJunta);
                colFinal.a = 1f;
                albedoMap.SetPixel(x, y, colFinal);

                // Micro-relieve: las vetas minerales tienen ligera hendidura natural y las juntas bajan
                float microRelieveVeta = (vetaGruesa * 0.05f) + (vetaFina * 0.03f);
                float alturaPlaca = 0.96f - microRelieveVeta + (cristalCalcita - 0.5f) * 0.02f;
                float h = Mathf.Lerp(0.08f, Mathf.Lerp(0.62f, alturaPlaca, factorBisel), factorJunta);
                alturas[x, y] = h;

                // MaskMap HDRP: R=Metallic, G=AO, B=Detail, A=Smoothness
                float ao = Mathf.Lerp(0.35f, 1.0f, factorJunta) * Mathf.Lerp(0.92f, 1.0f, factorBisel);
                float pulidoSuperficie = brilloMarmol - (vetaGruesa * 0.14f) - (vetaFina * 0.08f) + (cristalCalcita - 0.5f) * 0.05f;
                float smoothness = Mathf.Lerp(0.18f, Mathf.Clamp(pulidoSuperficie, 0.45f, 0.96f), factorJunta);

                maskMap.SetPixel(x, y, new Color(0.01f, ao, 0f, smoothness));
            }
        }

        float fuerzaBump = 3.2f;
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
        mat.SetFloat("_NormalScale", 1.15f);
        mat.EnableKeyword("_NORMALMAP");
        mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");

        mat.SetTexture("_MaskMap", maskMap);
        mat.EnableKeyword("_MASKMAP");
        mat.SetFloat("_Metallic", 0.01f);
        mat.SetFloat("_Smoothness", brilloMarmol);

        return mat;
    }

    public static Material ClonarMaterialMarmolConTiling(Material baseMarmol, float anchoSuperficie, float altoSuperficie, float tamanoBloqueUV = 2.4f)
    {
        Material copia = new Material(baseMarmol);
        Vector2 tiling = new Vector2(
            Mathf.Max(1f, anchoSuperficie / tamanoBloqueUV),
            Mathf.Max(1f, altoSuperficie / tamanoBloqueUV)
        );

        copia.SetTextureScale("_BaseColorMap", tiling);
        copia.SetTextureScale("_MainTex", tiling);
        copia.SetTextureScale("_NormalMap", tiling);
        copia.SetTextureScale("_BumpMap", tiling);
        copia.SetTextureScale("_MaskMap", tiling);
        return copia;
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