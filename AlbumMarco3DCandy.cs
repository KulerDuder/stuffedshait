using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class AlbumMarco3DCandy
{
    private readonly GameObject marco3DCandyObj;
    private readonly Material matCandy3D;
    private readonly Texture2D texturaCandyPastel;

    public AlbumMarco3DCandy(Transform padre)
    {
        texturaCandyPastel = CrearTexturaCandyPastelBrillante();

        marco3DCandyObj = new GameObject("Marco_3D_Candy_Cilindrico");
        marco3DCandyObj.transform.SetParent(padre);

        matCandy3D = CrearMaterialCandy3DHDRP(texturaCandyPastel);

        float medioAncho = 0.778f;
        float medioAlto = 0.466f;
        float radioCilindro = 0.028f;

        CrearBarraCilindrica("Barra_Superior", new Vector3(0f, medioAlto, 0f), Quaternion.Euler(0f, 0f, 90f),
            new Vector3(radioCilindro * 2f, medioAncho, radioCilindro * 2f), new Vector2(1f, 14f));

        CrearBarraCilindrica("Barra_Inferior", new Vector3(0f, -medioAlto, 0f), Quaternion.Euler(0f, 0f, 90f),
            new Vector3(radioCilindro * 2f, medioAncho, radioCilindro * 2f), new Vector2(1f, 14f));

        CrearBarraCilindrica("Barra_Izquierda", new Vector3(-medioAncho, 0f, 0f), Quaternion.identity,
            new Vector3(radioCilindro * 2f, medioAlto, radioCilindro * 2f), new Vector2(1f, 8.5f));

        CrearBarraCilindrica("Barra_Derecha", new Vector3(medioAncho, 0f, 0f), Quaternion.identity,
            new Vector3(radioCilindro * 2f, medioAlto, radioCilindro * 2f), new Vector2(1f, 8.5f));

        Vector3[] esquinas = new Vector3[]
        {
            new Vector3(-medioAncho,  medioAlto, 0f),
            new Vector3( medioAncho,  medioAlto, 0f),
            new Vector3(-medioAncho, -medioAlto, 0f),
            new Vector3( medioAncho, -medioAlto, 0f)
        };

        for (int i = 0; i < esquinas.Length; i++)
        {
            GameObject esfera = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            esfera.name = $"Esquina_Candy_{i}";
            esfera.transform.SetParent(marco3DCandyObj.transform, false);
            esfera.transform.localPosition = esquinas[i];
            esfera.transform.localScale = Vector3.one * (radioCilindro * 2.15f);
            Object.Destroy(esfera.GetComponent<Collider>());

            MeshRenderer mr = esfera.GetComponent<MeshRenderer>();
            mr.sharedMaterial = matCandy3D;
            mr.shadowCastingMode = ShadowCastingMode.Off;
            mr.receiveShadows = false;
        }

        GameObject luzObj = new GameObject("Luz_Brillo_Candy_3D");
        luzObj.transform.SetParent(marco3DCandyObj.transform, false);
        luzObj.transform.localPosition = new Vector3(0f, 0.15f, -0.45f);

        Light luz = luzObj.AddComponent<Light>();
        luz.type = LightType.Point;
        luz.color = new Color(1f, 0.97f, 0.99f);
        luz.intensity = 420f;
        luz.range = 3.0f;
        luz.shadows = LightShadows.None;

        HDAdditionalLightData hdLight = luzObj.AddComponent<HDAdditionalLightData>();
        hdLight.EnableShadows(false);

        marco3DCandyObj.SetActive(false);
    }

    public void EstablecerActivo(bool activo)
    {
        if (marco3DCandyObj != null)
        {
            marco3DCandyObj.SetActive(activo);
        }
    }

    public void SincronizarConCamara(Camera cam)
    {
        if (cam == null || marco3DCandyObj == null) return;

        float distancia = Mathf.Max(cam.nearClipPlane + 0.35f, 0.65f);
        float alturaFrustum = 2.0f * distancia * Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);
        float factorEscala = alturaFrustum / 1.08f;

        marco3DCandyObj.transform.position = cam.transform.position + cam.transform.forward * distancia;
        marco3DCandyObj.transform.rotation = cam.transform.rotation;
        marco3DCandyObj.transform.localScale = Vector3.one * factorEscala;
    }

    void CrearBarraCilindrica(string nombre, Vector3 posLocal, Quaternion rotLocal, Vector3 escalaLocal, Vector2 tilingUV)
    {
        GameObject cil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cil.name = nombre;
        cil.transform.SetParent(marco3DCandyObj.transform, false);
        cil.transform.localPosition = posLocal;
        cil.transform.localRotation = rotLocal;
        cil.transform.localScale = escalaLocal;
        Object.Destroy(cil.GetComponent<Collider>());

        Material matInstancia = new Material(matCandy3D);
        matInstancia.SetTextureScale("_BaseColorMap", tilingUV);
        matInstancia.SetTextureScale("_MainTex", tilingUV);
        matInstancia.SetTextureScale("_EmissiveColorMap", tilingUV);
        HDMaterial.ValidateMaterial(matInstancia);

        MeshRenderer mr = cil.GetComponent<MeshRenderer>();
        mr.material = matInstancia;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    Material CrearMaterialCandy3DHDRP(Texture2D textura)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BaseColorMap", textura);
        mat.SetTexture("_MainTex", textura);
        mat.SetFloat("_Smoothness", 0.95f);
        mat.SetFloat("_Metallic", 0.02f);

        mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
        mat.SetTexture("_EmissiveColorMap", textura);
        mat.SetColor("_EmissiveColor", Color.white * 3.2f);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;

        HDMaterial.ValidateMaterial(mat);
        return mat;
    }

    Texture2D CrearTexturaCandyPastelBrillante()
    {
        int res = 256;
        Texture2D tex = new Texture2D(res, res, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Repeat;
        tex.filterMode = FilterMode.Bilinear;

        Color[] pastelBrillante = new Color[]
        {
            new Color(1.00f, 0.56f, 0.74f),
            new Color(1.00f, 0.76f, 0.52f),
            new Color(1.00f, 0.95f, 0.54f),
            new Color(0.54f, 0.98f, 0.78f),
            new Color(0.56f, 0.86f, 1.00f),
            new Color(0.82f, 0.64f, 1.00f)
        };

        Color blancoGlaseado = new Color(1.00f, 0.99f, 1.00f, 1f);

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res;
                float v = (float)y / res;

                float faseEspiral = (u + v) * 6f;
                int indiceColor = Mathf.FloorToInt(faseEspiral) % pastelBrillante.Length;
                if (indiceColor < 0) indiceColor += pastelBrillante.Length;

                float subCiclo = faseEspiral - Mathf.Floor(faseEspiral);
                float mezclaBlanco = Mathf.SmoothStep(0.46f, 0.52f, subCiclo) * (1f - Mathf.SmoothStep(0.94f, 1.00f, subCiclo));
                Color baseColor = Color.Lerp(pastelBrillante[indiceColor], blancoGlaseado, mezclaBlanco);

                float nacar = (Mathf.PerlinNoise((u + v) * 36f, (u - v) * 10f) - 0.5f) * 0.05f;

                Color finalCol = new Color(
                    Mathf.Clamp01(baseColor.r + nacar),
                    Mathf.Clamp01(baseColor.g + nacar),
                    Mathf.Clamp01(baseColor.b + nacar),
                    1f
                );

                tex.SetPixel(x, y, finalCol);
            }
        }

        tex.Apply();
        return tex;
    }
}