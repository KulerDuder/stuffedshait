using System.Collections.Generic;
using UnityEngine;

public static class TragaperrasTexturas
{
    public struct BancoTexturas
    {
        public Dictionary<TragaperrasConfig.TipoSimbolo, Texture2D> baseSimbolos;
        public Dictionary<TragaperrasConfig.TipoSimbolo, Texture2D> emisionSimbolos;
        public Texture2D ticket;
    }

    public static BancoTexturas GenerarTodas()
    {
        BancoTexturas banco = new BancoTexturas
        {
            baseSimbolos = new Dictionary<TragaperrasConfig.TipoSimbolo, Texture2D>(),
            emisionSimbolos = new Dictionary<TragaperrasConfig.TipoSimbolo, Texture2D>(),
            ticket = GenerarTexturaTicket()
        };

        int res = 128;
        foreach (TragaperrasConfig.TipoSimbolo tipo in TragaperrasConfig.CATALOGO_SIMBOLOS)
        {
            Texture2D texBase = new Texture2D(res, res, TextureFormat.RGBA32, false);
            texBase.filterMode = FilterMode.Bilinear;
            texBase.wrapMode = TextureWrapMode.Clamp;

            Texture2D texEmision = new Texture2D(res, res, TextureFormat.RGBA32, false);
            texEmision.filterMode = FilterMode.Bilinear;
            texEmision.wrapMode = TextureWrapMode.Clamp;

            Color fondoOscuro = new Color(0.05f, 0.05f, 0.07f, 1f);
            Color[] pixelesBase = new Color[res * res];
            Color[] pixelesEmision = new Color[res * res];

            for (int i = 0; i < pixelesBase.Length; i++)
            {
                pixelesBase[i] = fondoOscuro;
                pixelesEmision[i] = Color.black;
            }

            DibujarIconoEnBuffer(pixelesBase, pixelesEmision, res, tipo);

            texBase.SetPixels(pixelesBase);
            texBase.Apply();
            banco.baseSimbolos[tipo] = texBase;

            texEmision.SetPixels(pixelesEmision);
            texEmision.Apply();
            banco.emisionSimbolos[tipo] = texEmision;
        }

        return banco;
    }

