using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class SalaCarneVivaGenerator : MonoBehaviour
{
    private class SuperficieLatiente
    {
        public Mesh malla;
        public Vector3[] verticesBase;
        public Vector3[] normalesBase;
        public Vector3[] verticesTrabajo;
        public float amplitudLatido;
        public float frecuenciaEspacial;
        public float fase;
    }

    private readonly List<SuperficieLatiente> superficies = new List<SuperficieLatiente>();
    private readonly List<Light> lucesViscerales = new List<Light>();
    private readonly List<UnityEngine.Object> recursosCreados = new List<UnityEngine.Object>();

    private Material matCarnePrincipal;
    private Material matVenasPulsantes;
    private int contadorFrames = 0;

    public void ConstruirSalaCarne(float tamanoLado, float altura)
    {
        Texture2D texCarneBase = GenerarTexturaCarneViva(512);
        Texture2D texNormalCarne = GenerarMapaNormalesCarne(512);
        recursosCreados.Add(texCarneBase);
        recursosCreados.Add(texNormalCarne);

        Shader shaderLit = Shader.Find("HDRP/Lit");
        if (shaderLit == null) shaderLit = Shader.Find("Standard");

        // Material de tejido muscular vivo y humedo
        matCarnePrincipal = new Material(shaderLit);
        matCarnePrincipal.SetTexture("_BaseColorMap", texCarneBase);
        matCarnePrincipal.SetColor("_BaseColor", new Color(0.88f, 0.22f, 0.24f, 1f));
        matCarnePrincipal.SetTexture("_NormalMap", texNormalCarne);
        matCarnePrincipal.SetFloat("_NormalScale", 1.55f);
        matCarnePrincipal.SetFloat("_Smoothness", 0.86f);
        matCarnePrincipal.SetFloat("_Metallic", 0.05f);
        matCarnePrincipal.SetColor("_EmissiveColor", new Color(0.16f, 0.015f, 0.02f));
        matCarnePrincipal.EnableKeyword("_EMISSIVE_COLOR_MAP");
        HDMaterial.ValidateMaterial(matCarnePrincipal);
        recursosCreados.Add(matCarnePrincipal);

        // Material de venas y costillas organicas que brillan al latir
        matVenasPulsantes = new Material(shaderLit);
        matVenasPulsantes.SetColor("_BaseColor", new Color(0.45f, 0.04f, 0.08f, 1f));
        matVenasPulsantes.SetTexture("_NormalMap", texNormalCarne);
        matVenasPulsantes.SetFloat("_NormalScale", 1.2f);
        matVenasPulsantes.SetFloat("_Smoothness", 0.92f);
        matVenasPulsantes.SetColor("_EmissiveColor", new Color(0.85f, 0.06f, 0.10f));
        matVenasPulsantes.EnableKeyword("_EMISSIVE_COLOR_MAP");
        HDMaterial.ValidateMaterial(matVenasPulsantes);
        recursosCreados.Add(matVenasPulsantes);

        float mitad = tamanoLado * 0.5f;

        // 1. Suelo organico ondulante + collider plano estable para caminar sin atascos
        CrearPanelSubdividido("Suelo_Carne_Viva", Vector3.zero, Quaternion.identity, tamanoLado, tamanoLado, 22, 22, 0.14f, 1.3f, 0.0f);
        BoxCollider colSuelo = gameObject.AddComponent<BoxCollider>();
        colSuelo.center = new Vector3(0f, -0.25f, 0f);
        colSuelo.size = new Vector3(tamanoLado + 2f, 0.5f, tamanoLado + 2f);

        // 2. Techo organico abovedado que respira
        CrearPanelSubdividido("Techo_Carne_Viva", new Vector3(0f, altura, 0f), Quaternion.Euler(180f, 0f, 0f), tamanoLado, tamanoLado, 20, 20, 0.24f, 1.1f, 1.2f);
        BoxCollider colTecho = gameObject.AddComponent<BoxCollider>();
        colTecho.center = new Vector3(0f, altura + 0.35f, 0f);
        colTecho.size = new Vector3(tamanoLado + 2f, 0.5f, tamanoLado + 2f);

        // 3. Cuatro paredes cuadradas de carne viva que laten hacia dentro
        CrearPanelSubdividido("Pared_Carne_Norte", new Vector3(0f, altura * 0.5f, mitad), Quaternion.Euler(-90f, 0f, 0f), tamanoLado, altura, 22, 12, 0.26f, 1.25f, 0.4f);
        CrearPanelSubdividido("Pared_Carne_Sur", new Vector3(0f, altura * 0.5f, -mitad), Quaternion.Euler(90f, 0f, 0f), tamanoLado, altura, 22, 12, 0.26f, 1.25f, 1.8f);
        CrearPanelSubdividido("Pared_Carne_Este", new Vector3(mitad, altura * 0.5f, 0f), Quaternion.Euler(0f, 0f, 90f), altura, tamanoLado, 12, 22, 0.26f, 1.25f, 2.7f);
        CrearPanelSubdividido("Pared_Carne_Oeste", new Vector3(-mitad, altura * 0.5f, 0f), Quaternion.Euler(0f, 0f, -90f), altura, tamanoLado, 12, 22, 0.26f, 1.25f, 3.6f);

        // Colliders solidos perimetrales
        AñadirColliderPared(new Vector3(0f, altura * 0.5f, mitad + 0.35f), new Vector3(tamanoLado + 2f, altura + 2f, 0.6f));
        AñadirColliderPared(new Vector3(0f, altura * 0.5f, -mitad - 0.35f), new Vector3(tamanoLado + 2f, altura + 2f, 0.6f));
        AñadirColliderPared(new Vector3(mitad + 0.35f, altura * 0.5f, 0f), new Vector3(0.6f, altura + 2f, tamanoLado + 2f));
        AñadirColliderPared(new Vector3(-mitad - 0.35f, altura * 0.5f, 0f), new Vector3(0.6f, altura + 2f, tamanoLado + 2f));

        // 4. Costillas y pilares vasculares organicos
        ConstruirEstructurasVasculares(mitad, altura);

        // 5. Gran ojo procedural flotante en el centro que mira al jugador
        GameObject ojoObj = new GameObject("Ojo_Gigante_Central");
        ojoObj.transform.SetParent(transform, false);
        ojoObj.transform.localPosition = new Vector3(0f, 4.35f, 0f);
        OjoGiganteProcedural ojoComp = ojoObj.AddComponent<OjoGiganteProcedural>();
        ojoComp.Inicializar(radioOjo: 1.85f);

        // 6. Cintas de fabrica con cajas circulando + saco de carne e interaccion
        GameObject cintasObj = new GameObject("Sistema_Cintas_Fabrica_Carne");
        cintasObj.transform.SetParent(transform, false);
        cintasObj.transform.localPosition = Vector3.zero;
        CintasFabricaCarne cintasComp = cintasObj.AddComponent<CintasFabricaCarne>();
        cintasComp.ConstruirSistemaCintas(tamanoLado, altura);

        InteraccionCarneJugador interaccion = gameObject.AddComponent<InteraccionCarneJugador>();
        interaccion.Inicializar(cintasComp);

        // 7. Iluminacion visceral interna HDRP
        CrearLuzVisceral(new Vector3(0f, altura * 0.72f, 0f), new Color(1.0f, 0.26f, 0.26f), 1250f, 24f);
        CrearLuzVisceral(new Vector3(-4.5f, 3.0f, -4.5f), new Color(1.0f, 0.34f, 0.30f), 750f, 16f);
        CrearLuzVisceral(new Vector3(5.5f, 3.2f, 5.5f), new Color(0.95f, 0.18f, 0.22f), 650f, 16f);

        // 8. Audio ambiental de latido cardiaco profundo
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0.25f;
        src.loop = true;
        src.volume = 0.04f;
        AudioClip clipLatido = GenerarSonidoLatidoCardiaco();
        recursosCreados.Add(clipLatido);
        src.clip = clipLatido;
        src.Play();
    }

    void Update()
    {
        float ciclo = Mathf.Repeat(Time.time * 1.15f, 1f);
        float lub = Mathf.Exp(-Mathf.Pow((ciclo - 0.12f) * 14f, 2f));
        float dub = 0.68f * Mathf.Exp(-Mathf.Pow((ciclo - 0.31f) * 16f, 2f));
        float latido = lub + dub;

        for (int i = 0; i < lucesViscerales.Count; i++)
        {
            if (lucesViscerales[i] == null) continue;
            float baseInt = (i == 0) ? 1050f : 620f;
            lucesViscerales[i].intensity = baseInt * (0.78f + 0.55f * latido);
        }

        if (matVenasPulsantes != null)
        {
            float brilloVena = 0.45f + 1.65f * latido;
            matVenasPulsantes.SetColor("_EmissiveColor", new Color(0.95f * brilloVena, 0.05f * brilloVena, 0.09f * brilloVena));
        }

        contadorFrames++;
        bool recalcularNormales = (contadorFrames % 2 == 0);

        for (int s = 0; s < superficies.Count; s++)
        {
            SuperficieLatiente sup = superficies[s];
            Vector3[] vBase = sup.verticesBase;
            Vector3[] nBase = sup.normalesBase;
            Vector3[] vTrab = sup.verticesTrabajo;

            for (int i = 0; i < vBase.Length; i++)
            {
                Vector3 p = vBase[i];
                float ondaOrganica = Mathf.Sin(p.x * sup.frecuenciaEspacial + Time.time * 2.1f + sup.fase)
                                   * Mathf.Cos(p.z * sup.frecuenciaEspacial + Time.time * 1.8f - sup.fase);

                float protuberancia = Mathf.Sin(p.x * 0.65f + p.z * 0.55f + sup.fase) * 0.18f;
                float desplazamiento = protuberancia + (ondaOrganica * 0.35f + 0.65f) * sup.amplitudLatido * latido;

                vTrab[i] = p + nBase[i] * desplazamiento;
            }

            sup.malla.vertices = vTrab;
            if (recalcularNormales)
            {
                sup.malla.RecalculateNormals();
            }
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < recursosCreados.Count; i++)
        {
            if (recursosCreados[i] != null)
            {
                Destroy(recursosCreados[i]);
            }
        }
    }

    private void CrearPanelSubdividido(
        string nombre, Vector3 posLocal, Quaternion rotLocal,
        float anchoX, float largoZ, int segX, int segZ,
        float amplitudLatido, float freqEspacial, float fase)
    {
        int cols = segX + 1;
        int filas = segZ + 1;
        Vector3[] verts = new Vector3[cols * filas];
        Vector3[] norms = new Vector3[cols * filas];
        Vector2[] uvs = new Vector2[cols * filas];
        int[] tris = new int[segX * segZ * 6];

        for (int z = 0; z < filas; z++)
        {
            float tz = (float)z / segZ;
            float pz = (tz - 0.5f) * largoZ;

            for (int x = 0; x < cols; x++)
            {
                float tx = (float)x / segX;
                float px = (tx - 0.5f) * anchoX;

                int idx = z * cols + x;
                verts[idx] = new Vector3(px, 0f, pz);
                norms[idx] = Vector3.up;
                uvs[idx] = new Vector2(tx * 4f, tz * 4f);
            }
        }

        int t = 0;
        for (int z = 0; z < segZ; z++)
        {
            for (int x = 0; x < segX; x++)
            {
                int a = z * cols + x;
                int b = (z + 1) * cols + x;
                int c = (z + 1) * cols + (x + 1);
                int d = z * cols + (x + 1);

                tris[t++] = a; tris[t++] = b; tris[t++] = c;
                tris[t++] = a; tris[t++] = c; tris[t++] = d;
            }
        }

        Mesh malla = new Mesh { name = $"Malla_{nombre}" };
        malla.vertices = verts;
        malla.normals = norms;
        malla.uv = uvs;
        malla.triangles = tris;
        malla.RecalculateBounds();
        recursosCreados.Add(malla);

        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        go.transform.localPosition = posLocal;
        go.transform.localRotation = rotLocal;

        go.AddComponent<MeshFilter>().sharedMesh = malla;
        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = matCarnePrincipal;
        mr.shadowCastingMode = ShadowCastingMode.Off;

        superficies.Add(new SuperficieLatiente
        {
            malla = malla,
            verticesBase = (Vector3[])verts.Clone(),
            normalesBase = norms,
            verticesTrabajo = new Vector3[verts.Length],
            amplitudLatido = amplitudLatido,
            frecuenciaEspacial = freqEspacial,
            fase = fase
        });
    }

    private void ConstruirEstructurasVasculares(float mitad, float altura)
    {
        Vector3[] esquinas = {
            new Vector3(-mitad + 0.6f, altura * 0.5f, -mitad + 0.6f),
            new Vector3( mitad - 0.6f, altura * 0.5f, -mitad + 0.6f),
            new Vector3(-mitad + 0.6f, altura * 0.5f,  mitad - 0.6f),
            new Vector3( mitad - 0.6f, altura * 0.5f,  mitad - 0.6f)
        };

        for (int i = 0; i < esquinas.Length; i++)
        {
            GameObject tendon = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            tendon.name = $"Tendon_Esquina_{i}";
            tendon.transform.SetParent(transform, false);
            tendon.transform.localPosition = esquinas[i];
            tendon.transform.localScale = new Vector3(1.45f, altura * 0.55f, 1.45f);
            tendon.GetComponent<MeshRenderer>().sharedMaterial = matVenasPulsantes;
        }

        for (int i = -2; i <= 2; i++)
        {
            float zPos = i * 4.2f;
            GameObject costilla = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            costilla.name = $"Costilla_Techo_{i}";
            costilla.transform.SetParent(transform, false);
            costilla.transform.localPosition = new Vector3(0f, altura - 0.25f, zPos);
            costilla.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            costilla.transform.localScale = new Vector3(0.85f, mitad * 0.96f, 0.85f);
            Destroy(costilla.GetComponent<Collider>());
            costilla.GetComponent<MeshRenderer>().sharedMaterial = matVenasPulsantes;
        }
    }

    private void AñadirColliderPared(Vector3 centro, Vector3 tamano)
    {
        BoxCollider bc = gameObject.AddComponent<BoxCollider>();
        bc.center = centro;
        bc.size = tamano;
    }

    private void CrearLuzVisceral(Vector3 posLocal, Color color, float intensidad, float rango)
    {
        GameObject luzObj = new GameObject("Luz_Visceral_HDRP");
        luzObj.transform.SetParent(transform, false);
        luzObj.transform.localPosition = posLocal;

        Light l = luzObj.AddComponent<Light>();
        l.type = LightType.Point;
        l.color = color;
        l.intensity = intensidad;
        l.range = rango;

        HDAdditionalLightData hd = luzObj.AddComponent<HDAdditionalLightData>();
        hd.EnableShadows(false);
        lucesViscerales.Add(l);
    }

    private static Texture2D GenerarTexturaCarneViva(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, true);
        Color[] pix = new Color[tamano * tamano];

        for (int y = 0; y < tamano; y++)
        {
            float v = (float)y / tamano;
            for (int x = 0; x < tamano; x++)
            {
                float u = (float)x / tamano;

                float fibra = Mathf.Sin((u * 14f + Mathf.PerlinNoise(u * 4f, v * 4f) * 2.2f) * Mathf.PI);
                float celula = Mathf.PerlinNoise(u * 9f + 2.3f, v * 9f + 5.7f);
                float vena = Mathf.Abs(Mathf.PerlinNoise(u * 16f + 8.1f, v * 16f + 1.9f) - 0.5f);
                float redVenosa = vena < 0.045f ? (1f - vena / 0.045f) : 0f;

                Color musculoOscuro = new Color(0.36f, 0.04f, 0.06f, 1f);
                Color tejidoVivo = new Color(0.84f, 0.18f, 0.22f, 1f);
                Color brilloMucosa = new Color(0.98f, 0.48f, 0.50f, 1f);
                Color venaOscura = new Color(0.18f, 0.01f, 0.04f, 1f);

                float t = Mathf.Clamp01(fibra * 0.35f + celula * 0.65f);
                Color c = Color.Lerp(musculoOscuro, tejidoVivo, t);
                if (t > 0.78f)
                {
                    c = Color.Lerp(c, brilloMucosa, (t - 0.78f) * 3.5f);
                }
                c = Color.Lerp(c, venaOscura, redVenosa * 0.85f);
                pix[y * tamano + x] = c;
            }
        }

        tex.SetPixels(pix);
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerarMapaNormalesCarne(int tamano)
    {
        float[,] alturas = new float[tamano, tamano];
        for (int y = 0; y < tamano; y++)
        {
            float v = (float)y / tamano;
            for (int x = 0; x < tamano; x++)
            {
                float u = (float)x / tamano;
                float n1 = Mathf.PerlinNoise(u * 10f, v * 10f);
                float n2 = Mathf.PerlinNoise(u * 24f + 3.4f, v * 24f + 7.1f) * 0.4f;
                alturas[x, y] = n1 + n2;
            }
        }

        Texture2D normalMap = new Texture2D(tamano, tamano, TextureFormat.RGBA32, true, true);
        Color[] pix = new Color[tamano * tamano];
        float fuerza = 2.6f;

        for (int y = 0; y < tamano; y++)
        {
            int yPrev = (y - 1 + tamano) % tamano;
            int yNext = (y + 1) % tamano;
            for (int x = 0; x < tamano; x++)
            {
                int xPrev = (x - 1 + tamano) % tamano;
                int xNext = (x + 1) % tamano;

                float dx = (alturas[xNext, y] - alturas[xPrev, y]) * fuerza;
                float dy = (alturas[x, yNext] - alturas[x, yPrev]) * fuerza;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;

                pix[y * tamano + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
        }

        normalMap.SetPixels(pix);
        normalMap.Apply();
        return normalMap;
    }

    private static AudioClip GenerarSonidoLatidoCardiaco()
    {
        int sr = 44100;
        float dur = 1.0f / 1.15f;
        int n = Mathf.CeilToInt(sr * dur);
        float[] data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float p = t / dur;

            float envLub = Mathf.Exp(-Mathf.Pow((p - 0.12f) * 18f, 2f));
            float envDub = 0.72f * Mathf.Exp(-Mathf.Pow((p - 0.31f) * 20f, 2f));

            float grave = Mathf.Sin(2f * Mathf.PI * 46f * t) + 0.45f * Mathf.Sin(2f * Mathf.PI * 72f * t);
            data[i] = grave * (envLub + envDub) * 0.55f;
        }

        AudioClip clip = AudioClip.Create("Latido_Sala_Carne", n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}