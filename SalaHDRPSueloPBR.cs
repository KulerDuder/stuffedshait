using UnityEngine;

public static class SalaHDRPSueloPBR
{
    public static Material CrearMaterialSueloCheckersPBR(
        float anchoTotalSuelo,
        float largoTotalSuelo,
        float tamanoBaldosa,
        float brilloBaldosa)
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

        Color blancoCeramico = new Color(0.84f, 0.83f, 0.80f, 1f);
        Color negroPizarra = new Color(0.055f, 0.060f, 0.070f, 1f);
        Color colorJunta = new Color(0.16f, 0.16f, 0.17f, 1f);

        float anchoJunta = 0.022f;
        float biselBorde = 0.055f;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = ((float)x / res) * 2f;
                float v = ((float)y / res) * 2f;

                int tileX = Mathf.FloorToInt(u);
                int tileY = Mathf.FloorToInt(v);
                bool esBlanca = ((tileX + tileY) % 2) == 0;

                float fx = u - tileX;
                float fy = v - tileY;

                float distBordeX = Mathf.Min(fx, 1f - fx);
                float distBordeY = Mathf.Min(fy, 1f - fy);
                float distBorde = Mathf.Min(distBordeX, distBordeY);

                float ruidoFino = Mathf.PerlinNoise(x * 0.18f, y * 0.18f);
                float vetaMarmol = Mathf.PerlinNoise((x + tileX * 73) * 0.035f, (y + tileY * 41) * 0.035f);
                float microDesgaste = Mathf.PerlinNoise(x * 0.07f + 11.3f, y * 0.07f + 5.7f);

                float factorJunta = Mathf.InverseLerp(anchoJunta * 0.6f, anchoJunta * 1.4f, distBorde);
                float factorBisel = Mathf.Clamp01((distBorde - anchoJunta) / biselBorde);

                float alturaSuperficie = 0.94f + (ruidoFino - 0.5f) * 0.04f + (microDesgaste - 0.5f) * 0.03f;
                float h = Mathf.Lerp(0.05f, Mathf.Lerp(0.55f, alturaSuperficie, factorBisel), factorJunta);
                alturas[x, y] = h;

                Color baseBaldosa = esBlanca ? blancoCeramico : negroPizarra;
                float variacionTono = esBlanca
                    ? Mathf.Lerp(0.93f, 1.03f, vetaMarmol * 0.7f + ruidoFino * 0.3f)
                    : Mathf.Lerp(0.82f, 1.25f, vetaMarmol * 0.7f + ruidoFino * 0.3f);

                Color colSuperficie = baseBaldosa * variacionTono;
                Color colFinal = Color.Lerp(colorJunta, colSuperficie, factorJunta);
                colFinal.a = 1f;
                albedoMap.SetPixel(x, y, colFinal);

                float ao = Mathf.Lerp(0.28f, 1.0f, factorJunta) * Mathf.Lerp(0.88f, 1.0f, factorBisel);
                float suavidadSuperficie = brilloBaldosa - (1f - microDesgaste) * 0.14f - (1f - ruidoFino) * 0.06f;
                float smoothness = Mathf.Lerp(0.14f, Mathf.Clamp(suavidadSuperficie, 0.35f, 0.95f), factorJunta);

                maskMap.SetPixel(x, y, new Color(0.02f, ao, 0f, smoothness));
            }
        }

        float fuerzaBump = 4.2f;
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
        mat.SetFloat("_NormalScale", 1.35f);
        mat.EnableKeyword("_NORMALMAP");
        mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");

        mat.SetTexture("_MaskMap", maskMap);
        mat.EnableKeyword("_MASKMAP");
        mat.SetFloat("_Metallic", 0.02f);
        mat.SetFloat("_Smoothness", brilloBaldosa);

        // Tiling 1:1 proporcional al ancho y largo de la sala
        float repeticionesX = Mathf.Max(1f, anchoTotalSuelo / (tamanoBaldosa * 2f));
        float repeticionesZ = Mathf.Max(1f, largoTotalSuelo / (tamanoBaldosa * 2f));
        Vector2 escalaTiling = new Vector2(repeticionesX, repeticionesZ);

        mat.SetTextureScale("_BaseColorMap", escalaTiling);
        mat.SetTextureScale("_MainTex", escalaTiling);
        mat.SetTextureScale("_NormalMap", escalaTiling);
        mat.SetTextureScale("_BumpMap", escalaTiling);
        mat.SetTextureScale("_MaskMap", escalaTiling);

        return mat;
    }
}