    static Texture2D GenerarTexturaTicket()
    {
        int w = 128;
        int h = 64;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        Color[] pix = new Color[w * h];

        Color fondoDorado = new Color(0.98f, 0.78f, 0.16f, 1f);
        Color bordeOscuro = new Color(0.55f, 0.22f, 0.06f, 1f);
        Color franjaRoja = new Color(0.85f, 0.18f, 0.14f, 1f);

        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                int idx = y * w + x;
                bool borde = x < 6 || x >= w - 6 || y < 6 || y >= h - 6;
                bool perforacion = (x < 4 || x >= w - 4) && (y % 12 < 6);
                bool franja = (y > 24 && y < 40) && (x > 16 && x < w - 16);

                if (perforacion)
                    pix[idx] = bordeOscuro;
                else if (borde)
                    pix[idx] = bordeOscuro;
                else if (franja)
                    pix[idx] = franjaRoja;
                else
                    pix[idx] = fondoDorado;
            }
        }

        tex.SetPixels(pix);
        tex.Apply();
        return tex;
    }

    static void DibujarIconoEnBuffer(Color[] bufBase, Color[] bufEmision, int res, TragaperrasConfig.TipoSimbolo tipo)
    {
        float cx = res * 0.5f;
        float cy = res * 0.5f;

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float nx = (x - cx) / (res * 0.5f);
                float ny = (y - cy) / (res * 0.5f);
                int idx = y * res + x;

                if (Mathf.Abs(nx) > 0.90f || Mathf.Abs(ny) > 0.90f)
                {
                    bufBase[idx] = new Color(0.16f, 0.14f, 0.12f, 1f);
                    bufEmision[idx] = Color.black;
                    continue;
                }

                Color? colorSimbolo = null;

                switch (tipo)
                {
                    case TragaperrasConfig.TipoSimbolo.Tirita:
                        float d1 = Mathf.Abs(nx - ny) * 0.707f;
                        float d2 = Mathf.Abs(nx + ny) * 0.707f;
                        float largo1 = Mathf.Abs(nx + ny) * 0.707f;
                        float largo2 = Mathf.Abs(nx - ny) * 0.707f;
                        bool tiraA = d1 < 0.16f && largo1 < 0.62f;
                        bool tiraB = d2 < 0.16f && largo2 < 0.62f;
                        if (tiraA || tiraB)
                        {
                            bool centro = Mathf.Abs(nx) < 0.18f && Mathf.Abs(ny) < 0.18f;
                            colorSimbolo = centro ? new Color(1.0f, 0.95f, 0.86f) : new Color(0.95f, 0.72f, 0.46f);
                        }
                        break;

                    case TragaperrasConfig.TipoSimbolo.Corazon:
                        float hx = nx * 1.35f;
                        float hy = (ny + 0.12f) * 1.35f;
                        float eq = Mathf.Pow(hx * hx + hy * hy - 0.35f, 3f) - hx * hx * hy * hy * hy;
                        if (eq <= 0f)
                        {
                            colorSimbolo = new Color(1.0f, 0.18f, 0.28f);
                        }
                        break;

                    case TragaperrasConfig.TipoSimbolo.Estrella:
                        float ang = Mathf.Atan2(ny, nx);
                        float rad = Mathf.Sqrt(nx * nx + ny * ny);
                        float puntas = 0.42f + 0.22f * Mathf.Cos(5f * ang - Mathf.PI * 0.5f);
                        if (rad < puntas)
                        {
                            colorSimbolo = new Color(1.0f, 0.88f, 0.18f);
                        }
                        break;

                    case TragaperrasConfig.TipoSimbolo.Trebol:
                        float r1 = Vector2.Distance(new Vector2(nx, ny), new Vector2(0f, 0.26f));
                        float r2 = Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.24f, -0.05f));
                        float r3 = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.24f, -0.05f));
                        bool tallo = Mathf.Abs(nx) < 0.06f && ny < -0.15f && ny > -0.58f;
                        if (r1 < 0.24f || r2 < 0.24f || r3 < 0.24f || tallo)
                        {
                            colorSimbolo = new Color(0.20f, 0.98f, 0.40f);
                        }
                        break;

                    case TragaperrasConfig.TipoSimbolo.Campana:
                        bool cuerpoCampana = ny > -0.25f && ny < 0.48f && Mathf.Abs(nx) < (0.45f - (ny + 0.25f) * 0.35f);
                        bool badajo = Vector2.Distance(new Vector2(nx, ny), new Vector2(0f, -0.34f)) < 0.13f;
                        if (cuerpoCampana || badajo)
                        {
                            colorSimbolo = new Color(1.0f, 0.78f, 0.22f);
                        }
                        break;

                    case TragaperrasConfig.TipoSimbolo.Calavera:
                        bool craneo = Vector2.Distance(new Vector2(nx, ny), new Vector2(0f, 0.12f)) < 0.38f;
                        bool mandibula = Mathf.Abs(nx) < 0.20f && ny <= 0.0f && ny > -0.36f;
                        bool ojoIzq = Vector2.Distance(new Vector2(nx, ny), new Vector2(-0.14f, 0.10f)) < 0.09f;
                        bool ojoDer = Vector2.Distance(new Vector2(nx, ny), new Vector2(0.14f, 0.10f)) < 0.09f;
                        if ((craneo || mandibula) && !ojoIzq && !ojoDer)
                        {
                            colorSimbolo = new Color(0.92f, 0.95f, 1.0f);
                        }
                        break;
                }

                if (colorSimbolo.HasValue)
                {
                    Color c = colorSimbolo.Value;
                    bufBase[idx] = c;
                    bufEmision[idx] = Color.Lerp(c, Color.white, 0.22f);
                }
            }
        }
    }
}