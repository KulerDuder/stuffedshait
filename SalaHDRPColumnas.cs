using System.Collections.Generic;
using UnityEngine;

public static class SalaHDRPColumnas
{
    public static void GenerarColumnasClasicasMarmol(
        Transform padre,
        float anchoSala,
        float largoSala,
        float altoSala,
        Material matMarmolBase,
        float tamanoModuloMarmol)
    {
        float radioBase = 0.62f;
        float radioFuste = 0.42f;
        float margenEsquina = radioBase + 0.04f;

        float posX = (anchoSala * 0.5f) - margenEsquina;
        float posZ = (largoSala * 0.5f) - margenEsquina;

        // Material de marmol clonado con tiling proporcional al perimetro y altura de la columna
        Material matColumnaMarmol = new Material(matMarmolBase);
        float perimetroAprox = 2f * Mathf.PI * radioFuste;
        Vector2 tilingColumna = new Vector2(
            Mathf.Max(1f, perimetroAprox / tamanoModuloMarmol),
            Mathf.Max(1f, altoSala / tamanoModuloMarmol)
        );
        matColumnaMarmol.SetTextureScale("_BaseColorMap", tilingColumna);
        matColumnaMarmol.SetTextureScale("_MainTex", tilingColumna);
        matColumnaMarmol.SetTextureScale("_NormalMap", tilingColumna);
        matColumnaMarmol.SetTextureScale("_BumpMap", tilingColumna);
        matColumnaMarmol.SetTextureScale("_MaskMap", tilingColumna);

        Mesh mallaColumna = ConstruirMallaColumnaTallada(altoSala, radioBase, radioFuste);

        Vector3[] posiciones = new Vector3[]
        {
            new Vector3( posX, 0f,  posZ),
            new Vector3(-posX, 0f,  posZ),
            new Vector3( posX, 0f, -posZ),
            new Vector3(-posX, 0f, -posZ)
        };

        string[] nombres = { "Columna_Marmol_NE", "Columna_Marmol_NO", "Columna_Marmol_SE", "Columna_Marmol_SO" };

        for (int i = 0; i < posiciones.Length; i++)
        {
            GameObject colObj = new GameObject(nombres[i]);
            colObj.transform.SetParent(padre);
            colObj.transform.localPosition = posiciones[i];
            colObj.transform.localRotation = Quaternion.Euler(0f, i * 90f, 0f);

            MeshFilter mf = colObj.AddComponent<MeshFilter>();
            mf.sharedMesh = mallaColumna;

            MeshRenderer mr = colObj.AddComponent<MeshRenderer>();
            mr.sharedMaterial = matColumnaMarmol;

            MeshCollider mc = colObj.AddComponent<MeshCollider>();
            mc.sharedMesh = mallaColumna;
            mc.convex = false;
        }
    }

