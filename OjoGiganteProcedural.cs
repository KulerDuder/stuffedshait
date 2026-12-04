using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class OjoGiganteProcedural : MonoBehaviour
{
    private Transform globoOcular;
    private Transform parpadoSuperior;
    private Transform parpadoInferior;
    private Transform jugadorTransform;
    private Light luzFocoOjo;

    private readonly List<UnityEngine.Object> recursos = new List<UnityEngine.Object>();

    private Vector3 posBaseFlotacion;
    private Vector3 offsetSacadaActual;
    private Vector3 offsetSacadaObjetivo;
    private float temporizadorSacada = 0f;

    private float temporizadorParpadeo = 2.8f;
    private float progresoParpadeo = 0f;
    private bool parpadeando = false;

    private const float ANGULO_PUPILA_DEG = 10.5f;
    private const float ANGULO_IRIS_DEG = 32.0f;

    public void Inicializar(float radioOjo)
    {
        posBaseFlotacion = transform.localPosition;

        Texture2D texOjo = GenerarTexturaOjoUltraRealista(1024);
        Texture2D texEmisivaIris = GenerarTexturaEmisivaIris(512);
        Texture2D normOjo = GenerarNormalOjoUltraRealista(512);
        recursos.Add(texOjo);
        recursos.Add(texEmisivaIris);
        recursos.Add(normOjo);

        Shader shaderLit = Shader.Find("HDRP/Lit");
        if (shaderLit == null) shaderLit = Shader.Find("Standard");

        // 1. Material principal del globo ocular (esclerotica blanca + iris 3D detallado)
        Material matGlobo = new Material(shaderLit);
        matGlobo.SetTexture("_BaseColorMap", texOjo);
        matGlobo.SetColor("_BaseColor", Color.white);
        matGlobo.SetTexture("_NormalMap", normOjo);
        matGlobo.SetFloat("_NormalScale", 1.45f);
        matGlobo.SetFloat("_Smoothness", 0.90f);
        matGlobo.SetFloat("_Metallic", 0.0f);
        matGlobo.SetTexture("_EmissiveColorMap", texEmisivaIris);
        matGlobo.SetColor("_EmissiveColor", new Color(0.42f, 0.42f, 0.42f));
        matGlobo.EnableKeyword("_EMISSIVE_COLOR_MAP");
        HDMaterial.ValidateMaterial(matGlobo);
        recursos.Add(matGlobo);

        // 2. Material cristalino solo para el domo convexo de la cornea sobre el iris
        Material matCornea = new Material(shaderLit);
        matCornea.SetFloat("_SurfaceType", 1f);
        matCornea.SetFloat("_BlendMode", 0f);
        matCornea.SetFloat("_AlphaCutoffEnable", 0f);
        matCornea.SetFloat("_TransparentZWrite", 0f);
        matCornea.SetColor("_BaseColor", new Color(0.96f, 0.99f, 1.0f, 0.025f));
        matCornea.SetFloat("_Smoothness", 0.995f);
        matCornea.SetFloat("_Metallic", 0.0f);
        matCornea.SetFloat("_IOR", 1.376f);
        matCornea.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        matCornea.renderQueue = (int)RenderQueue.Transparent;
        HDMaterial.ValidateMaterial(matCornea);
        recursos.Add(matCornea);

        // 3. Material carnoso grueso para parpados y nervios opticos
        Material matCarneOjo = new Material(shaderLit);
        matCarneOjo.SetColor("_BaseColor", new Color(0.58f, 0.11f, 0.14f, 1f));
        matCarneOjo.SetFloat("_Smoothness", 0.84f);
        matCarneOjo.SetColor("_EmissiveColor", new Color(0.10f, 0.01f, 0.015f));
        matCarneOjo.EnableKeyword("_EMISSIVE_COLOR_MAP");
        HDMaterial.ValidateMaterial(matCarneOjo);
        recursos.Add(matCarneOjo);

        // Nodo principal del globo que sigue al jugador
        GameObject globoObj = new GameObject("Globo_Ocular_Procedural");
        globoObj.transform.SetParent(transform, false);
        globoOcular = globoObj.transform;

        // Malla anatomica con iris concavo y pupila profunda en 3D
        Mesh mallaGlobo = CrearMallaGloboConIrisConcavo(radioOjo, 72, 56);
        recursos.Add(mallaGlobo);
        globoObj.AddComponent<MeshFilter>().sharedMesh = mallaGlobo;
        MeshRenderer mrGlobo = globoObj.AddComponent<MeshRenderer>();
        mrGlobo.sharedMaterial = matGlobo;
        mrGlobo.shadowCastingMode = ShadowCastingMode.Off;

        SphereCollider colOjo = globoObj.AddComponent<SphereCollider>();
        colOjo.radius = radioOjo;

        // Domo corneal transparente que sobresale solo encima del iris (+Z)
        GameObject corneaObj = new GameObject("Domo_Cornea_Transparente");
        corneaObj.transform.SetParent(globoOcular, false);
        Mesh mallaCornea = CrearDomoCornea(radioOjo, ANGULO_IRIS_DEG + 1.5f, 48, 16);
        recursos.Add(mallaCornea);
        corneaObj.AddComponent<MeshFilter>().sharedMesh = mallaCornea;
        MeshRenderer mrCornea = corneaObj.AddComponent<MeshRenderer>();
        mrCornea.sharedMaterial = matCornea;
        mrCornea.shadowCastingMode = ShadowCastingMode.Off;

        // Nervios opticos y musculos oculares posteriores (-Z)
        for (int i = 0; i < 6; i++)
        {
            float ang = (i / 6f) * Mathf.PI * 2f;
            float rOff = (i == 0) ? 0f : radioOjo * 0.32f;
            GameObject nervio = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            nervio.name = $"Nervio_Optico_{i}";
            nervio.transform.SetParent(globoOcular, false);
            nervio.transform.localPosition = new Vector3(Mathf.Cos(ang) * rOff, Mathf.Sin(ang) * rOff, -radioOjo * 1.38f);
            nervio.transform.localRotation = Quaternion.Euler(90f + Mathf.Sin(ang) * 14f, Mathf.Cos(ang) * 14f, 0f);
            float grosor = (i == 0) ? radioOjo * 0.44f : radioOjo * 0.17f;
            nervio.transform.localScale = new Vector3(grosor, radioOjo * 0.90f, grosor);
            Destroy(nervio.GetComponent<Collider>());
            nervio.GetComponent<MeshRenderer>().sharedMaterial = matCarneOjo;
        }

        // Parpados carnosos con grosor anatomico real
        Mesh mallaParpado = CrearParpadoGrueso(radioOjo * 1.035f, radioOjo * 1.11f, 48, 18);
        recursos.Add(mallaParpado);

        GameObject parpSupObj = new GameObject("Parpado_Superior");
        parpSupObj.transform.SetParent(globoOcular, false);
        parpSupObj.AddComponent<MeshFilter>().sharedMesh = mallaParpado;
        parpSupObj.AddComponent<MeshRenderer>().sharedMaterial = matCarneOjo;
        parpadoSuperior = parpSupObj.transform;
        parpadoSuperior.localRotation = Quaternion.Euler(-44f, 0f, 0f);

        GameObject parpInfObj = new GameObject("Parpado_Inferior");
        parpInfObj.transform.SetParent(globoOcular, false);
        parpInfObj.AddComponent<MeshFilter>().sharedMesh = mallaParpado;
        parpInfObj.AddComponent<MeshRenderer>().sharedMaterial = matCarneOjo;
        parpadoInferior = parpInfObj.transform;
        parpadoInferior.localRotation = Quaternion.Euler(136f, 0f, 0f);

        // Luz blanca/neutra dedicada delante del ojo para que la esclerotica sea blanca y el iris luzca nitido
        GameObject luzObj = new GameObject("Luz_Clinica_Sobre_Ojo");
        luzObj.transform.SetParent(globoOcular, false);
        luzObj.transform.localPosition = new Vector3(0.45f, 0.65f, radioOjo * 2.15f);
        luzFocoOjo = luzObj.AddComponent<Light>();
        luzFocoOjo.type = LightType.Point;
        luzFocoOjo.color = new Color(0.92f, 0.96f, 1.0f);
        luzFocoOjo.intensity = 620f;
        luzFocoOjo.range = radioOjo * 3.8f;
        HDAdditionalLightData hdLuz = luzObj.AddComponent<HDAdditionalLightData>();
        hdLuz.EnableShadows(false);
    }

    void Update()
    {
        if (jugadorTransform == null)
        {
            GameObject j = GameObject.Find("Jugador_FPS");
            if (j != null) jugadorTransform = j.transform;
        }

        // Flotacion organica lenta
        float flotacionY = Mathf.Sin(Time.time * 1.35f) * 0.20f;
        float balanceoX = Mathf.Cos(Time.time * 0.85f) * 0.12f;
        transform.localPosition = posBaseFlotacion + new Vector3(balanceoX, flotacionY, 0f);

        // Micro-sacadas oculares involuntarias
        temporizadorSacada -= Time.deltaTime;
        if (temporizadorSacada <= 0f)
        {
            temporizadorSacada = Random.Range(1.1f, 2.9f);
            offsetSacadaObjetivo = new Vector3(
                Random.Range(-0.16f, 0.16f),
                Random.Range(-0.10f, 0.10f),
                0f
            );
        }
        offsetSacadaActual = Vector3.Lerp(offsetSacadaActual, offsetSacadaObjetivo, Time.deltaTime * 20f);

        // Seguimiento de la mirada hacia el jugador
        if (globoOcular != null && jugadorTransform != null)
        {
            Vector3 puntoMirada = jugadorTransform.position + Vector3.up * 1.35f + offsetSacadaActual;
            Vector3 dir = (puntoMirada - globoOcular.position).normalized;
            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion rotObjetivo = Quaternion.LookRotation(dir, Vector3.up);
                globoOcular.rotation = Quaternion.Slerp(globoOcular.rotation, rotObjetivo, Time.deltaTime * 6.0f);
            }
        }

        // Parpadeo natural
        if (!parpadeando)
        {
            temporizadorParpadeo -= Time.deltaTime;
            if (temporizadorParpadeo <= 0f)
            {
                parpadeando = true;
                progresoParpadeo = 0f;
            }
        }
        else
        {
            progresoParpadeo += Time.deltaTime * 5.2f;
            float cierre = Mathf.Sin(Mathf.Clamp01(progresoParpadeo) * Mathf.PI);

            if (parpadoSuperior != null)
                parpadoSuperior.localRotation = Quaternion.Euler(Mathf.Lerp(-44f, 4f, cierre), 0f, 0f);
            if (parpadoInferior != null)
                parpadoInferior.localRotation = Quaternion.Euler(Mathf.Lerp(136f, 182f, cierre), 0f, 0f);

            if (progresoParpadeo >= 1f)
            {
                parpadeando = false;
                temporizadorParpadeo = Random.Range(3.5f, 7.0f);
            }
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < recursos.Count; i++)
        {
            if (recursos[i] != null) Destroy(recursos[i]);
        }
    }

    // Malla del globo ocular con cavidad pupilar hundida e iris concavo en 3D
    private static Mesh CrearMallaGloboConIrisConcavo(float radio, int segMeridianos, int segParalelos)
    {
        int cols = segMeridianos + 1;
        int filas = segParalelos + 1;

        Vector3[] verts = new Vector3[cols * filas];
        Vector2[] uvs = new Vector2[cols * filas];
        int[] tris = new int[segMeridianos * segParalelos * 6];

        float radPupila = ANGULO_PUPILA_DEG * Mathf.Deg2Rad;
        float radIris = ANGULO_IRIS_DEG * Mathf.Deg2Rad;
        float zLimbo = Mathf.Cos(radIris) * radio;

        for (int p = 0; p < filas; p++)
        {
            // Muestreo no lineal para concentrar muchos anillos en la zona del iris y pupila
            float tNorm = (float)p / segParalelos;
            float theta = Mathf.Pow(tNorm, 1.45f) * Mathf.PI;
            float sinT = Mathf.Sin(theta);
            float cosT = Mathf.Cos(theta);

            // Mapear theta a distancia radial UV (0 = centro pupila, 0.46 = borde iris, 0.98 = atras)
            float uRadio;
            if (theta <= radIris)
            {
                uRadio = (theta / radIris) * 0.46f;
            }
            else
            {
                uRadio = 0.46f + ((theta - radIris) / (Mathf.PI - radIris)) * 0.52f;
            }

            for (int m = 0; m < cols; m++)
            {
                float phi = ((float)m / segMeridianos) * Mathf.PI * 2f;
                float cosP = Mathf.Cos(phi);
                float sinP = Mathf.Sin(phi);

                Vector3 pos;
                if (theta < radPupila)
                {
                    // Cavidad pupilar hundida hacia dentro del ojo para paralaje 3D
                    float fPup = theta / radPupila;
                    float rXY = sinT * radio;
                    float zHundido = Mathf.Lerp(zLimbo - radio * 0.14f, zLimbo - radio * 0.055f, fPup * fPup);
                    pos = new Vector3(rXY * cosP, rXY * sinP, zHundido);
                }
                else if (theta < radIris)
                {
                    // Cuenco concavo del iris con leve relieve radial
                    float fIris = (theta - radPupila) / (radIris - radPupila);
                    float rXY = sinT * radio;
                    float relieve = Mathf.Sin(phi * 36f) * (radio * 0.003f) * Mathf.Sin(fIris * Mathf.PI);
                    float zCuenco = Mathf.Lerp(zLimbo - radio * 0.055f, zLimbo, Mathf.Pow(fIris, 0.85f)) + relieve;
                    pos = new Vector3(rXY * cosP, rXY * sinP, zCuenco);
                }
                else
                {
                    // Esfera perfecta de la esclerotica
                    pos = new Vector3(sinT * cosP * radio, sinT * sinP * radio, cosT * radio);
                }

                int idx = p * cols + m;
                verts[idx] = pos;
                uvs[idx] = new Vector2(0.5f + cosP * uRadio, 0.5f + sinP * uRadio);
            }
        }

        int t = 0;
        for (int p = 0; p < segParalelos; p++)
        {
            for (int m = 0; m < segMeridianos; m++)
            {
                int a = p * cols + m;
                int b = (p + 1) * cols + m;
                int c = (p + 1) * cols + (m + 1);
                int d = p * cols + (m + 1);

                tris[t++] = a; tris[t++] = b; tris[t++] = c;
                tris[t++] = a; tris[t++] = c; tris[t++] = d;
            }
        }

        Mesh mesh = new Mesh { name = "Malla_Globo_Iris_Concavo" };
        mesh.vertices = verts;
        mesh.uv = uvs;
        mesh.triangles = tris;
        mesh.RecalculateNormals();

        // Soldar normales en la costura del meridiano 0/360
        Vector3[] norms = mesh.normals;
        for (int p = 0; p < filas; p++)
        {
            int idxInicio = p * cols;
            int idxFin = p * cols + segMeridianos;
            Vector3 promedio = (norms[idxInicio] + norms[idxFin]).normalized;
            norms[idxInicio] = promedio;
            norms[idxFin] = promedio;
        }
        mesh.normals = norms;
        mesh.RecalculateBounds();
        return mesh;
    }

    // Domo corneal que sobresale suavemente encima del iris
    private static Mesh CrearDomoCornea(float radioEsfera, float anguloMaxDeg, int segMeridianos, int segAnillos)
    {
        float radMax = anguloMaxDeg * Mathf.Deg2Rad;
        int cols = segMeridianos + 1;
        int filas = segAnillos + 1;

        Vector3[] verts = new Vector3[cols * filas];
        int[] tris = new int[segMeridianos * segAnillos * 6];

        for (int a = 0; a < filas; a++)
        {
            float f = (float)a / segAnillos;
            float theta = f * radMax;
            float sinT = Mathf.Sin(theta);
            float cosT = Mathf.Cos(theta);

            // Protuberancia corneal en el centro que se funde con la esfera en el limbo
            float bulge = Mathf.Cos(f * Mathf.PI * 0.5f) * (radioEsfera * 0.048f);
            float rActual = radioEsfera + bulge;

            for (int m = 0; m < cols; m++)
            {
                float phi = ((float)m / segMeridianos) * Mathf.PI * 2f;
                verts[a * cols + m] = new Vector3(
                    sinT * Mathf.Cos(phi) * rActual,
                    sinT * Mathf.Sin(phi) * rActual,
                    cosT * rActual
                );
            }
        }

        int t = 0;
        for (int a = 0; a < segAnillos; a++)
        {
            for (int m = 0; m < segMeridianos; m++)
            {
                int i0 = a * cols + m;
                int i1 = (a + 1) * cols + m;
                int i2 = (a + 1) * cols + (m + 1);
                int i3 = a * cols + (m + 1);

                tris[t++] = i0; tris[t++] = i1; tris[t++] = i2;
                tris[t++] = i0; tris[t++] = i2; tris[t++] = i3;
            }
        }

        Mesh mesh = new Mesh { name = "Malla_Domo_Cornea" };
        mesh.vertices = verts;
        mesh.triangles = tris;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    // Parpado con capa exterior, borde grueso y capa interior
    private static Mesh CrearParpadoGrueso(float radioInterior, float radioExterior, int segMeridianos, int segParalelos)
    {
        int cols = segMeridianos + 1;
        int filas = segParalelos + 1;
        int offsetInt = cols * filas;

        Vector3[] verts = new Vector3[offsetInt * 2];
        List<int> tris = new List<int>();

        for (int p = 0; p < filas; p++)
        {
            float theta = ((float)p / segParalelos) * (Mathf.PI * 0.50f);
            float sinT = Mathf.Sin(theta);
            float cosT = Mathf.Cos(theta);

            for (int m = 0; m < cols; m++)
            {
                float phi = ((float)m / segMeridianos) * Mathf.PI * 2f;
                Vector3 dir = new Vector3(sinT * Mathf.Cos(phi), cosT, sinT * Mathf.Sin(phi));
                verts[p * cols + m] = dir * radioExterior;
                verts[offsetInt + p * cols + m] = dir * radioInterior;
            }
        }

        // Superficie exterior
        for (int p = 0; p < segParalelos; p++)
        {
            for (int m = 0; m < segMeridianos; m++)
            {
                int a = p * cols + m;
                int b = (p + 1) * cols + m;
                int c = (p + 1) * cols + (m + 1);
                int d = p * cols + (m + 1);

                tris.Add(a); tris.Add(c); tris.Add(b);
                tris.Add(a); tris.Add(d); tris.Add(c);
            }
        }

        // Superficie interior
        for (int p = 0; p < segParalelos; p++)
        {
            for (int m = 0; m < segMeridianos; m++)
            {
                int a = offsetInt + p * cols + m;
                int b = offsetInt + (p + 1) * cols + m;
                int c = offsetInt + (p + 1) * cols + (m + 1);
                int d = offsetInt + p * cols + (m + 1);

                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(a); tris.Add(c); tris.Add(d);
            }
        }

        // Borde carnoso que une exterior e interior en el margen del parpado
        int pBorde = segParalelos;
        for (int m = 0; m < segMeridianos; m++)
        {
            int e0 = pBorde * cols + m;
            int e1 = pBorde * cols + (m + 1);
            int i0 = offsetInt + pBorde * cols + m;
            int i1 = offsetInt + pBorde * cols + (m + 1);

            tris.Add(e0); tris.Add(e1); tris.Add(i1);
            tris.Add(e0); tris.Add(i1); tris.Add(i0);
        }

        Mesh mesh = new Mesh { name = "Malla_Parpado_Grueso" };
        mesh.vertices = verts;
        mesh.triangles = tris.ToArray();
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        return mesh;
    }

    private static Texture2D GenerarTexturaOjoUltraRealista(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, true);
        Color[] pix = new Color[tamano * tamano];
        float inv = 2f / tamano;

        // Deben coincidir exactamente con uRadio de CrearMallaGloboConIrisConcavo
        float rPupilaUV = (ANGULO_PUPILA_DEG / ANGULO_IRIS_DEG) * 0.46f; // ~0.151
        float rIrisUV = 0.46f;

        for (int y = 0; y < tamano; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < tamano; x++)
            {
                float nx = x * inv - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);

                if (r <= rPupilaUV)
                {
                    pix[y * tamano + x] = Color.black;
                    continue;
                }

                if (r <= rIrisUV)
                {
                    float tIris = (r - rPupilaUV) / (rIrisUV - rPupilaUV); // 0 en pupila, 1 en limbo

                    // 1. Pupillary ruff (borde oscuro dentado alrededor de la pupila)
                    float ruff = Mathf.SmoothStep(0.06f, 0.0f, tIris) * (0.7f + 0.3f * Mathf.Sin(ang * 32f));

                    // 2. Collarette dentado (anillo brillante a ~34% del iris)
                    float posCollarette = 0.34f + Mathf.Sin(ang * 17f + Mathf.PerlinNoise(nx * 14f, ny * 14f) * 3f) * 0.045f;
                    float distCollarette = Mathf.Abs(tIris - posCollarette);
                    float factorCollarette = Mathf.Exp(-distCollarette * distCollarette * 420f);

                    // 3. Fibras radiales del estroma multicapa
                    float ruidoAng = Mathf.PerlinNoise(Mathf.Cos(ang) * 4f + 2.1f, Mathf.Sin(ang) * 4f + 5.7f);
                    float fibraGruesa = Mathf.Sin(ang * 54f + ruidoAng * 5.2f) * 0.5f + 0.5f;
                    float fibraFina = Mathf.Cos(ang * 140f - r * 35f + ruidoAng * 3f) * 0.5f + 0.5f;
                    float estria = fibraGruesa * 0.62f + fibraFina * 0.38f;

                    // 4. Criptas de Fuchs (pequenas cavidades oscuras en la zona media)
                    float criptaNoise = Mathf.PerlinNoise(Mathf.Cos(ang) * 9f + tIris * 7f, Mathf.Sin(ang) * 9f - tIris * 5f);
                    float cripta = criptaNoise < 0.34f ? (0.34f - criptaNoise) * 2.2f : 0f;

                    // 5. Surcos de contraccion concentricos en la parte exterior
                    float surco = Mathf.Pow(Mathf.Sin(tIris * 26f) * 0.5f + 0.5f, 4f) * Mathf.SmoothStep(0.45f, 0.90f, tIris) * 0.32f;

                    // Paleta realista de iris avellana-dorado interior + azul-turquesa profundo exterior
                    Color oroPupilar = new Color(0.95f, 0.58f, 0.14f, 1f);
                    Color ambarCollarette = new Color(1.00f, 0.78f, 0.28f, 1f);
                    Color azulAceroMedio = new Color(0.14f, 0.44f, 0.54f, 1f);
                    Color azulProfundoBorde = new Color(0.07f, 0.20f, 0.28f, 1f);
                    Color limboOscuro = new Color(0.04f, 0.04f, 0.06f, 1f);

                    Color colIris = Color.Lerp(oroPupilar, azulAceroMedio, Mathf.SmoothStep(0.22f, 0.62f, tIris));
                    colIris = Color.Lerp(colIris, azulProfundoBorde, Mathf.SmoothStep(0.62f, 0.94f, tIris));
                    colIris = Color.Lerp(colIris, ambarCollarette, factorCollarette * 0.78f);

                    // Aplicar textura fibrosa, criptas y surcos
                    colIris *= (0.58f + 0.78f * estria);
                    colIris *= (1f - Mathf.Clamp01(cripta + surco));
                    colIris = Color.Lerp(colIris, Color.black, ruff * 0.85f);

                    // Anillo limbal suave en el borde exterior
                    float limbo = Mathf.SmoothStep(0.86f, 1.0f, tIris);
                    colIris = Color.Lerp(colIris, limboOscuro, limbo * 0.85f);
                    colIris.a = 1f;

                    pix[y * tamano + x] = colIris;
                }
                else
                {
                    // Esclerotica blanca humeda con tono rosado en la periferia
                    float tEsclera = Mathf.Clamp01((r - rIrisUV) / (1f - rIrisUV));
                    Color blancoPorcelana = new Color(0.97f, 0.95f, 0.93f, 1f);
                    Color rosadoConjuntiva = new Color(0.82f, 0.36f, 0.36f, 1f);

                    float moteado = (Mathf.PerlinNoise(nx * 8f + 1.5f, ny * 8f + 4.2f) - 0.5f) * 0.04f;
                    Color baseEsclera = Color.Lerp(blancoPorcelana, rosadoConjuntiva, Mathf.Pow(tEsclera, 1.85f) * 0.75f);
                    baseEsclera.r += moteado;
                    baseEsclera.g += moteado * 0.8f;
                    baseEsclera.b += moteado * 0.8f;
                    baseEsclera.a = 1f;

                    pix[y * tamano + x] = baseEsclera;
                }
            }
        }

        // Dibujar red realista de capilares sanguineos ramificados sobre la esclerotica
        DibujarCapilaresRamificados(pix, tamano, rIrisUV);

        tex.SetPixels(pix);
        tex.Apply();
        return tex;
    }

    private static void DibujarCapilaresRamificados(Color[] pix, int tamano, float rIrisUV)
    {
        System.Random rng = new System.Random(42719);
        int numVenasPrincipales = 26;

        for (int v = 0; v < numVenasPrincipales; v++)
        {
            float angInicio = ((float)v / numVenasPrincipales) * Mathf.PI * 2f + (float)(rng.NextDouble() - 0.5) * 0.18f;
            float radioInicio = 0.96f;
            float radioFin = rIrisUV + 0.025f + (float)rng.NextDouble() * 0.07f;

            TrazarRamaCapilar(
                pix, tamano,
                Mathf.Cos(angInicio) * radioInicio,
                Mathf.Sin(angInicio) * radioInicio,
                angInicio + Mathf.PI,
                radioFin,
                grosorInicial: 2.4f,
                profundidad: 0,
                rng: rng
            );
        }
    }

    private static void TrazarRamaCapilar(
        Color[] pix, int tamano,
        float xNorm, float yNorm,
        float anguloDir, float radioLimite,
        float grosorInicial, int profundidad, System.Random rng)
    {
        if (profundidad > 3) return;

        int pasos = profundidad == 0 ? 150 : 85;
        float pasoDist = 0.0036f;
        float curX = xNorm;
        float curY = yNorm;
        float curAng = anguloDir;

        Color rojoArterial = new Color(0.74f, 0.06f, 0.08f, 1f);
        Color rojoCapilarFino = new Color(0.84f, 0.18f, 0.20f, 1f);

        for (int s = 0; s < pasos; s++)
        {
            float progreso = (float)s / pasos;
            curAng += (float)(rng.NextDouble() - 0.5) * 0.26f;

            // Dirigir ligeramente hacia el centro sin invadir el iris
            float angAlCentro = Mathf.Atan2(-curY, -curX);
            curAng = Mathf.LerpAngle(curAng * Mathf.Rad2Deg, angAlCentro * Mathf.Rad2Deg, 0.06f) * Mathf.Deg2Rad;

            curX += Mathf.Cos(curAng) * pasoDist;
            curY += Mathf.Sin(curAng) * pasoDist;

            float rActual = Mathf.Sqrt(curX * curX + curY * curY);
            if (rActual <= radioLimite || rActual >= 0.99f) break;

            float grosor = Mathf.Lerp(grosorInicial, 0.65f, progreso);
            float opacidad = Mathf.Lerp(0.82f, 0.22f, progreso) * (profundidad == 0 ? 1f : 0.72f);
            Color colVena = Color.Lerp(rojoArterial, rojoCapilarFino, progreso);

            PintarPuntoSuave(pix, tamano, curX, curY, grosor, colVena, opacidad);

            // Bifurcacion organica
            if (s > 18 && s % 26 == 0 && rng.NextDouble() < 0.72)
            {
                float desvio = (rng.NextDouble() < 0.5 ? 1f : -1f) * (0.35f + (float)rng.NextDouble() * 0.35f);
                TrazarRamaCapilar(
                    pix, tamano,
                    curX, curY,
                    curAng + desvio,
                    radioLimite,
                    grosor * 0.68f,
                    profundidad + 1,
                    rng
                );
            }
        }
    }

    private static void PintarPuntoSuave(Color[] pix, int tamano, float xNorm, float yNorm, float radioPx, Color color, float alpha)
    {
        float pxCenter = (xNorm * 0.5f + 0.5f) * (tamano - 1);
        float pyCenter = (yNorm * 0.5f + 0.5f) * (tamano - 1);

        int rInt = Mathf.CeilToInt(radioPx + 1f);
        int xMin = Mathf.Max(0, Mathf.FloorToInt(pxCenter) - rInt);
        int xMax = Mathf.Min(tamano - 1, Mathf.CeilToInt(pxCenter) + rInt);
        int yMin = Mathf.Max(0, Mathf.FloorToInt(pyCenter) - rInt);
        int yMax = Mathf.Min(tamano - 1, Mathf.CeilToInt(pyCenter) + rInt);

        for (int y = yMin; y <= yMax; y++)
        {
            for (int x = xMin; x <= xMax; x++)
            {
                float dx = x - pxCenter;
                float dy = y - pyCenter;
                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                if (dist > radioPx + 1f) continue;

                float peso = Mathf.Clamp01(1f - (dist / (radioPx + 1f))) * alpha;
                int idx = y * tamano + x;
                pix[idx] = Color.Lerp(pix[idx], color, peso);
            }
        }
    }

    // Mascara emisiva sutil solo en el iris para que las fibras sean siempre nitidas
    private static Texture2D GenerarTexturaEmisivaIris(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        Color[] pix = new Color[tamano * tamano];
        float inv = 2f / tamano;

        float rPupilaUV = (ANGULO_PUPILA_DEG / ANGULO_IRIS_DEG) * 0.46f;
        float rIrisUV = 0.46f;

        for (int y = 0; y < tamano; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < tamano; x++)
            {
                float nx = x * inv - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);

                if (r > rPupilaUV && r < rIrisUV)
                {
                    float tIris = (r - rPupilaUV) / (rIrisUV - rPupilaUV);
                    float fibra = Mathf.Sin(ang * 54f) * 0.35f + 0.65f;
                    float bordeSuave = Mathf.Sin(tIris * Mathf.PI);

                    Color c = Color.Lerp(new Color(0.95f, 0.55f, 0.12f), new Color(0.15f, 0.50f, 0.62f), tIris);
                    pix[y * tamano + x] = c * (fibra * bordeSuave);
                }
                else
                {
                    pix[y * tamano + x] = Color.black;
                }
            }
        }

        tex.SetPixels(pix);
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerarNormalOjoUltraRealista(int tamano)
    {
        float[,] alt = new float[tamano, tamano];
        float inv = 2f / tamano;
        float rPupilaUV = (ANGULO_PUPILA_DEG / ANGULO_IRIS_DEG) * 0.46f;
        float rIrisUV = 0.46f;

        for (int y = 0; y < tamano; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < tamano; x++)
            {
                float nx = x * inv - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);

                if (r < rIrisUV && r > rPupilaUV)
                {
                    float tIris = (r - rPupilaUV) / (rIrisUV - rPupilaUV);
                    float estriaRadial = Mathf.Sin(ang * 54f) * 0.42f + Mathf.Cos(ang * 140f) * 0.22f;
                    float anilloCollarette = Mathf.Exp(-Mathf.Pow((tIris - 0.34f) * 14f, 2f)) * 0.55f;
                    alt[x, y] = estriaRadial + anilloCollarette;
                }
                else
                {
                    alt[x, y] = Mathf.PerlinNoise(nx * 22f + 3f, ny * 22f + 5f) * 0.14f;
                }
            }
        }

        Texture2D norm = new Texture2D(tamano, tamano, TextureFormat.RGBA32, true, true);
        Color[] pix = new Color[tamano * tamano];
        float fuerza = 2.6f;

        for (int y = 0; y < tamano; y++)
        {
            int ym = Mathf.Max(0, y - 1);
            int yp = Mathf.Min(tamano - 1, y + 1);
            for (int x = 0; x < tamano; x++)
            {
                int xm = Mathf.Max(0, x - 1);
                int xp = Mathf.Min(tamano - 1, x + 1);

                float dx = (alt[xp, y] - alt[xm, y]) * fuerza;
                float dy = (alt[x, yp] - alt[x, ym]) * fuerza;
                Vector3 n = new Vector3(-dx, -dy, 1f).normalized;
                pix[y * tamano + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
            }
        }

        norm.SetPixels(pix);
        norm.Apply();
        return norm;
    }
}