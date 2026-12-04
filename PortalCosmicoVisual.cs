using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class PortalCosmicoVisual : MonoBehaviour
{
    private Transform discoVortice;
    private Transform anilloExterno;
    private Transform anilloInterno;
    private Light luzPortal;

    private readonly List<Transform> fragmentosEstelares = new List<Transform>();
    private readonly List<float> velocidadesOrbita = new List<float>();
    private readonly List<float> radiosOrbita = new List<float>();
    private readonly List<float> fasesOrbita = new List<float>();

    private readonly List<UnityEngine.Object> recursosCreados = new List<UnityEngine.Object>();
    private float escalaObjetivo = 1f;
    private float progresoApertura = 0f;

    public void Inicializar(float radioPortal, bool reproducirSonidoAparicion)
    {
        escalaObjetivo = radioPortal;
        transform.localScale = Vector3.one * 0.02f;

        Texture2D texGalaxia = GenerarTexturaEspiralCosmica(512);
        recursosCreados.Add(texGalaxia);

        // Material Unlit HDR para el horizonte de sucesos intergalactico
        Shader shaderUnlit = Shader.Find("HDRP/Unlit");
        if (shaderUnlit == null) shaderUnlit = Shader.Find("Unlit/Texture");

        Material matVortice = new Material(shaderUnlit);
        matVortice.SetTexture("_UnlitColorMap", texGalaxia);
        matVortice.SetColor("_UnlitColor", new Color(1.65f, 0.75f, 2.60f, 1f));
        matVortice.SetFloat("_DoubleSidedEnable", 1f);
        HDMaterial.ValidateMaterial(matVortice);
        recursosCreados.Add(matVortice);

        Material matAnilloVioleta = CrearMaterialEmisivoHDR(new Color(0.55f, 0.12f, 0.95f), new Color(2.4f, 0.45f, 4.2f));
        Material matAnilloCian = CrearMaterialEmisivoHDR(new Color(0.15f, 0.85f, 1.00f), new Color(0.5f, 2.8f, 3.8f));
        Material matEstrella = CrearMaterialEmisivoHDR(new Color(1.00f, 0.92f, 0.70f), new Color(3.5f, 2.8f, 1.8f));

        // 1. Disco central del vortice intergalactico (doble cara)
        GameObject discoObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        discoObj.name = "Horizonte_Sucesos_Galactico";
        discoObj.transform.SetParent(transform, false);
        discoObj.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
        discoObj.transform.localScale = new Vector3(1.85f, 0.012f, 1.85f);
        Destroy(discoObj.GetComponent<Collider>());
        MeshRenderer mrDisco = discoObj.GetComponent<MeshRenderer>();
        mrDisco.sharedMaterial = matVortice;
        mrDisco.shadowCastingMode = ShadowCastingMode.Off;
        discoVortice = discoObj.transform;

        // 2. Anillos de acrecion toroidales procedurales
        anilloExterno = CrearAnilloProcedural("Anillo_Acrecion_Externo", 1.02f, 0.055f, 48, matAnilloVioleta);
        anilloInterno = CrearAnilloProcedural("Anillo_Acrecion_Interno", 0.86f, 0.035f, 48, matAnilloCian);

        // 3. Fragmentos cosmicos y estrellas orbitando el portal
        for (int i = 0; i < 26; i++)
        {
            GameObject estrella = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            estrella.name = $"Estrella_Orbita_{i}";
            estrella.transform.SetParent(transform, false);
            Destroy(estrella.GetComponent<Collider>());

            float tam = Random.Range(0.022f, 0.055f);
            estrella.transform.localScale = new Vector3(tam, tam, tam * 1.8f);
            MeshRenderer mrEst = estrella.GetComponent<MeshRenderer>();
            mrEst.sharedMaterial = (i % 3 == 0) ? matAnilloCian : matEstrella;
            mrEst.shadowCastingMode = ShadowCastingMode.Off;

            fragmentosEstelares.Add(estrella.transform);
            radiosOrbita.Add(Random.Range(0.45f, 1.32f));
            velocidadesOrbita.Add(Random.Range(1.2f, 3.4f) * (i % 2 == 0 ? 1f : -1f));
            fasesOrbita.Add(Random.Range(0f, Mathf.PI * 2f));
        }

        // 4. Luz HDRP del portal
        GameObject luzObj = new GameObject("Luz_Portal_Intergalactico");
        luzObj.transform.SetParent(transform, false);
        luzObj.transform.localPosition = Vector3.zero;
        luzPortal = luzObj.AddComponent<Light>();
        luzPortal.type = LightType.Point;
        luzPortal.color = new Color(0.68f, 0.32f, 1.0f);
        luzPortal.intensity = 1400f;
        luzPortal.range = 7.5f;
        HDAdditionalLightData hdLuz = luzObj.AddComponent<HDAdditionalLightData>();
        hdLuz.EnableShadows(false);

        // 5. Audio cosmico ambiental sintetizado
        AudioSource src = gameObject.AddComponent<AudioSource>();
        src.spatialBlend = 0.85f;
        src.minDistance = 1.5f;
        src.maxDistance = 14f;
        src.loop = true;
        src.volume = 0.04f;
        AudioClip clipHum = GenerarZumbidoCosmico();
        recursosCreados.Add(clipHum);
        src.clip = clipHum;
        src.Play();

        if (reproducirSonidoAparicion)
        {
            AudioClip clipApertura = GenerarSonidoAperturaPortal();
            recursosCreados.Add(clipApertura);
            src.PlayOneShot(clipApertura, 0.14f);
        }
    }

    void Update()
    {
        if (progresoApertura < 1f)
        {
            progresoApertura = Mathf.MoveTowards(progresoApertura, 1f, Time.deltaTime * 1.35f);
            float ease = 1f - Mathf.Pow(1f - progresoApertura, 3f);
            transform.localScale = Vector3.one * (escalaObjetivo * ease);
        }

        if (discoVortice != null)
        {
            discoVortice.Rotate(Vector3.up, 68f * Time.deltaTime, Space.Self);
        }

        if (anilloExterno != null)
        {
            anilloExterno.localRotation = Quaternion.Euler(
                Mathf.Sin(Time.time * 1.4f) * 18f,
                Mathf.Cos(Time.time * 1.1f) * 18f,
                Time.time * 52f
            );
        }

        if (anilloInterno != null)
        {
            anilloInterno.localRotation = Quaternion.Euler(
                Mathf.Cos(Time.time * 1.7f) * 24f,
                Mathf.Sin(Time.time * 1.5f) * 24f,
                -Time.time * 88f
            );
        }

        for (int i = 0; i < fragmentosEstelares.Count; i++)
        {
            Transform est = fragmentosEstelares[i];
            if (est == null) continue;

            float ang = fasesOrbita[i] + Time.time * velocidadesOrbita[i];
            float r = radiosOrbita[i] * (0.88f + 0.12f * Mathf.Sin(Time.time * 2.5f + i));
            float zEspiral = Mathf.Sin(ang * 2f + i) * 0.22f;

            est.localPosition = new Vector3(Mathf.Cos(ang) * r, Mathf.Sin(ang) * r, zEspiral);
            est.Rotate(Vector3.one * (140f * Time.deltaTime));
        }

        if (luzPortal != null)
        {
            luzPortal.intensity = 1350f + Mathf.Sin(Time.time * 4.2f) * 350f;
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

    private Transform CrearAnilloProcedural(string nombre, float radioMayor, float radioMenor, int segmentos, Material mat)
    {
        int ladosTubo = 10;
        List<Vector3> verts = new List<Vector3>();
        List<int> tris = new List<int>();

        for (int i = 0; i <= segmentos; i++)
        {
            float u = (float)i / segmentos * Mathf.PI * 2f;
            Vector3 centroTubo = new Vector3(Mathf.Cos(u) * radioMayor, Mathf.Sin(u) * radioMayor, 0f);
            Vector3 dirRadial = new Vector3(Mathf.Cos(u), Mathf.Sin(u), 0f);

            for (int j = 0; j <= ladosTubo; j++)
            {
                float v = (float)j / ladosTubo * Mathf.PI * 2f;
                Vector3 offset = dirRadial * (Mathf.Cos(v) * radioMenor) + Vector3.forward * (Mathf.Sin(v) * radioMenor);
                verts.Add(centroTubo + offset);
            }
        }

        int stride = ladosTubo + 1;
        for (int i = 0; i < segmentos; i++)
        {
            for (int j = 0; j < ladosTubo; j++)
            {
                int a = i * stride + j;
                int b = (i + 1) * stride + j;
                int c = (i + 1) * stride + (j + 1);
                int d = i * stride + (j + 1);

                tris.Add(a); tris.Add(b); tris.Add(c);
                tris.Add(a); tris.Add(c); tris.Add(d);
            }
        }

        Mesh mesh = new Mesh { name = nombre };
        mesh.SetVertices(verts);
        mesh.SetTriangles(tris, 0);
        mesh.RecalculateNormals();
        recursosCreados.Add(mesh);

        GameObject go = new GameObject(nombre);
        go.transform.SetParent(transform, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh;
        MeshRenderer mr = go.AddComponent<MeshRenderer>();
        mr.sharedMaterial = mat;
        mr.shadowCastingMode = ShadowCastingMode.Off;

        return go.transform;
    }

    private Material CrearMaterialEmisivoHDR(Color baseColor, Color emisivoHDR)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", baseColor);
        mat.SetFloat("_Smoothness", 0.9f);
        mat.SetColor("_EmissiveColor", emisivoHDR);
        mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
        HDMaterial.ValidateMaterial(mat);
        recursosCreados.Add(mat);
        return mat;
    }

    private static Texture2D GenerarTexturaEspiralCosmica(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, false);
        Color[] pixeles = new Color[tamano * tamano];
        float inv = 2f / tamano;

        for (int y = 0; y < tamano; y++)
        {
            float ny = y * inv - 1f;
            for (int x = 0; x < tamano; x++)
            {
                float nx = x * inv - 1f;
                float r = Mathf.Sqrt(nx * nx + ny * ny);
                float ang = Mathf.Atan2(ny, nx);

                float brazos = Mathf.Sin(ang * 3f + r * 11f);
                float nebulosa = Mathf.PerlinNoise(nx * 2.8f + 4.1f, ny * 2.8f + 7.3f);
                float estrella = Mathf.PerlinNoise(nx * 18f + 1.7f, ny * 18f + 9.2f);
                float chispa = estrella > 0.83f ? (estrella - 0.83f) * 6f : 0f;

                float nucleo = Mathf.Exp(-r * r * 7.5f);
                float borde = Mathf.Clamp01(1f - Mathf.Pow(r, 2.4f));

                Color profundo = new Color(0.04f, 0.01f, 0.12f, 1f);
                Color violeta = new Color(0.58f, 0.14f, 0.96f, 1f);
                Color cian = new Color(0.14f, 0.86f, 1.00f, 1f);
                Color blancoNucleo = new Color(1.00f, 0.95f, 1.00f, 1f);

                float mezclaEspiral = Mathf.Clamp01(brazos * 0.5f + 0.5f) * nebulosa;
                Color c = Color.Lerp(profundo, violeta, mezclaEspiral * 1.15f);
                c = Color.Lerp(c, cian, Mathf.Clamp01((1f - brazos) * 0.45f * nebulosa));
                c += blancoNucleo * (nucleo * 0.95f + chispa);
                c *= borde;
                c.a = 1f;

                pixeles[y * tamano + x] = c;
            }
        }

        tex.SetPixels(pixeles);
        tex.Apply();
        return tex;
    }

    private static AudioClip GenerarZumbidoCosmico()
    {
        int sr = 44100;
        float dur = 2.0f;
        int n = Mathf.CeilToInt(sr * dur);
        float[] data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float lfo = 0.75f + 0.25f * Mathf.Sin(2f * Mathf.PI * 0.5f * t);
            float onda = Mathf.Sin(2f * Mathf.PI * 65.41f * t) * 0.55f
                       + Mathf.Sin(2f * Mathf.PI * 98.00f * t) * 0.30f
                       + Mathf.Sin(2f * Mathf.PI * 196.00f * t) * 0.15f;
            data[i] = onda * lfo * 0.35f;
        }

        AudioClip clip = AudioClip.Create("Zumbido_Portal_Cosmico", n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }

    private static AudioClip GenerarSonidoAperturaPortal()
    {
        int sr = 44100;
        float dur = 1.1f;
        int n = Mathf.CeilToInt(sr * dur);
        float[] data = new float[n];

        for (int i = 0; i < n; i++)
        {
            float t = (float)i / sr;
            float p = t / dur;
            float freq = Mathf.Lerp(90f, 540f, p * p);
            float env = Mathf.Sin(p * Mathf.PI);
            data[i] = (Mathf.Sin(2f * Mathf.PI * freq * t) + 0.4f * Mathf.Sin(2f * Mathf.PI * (freq * 1.5f) * t)) * env * 0.45f;
        }

        AudioClip clip = AudioClip.Create("Apertura_Portal_Cosmico", n, 1, sr, false);
        clip.SetData(data, 0);
        return clip;
    }
}