    static Mesh ConstruirMallaColumnaTallada(float alto, float radioBase, float radioFuste)
    {
        int segmentosRadiales = 72;
        int anillosVerticales = 84;
        int numEstrias = 24;

        List<Vector3> vertices = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> triangulos = new List<int>();

        for (int iy = 0; iy <= anillosVerticales; iy++)
        {
            float t = (float)iy / anillosVerticales;
            float y = t * alto;

            float radioPerfil = EvaluarPerfilClasico(t, radioBase, radioFuste);

            float maskEstrias = Mathf.SmoothStep(0.18f, 0.22f, t) * (1f - Mathf.SmoothStep(0.78f, 0.82f, t));

            float maskFrisoSup = Mathf.Exp(-Mathf.Pow((t - 0.835f) / 0.022f, 2f));
            float maskFrisoInf = Mathf.Exp(-Mathf.Pow((t - 0.165f) / 0.022f, 2f));
            float maskFrisos = Mathf.Clamp01(maskFrisoSup + maskFrisoInf);

            for (int ix = 0; ix <= segmentosRadiales; ix++)
            {
                float u = (float)ix / segmentosRadiales;
                float angulo = u * Mathf.PI * 2f;

                float ondaEstria = Mathf.Cos(angulo * numEstrias);
                float hendiduraEstria = Mathf.Max(0f, ondaEstria);
                hendiduraEstria = Mathf.Pow(hendiduraEstria, 1.35f) * 0.024f * maskEstrias;

                float ondaFriso = Mathf.Abs(Mathf.Sin(angulo * (numEstrias * 0.5f)));
                float relieveFriso = Mathf.Pow(ondaFriso, 1.6f) * 0.026f * maskFrisos;

                float rFinal = radioPerfil - hendiduraEstria + relieveFriso;

                float vx = Mathf.Cos(angulo) * rFinal;
                float vz = Mathf.Sin(angulo) * rFinal;

                vertices.Add(new Vector3(vx, y, vz));
                uvs.Add(new Vector2(u, t));
            }
        }

        int stride = segmentosRadiales + 1;
        for (int iy = 0; iy < anillosVerticales; iy++)
        {
            for (int ix = 0; ix < segmentosRadiales; ix++)
            {
                int a = iy * stride + ix;
                int b = a + 1;
                int c = (iy + 1) * stride + ix;
                int d = c + 1;

                // Winding order en sentido horario visto desde fuera (normales hacia el exterior)
                triangulos.Add(a);
                triangulos.Add(c);
                triangulos.Add(b);

                triangulos.Add(b);
                triangulos.Add(c);
                triangulos.Add(d);
            }
        }

        Mesh mesh = new Mesh();
        mesh.name = "Malla_Columna_Marmol_Tallada";
        mesh.SetVertices(vertices);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(triangulos, 0);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    static float EvaluarPerfilClasico(float t, float rBase, float rFuste)
    {
        float rMid = Mathf.Lerp(rFuste, rBase, 0.48f);

        // 1. Basa inferior con doble toro redondeado y escocia (t: 0.00 -> 0.155)
        if (t < 0.055f)
        {
            float s = t / 0.055f;
            float bulbo = Mathf.Sin(s * Mathf.PI);
            return Mathf.Lerp(rBase * 0.94f, rBase, bulbo);
        }
        if (t < 0.095f)
        {
            float s = (t - 0.055f) / 0.040f;
            float curva = Mathf.SmoothStep(0f, 1f, s);
            float hueco = Mathf.Sin(s * Mathf.PI) * 0.035f;
            return Mathf.Lerp(rBase * 0.94f, rMid, curva) - hueco;
        }
        if (t < 0.130f)
        {
            float s = (t - 0.095f) / 0.035f;
            float bulbo = Mathf.Sin(s * Mathf.PI) * 0.045f;
            return Mathf.Lerp(rMid, rFuste * 1.08f, Mathf.SmoothStep(0f, 1f, s)) + bulbo;
        }
        if (t < 0.155f)
        {
            float s = (t - 0.130f) / 0.025f;
            float anillo = Mathf.Sin(s * Mathf.PI) * 0.022f;
            return Mathf.Lerp(rFuste * 1.08f, rFuste, Mathf.SmoothStep(0f, 1f, s)) + anillo;
        }

        // 2. Capitel superior simetrico ensanchado y redondeado hacia el techo (t: 0.845 -> 1.00)
        if (t > 0.845f)
        {
            float tInv = 1f - t;
            if (tInv < 0.055f)
            {
                float s = tInv / 0.055f;
                float bulbo = Mathf.Sin(s * Mathf.PI);
                return Mathf.Lerp(rBase * 0.95f, rBase * 1.02f, bulbo);
            }
            if (tInv < 0.095f)
            {
                float s = (tInv - 0.055f) / 0.040f;
                float curva = Mathf.SmoothStep(0f, 1f, s);
                float hueco = Mathf.Sin(s * Mathf.PI) * 0.035f;
                return Mathf.Lerp(rBase * 0.95f, rMid, curva) - hueco;
            }
            if (tInv < 0.130f)
            {
                float s = (tInv - 0.095f) / 0.035f;
                float bulbo = Mathf.Sin(s * Mathf.PI) * 0.045f;
                return Mathf.Lerp(rMid, rFuste * 1.08f, Mathf.SmoothStep(0f, 1f, s)) + bulbo;
            }
            else
            {
                float s = (tInv - 0.130f) / 0.025f;
                float anillo = Mathf.Sin(s * Mathf.PI) * 0.022f;
                return Mathf.Lerp(rFuste * 1.08f, rFuste, Mathf.SmoothStep(0f, 1f, s)) + anillo;
            }
        }

        // 3. Fuste central con ligera entasis clasica
        float uFuste = (t - 0.155f) / (0.845f - 0.155f);
        float entasis = Mathf.Sin(uFuste * Mathf.PI) * 0.018f;
        return rFuste + entasis;
    }
}