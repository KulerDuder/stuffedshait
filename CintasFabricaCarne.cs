using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class CintasFabricaCarne : MonoBehaviour
{
    public class CajaCirculante
    {
        public GameObject raiz;
        public Transform puntoInteriorCarne;
        public int indiceCinta;
        public float progreso; // -0.5 a +0.5 a lo largo de la cinta
        public int trozosCarneDentro;
    }

    private class CintaTransportadora
    {
        public Transform raiz;
        public float largo;
        public float ancho;
        public float velocidad;
        public float intervaloSpawn;
        public float temporizadorSpawn;
        public bool interactivaJugador;
        public readonly List<Transform> rodillos = new List<Transform>();
    }

    private readonly List<CintaTransportadora> cintas = new List<CintaTransportadora>();
    private readonly List<CajaCirculante> cajas = new List<CajaCirculante>();
    private readonly List<UnityEngine.Object> recursos = new List<UnityEngine.Object>();

    private Material matBandaCinta;
    private Material matMetalIndustrial;
    private Material matCajaCarton;
    private Material matCarneCruda;
    private Material matSacoArpillera;

    private float desplazamientoUV = 0f;

    public Transform PuntoSacoCarne { get; private set; }
    public Material MaterialCarneCruda => matCarneCruda;

    public void ConstruirSistemaCintas(float tamanoSala, float alturaSala)
    {
        Texture2D texBanda = GenerarTexturaBandaCinta(256);
        Texture2D texCarne = GenerarTexturaCarneMarmoleada(256);
        recursos.Add(texBanda);
        recursos.Add(texCarne);

        Shader shaderLit = Shader.Find("HDRP/Lit");
        if (shaderLit == null) shaderLit = Shader.Find("Standard");

        matBandaCinta = new Material(shaderLit);
        matBandaCinta.SetTexture("_BaseColorMap", texBanda);
        matBandaCinta.SetColor("_BaseColor", Color.white);
        matBandaCinta.SetFloat("_Smoothness", 0.45f);
        matBandaCinta.SetFloat("_Metallic", 0.15f);
        HDMaterial.ValidateMaterial(matBandaCinta);
        recursos.Add(matBandaCinta);

        matMetalIndustrial = new Material(shaderLit);
        matMetalIndustrial.SetColor("_BaseColor", new Color(0.24f, 0.21f, 0.22f, 1f));
        matMetalIndustrial.SetFloat("_Smoothness", 0.62f);
        matMetalIndustrial.SetFloat("_Metallic", 0.78f);
        HDMaterial.ValidateMaterial(matMetalIndustrial);
        recursos.Add(matMetalIndustrial);

        matCajaCarton = new Material(shaderLit);
        matCajaCarton.SetColor("_BaseColor", new Color(0.76f, 0.58f, 0.36f, 1f));
        matCajaCarton.SetFloat("_Smoothness", 0.20f);
        matCajaCarton.SetFloat("_Metallic", 0.0f);
        HDMaterial.ValidateMaterial(matCajaCarton);
        recursos.Add(matCajaCarton);

        matCarneCruda = new Material(shaderLit);
        matCarneCruda.SetTexture("_BaseColorMap", texCarne);
        matCarneCruda.SetColor("_BaseColor", new Color(0.95f, 0.26f, 0.26f, 1f));
        matCarneCruda.SetFloat("_Smoothness", 0.88f);
        matCarneCruda.SetColor("_EmissiveColor", new Color(0.14f, 0.01f, 0.01f));
        matCarneCruda.EnableKeyword("_EMISSIVE_COLOR_MAP");
        HDMaterial.ValidateMaterial(matCarneCruda);
        recursos.Add(matCarneCruda);

        matSacoArpillera = new Material(shaderLit);
        matSacoArpillera.SetColor("_BaseColor", new Color(0.54f, 0.42f, 0.26f, 1f));
        matSacoArpillera.SetFloat("_Smoothness", 0.18f);
        HDMaterial.ValidateMaterial(matSacoArpillera);
        recursos.Add(matSacoArpillera);

        float mitad = tamanoSala * 0.5f;

        // 1. CINTA PRINCIPAL INTERACTIVA CERCA DEL JUGADOR (a la altura de la cintura, cruzando frente al spawn)
        ConstruirCinta(
            "Cinta_Principal_Jugador",
            new Vector3(0f, 0.88f, -4.1f),
            Quaternion.Euler(0f, 90f, 0f),
            largo: tamanoSala - 0.8f,
            ancho: 0.92f,
            velocidad: 1.55f,
            intervaloSpawn: 3.1f,
            interactiva: true,
            conPatasAlSuelo: true
        );

        // 2. CINTAS DE FABRICA SECUNDARIAS CIRCULANDO POR EL RESTO DE LA SALA
        ConstruirCinta(
            "Cinta_Fabrica_Norte_Alta",
            new Vector3(0f, 3.35f, mitad - 2.6f),
            Quaternion.Euler(0f, -90f, 0f),
            largo: tamanoSala - 0.8f,
            ancho: 0.88f,
            velocidad: 2.10f,
            intervaloSpawn: 2.5f,
            interactiva: false,
            conPatasAlSuelo: false
        );

        ConstruirCinta(
            "Cinta_Fabrica_Oeste_Media",
            new Vector3(-mitad + 2.4f, 2.05f, 0f),
            Quaternion.identity,
            largo: tamanoSala - 0.8f,
            ancho: 0.85f,
            velocidad: 1.85f,
            intervaloSpawn: 2.8f,
            interactiva: false,
            conPatasAlSuelo: true
        );

        ConstruirCinta(
            "Cinta_Fabrica_Este_Media",
            new Vector3(mitad - 2.4f, 2.45f, 0f),
            Quaternion.Euler(0f, 180f, 0f),
            largo: tamanoSala - 0.8f,
            ancho: 0.85f,
            velocidad: 1.95f,
            intervaloSpawn: 2.7f,
            interactiva: false,
            conPatasAlSuelo: true
        );

        // Pre-poblar cajas iniciales para que ya esten circulando al entrar en la sala
        for (int c = 0; c < cintas.Count; c++)
        {
            for (int k = 0; k < 4; k++)
            {
                float pInicial = -0.38f + k * 0.24f;
                SpawnCajaEnCinta(c, pInicial);
            }
        }

        // 3. SACO DE CARNE JUNTO A LA CINTA DEL JUGADOR
        ConstruirSacoDeCarne(new Vector3(-2.15f, 0f, -5.55f));
    }

    private void ConstruirCinta(
        string nombre, Vector3 posLocal, Quaternion rotLocal,
        float largo, float ancho, float velocidad, float intervaloSpawn,
        bool interactiva, bool conPatasAlSuelo)
    {
        GameObject raizObj = new GameObject(nombre);
        raizObj.transform.SetParent(transform, false);
        raizObj.transform.localPosition = posLocal;
        raizObj.transform.localRotation = rotLocal;

        CintaTransportadora cinta = new CintaTransportadora
        {
            raiz = raizObj.transform,
            largo = largo,
            ancho = ancho,
            velocidad = velocidad,
            intervaloSpawn = intervaloSpawn,
            temporizadorSpawn = intervaloSpawn * 0.5f,
            interactivaJugador = interactiva
        };

        // Superficie movil de la banda
        GameObject banda = GameObject.CreatePrimitive(PrimitiveType.Cube);
        banda.name = "Banda_Movil";
        banda.transform.SetParent(raizObj.transform, false);
        banda.transform.localPosition = Vector3.zero;
        banda.transform.localScale = new Vector3(ancho, 0.08f, largo);
        banda.GetComponent<MeshRenderer>().sharedMaterial = matBandaCinta;

        // Railes laterales metalicos
        float offsetRail = ancho * 0.5f + 0.04f;
        CrearPiezaCinta("Rail_Izq", raizObj.transform, new Vector3(-offsetRail, 0.02f, 0f), new Vector3(0.07f, 0.16f, largo), matMetalIndustrial);
        CrearPiezaCinta("Rail_Der", raizObj.transform, new Vector3(offsetRail, 0.02f, 0f), new Vector3(0.07f, 0.16f, largo), matMetalIndustrial);

        // Bocas/tuneles organicos en los extremos donde entran y salen las cajas
        CrearPiezaCinta("Boca_Entrada", raizObj.transform, new Vector3(0f, 0.28f, -largo * 0.5f + 0.15f), new Vector3(ancho + 0.45f, 0.75f, 0.35f), matMetalIndustrial);
        CrearPiezaCinta("Boca_Salida", raizObj.transform, new Vector3(0f, 0.28f, largo * 0.5f - 0.15f), new Vector3(ancho + 0.45f, 0.75f, 0.35f), matMetalIndustrial);

        // Rodillos giratorios bajo la cinta
        int numRodillos = Mathf.FloorToInt(largo / 1.1f);
        for (int i = 0; i <= numRodillos; i++)
        {
            float z = -largo * 0.5f + 0.4f + i * ((largo - 0.8f) / Mathf.Max(1, numRodillos));
            GameObject rodillo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            rodillo.name = $"Rodillo_{i}";
            rodillo.transform.SetParent(raizObj.transform, false);
            rodillo.transform.localPosition = new Vector3(0f, -0.05f, z);
            rodillo.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            rodillo.transform.localScale = new Vector3(0.09f, ancho * 0.52f, 0.09f);
            Destroy(rodillo.GetComponent<Collider>());
            rodillo.GetComponent<MeshRenderer>().sharedMaterial = matMetalIndustrial;
            cinta.rodillos.Add(rodillo.transform);
        }

        // Patas industriales hasta el suelo
        if (conPatasAlSuelo && posLocal.y > 0.2f)
        {
            float altoPata = posLocal.y;
            int numParesPatas = 5;
            for (int i = 0; i < numParesPatas; i++)
            {
                float z = Mathf.Lerp(-largo * 0.42f, largo * 0.42f, (float)i / (numParesPatas - 1));
                CrearPiezaCinta($"Pata_I_{i}", raizObj.transform, new Vector3(-offsetRail, -altoPata * 0.5f, z), new Vector3(0.08f, altoPata, 0.08f), matMetalIndustrial);
                CrearPiezaCinta($"Pata_D_{i}", raizObj.transform, new Vector3(offsetRail, -altoPata * 0.5f, z), new Vector3(0.08f, altoPata, 0.08f), matMetalIndustrial);
            }
        }

        cintas.Add(cinta);
    }

    private void ConstruirSacoDeCarne(Vector3 posLocal)
    {
        GameObject sacoRoot = new GameObject("Saco_De_Carne");
        sacoRoot.transform.SetParent(transform, false);
        sacoRoot.transform.localPosition = posLocal;
        PuntoSacoCarne = sacoRoot.transform;

        // Cuerpo abombado del saco de arpillera
        GameObject cuerpoSaco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cuerpoSaco.name = "Cuerpo_Saco";
        cuerpoSaco.transform.SetParent(sacoRoot.transform, false);
        cuerpoSaco.transform.localPosition = new Vector3(0f, 0.46f, 0f);
        cuerpoSaco.transform.localScale = new Vector3(0.86f, 0.46f, 0.86f);
        cuerpoSaco.GetComponent<MeshRenderer>().sharedMaterial = matSacoArpillera;

        // Borde superior enrollado del saco abierto
        GameObject bordeSaco = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        bordeSaco.name = "Borde_Saco";
        bordeSaco.transform.SetParent(sacoRoot.transform, false);
        bordeSaco.transform.localPosition = new Vector3(0f, 0.90f, 0f);
        bordeSaco.transform.localScale = new Vector3(0.92f, 0.06f, 0.92f);
        Destroy(bordeSaco.GetComponent<Collider>());
        bordeSaco.GetComponent<MeshRenderer>().sharedMaterial = matSacoArpillera;

        // Monton de trozos brillantes de carne cruda asomando arriba
        Vector3[] offsetsTrozos = {
            new Vector3(0f, 0.93f, 0f),
            new Vector3(-0.18f, 0.91f, 0.14f),
            new Vector3(0.19f, 0.90f, 0.12f),
            new Vector3(-0.14f, 0.91f, -0.17f),
            new Vector3(0.16f, 0.92f, -0.15f)
        };

        for (int i = 0; i < offsetsTrozos.Length; i++)
        {
            GameObject trozo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            trozo.name = $"Carne_Muestra_{i}";
            trozo.transform.SetParent(sacoRoot.transform, false);
            trozo.transform.localPosition = offsetsTrozos[i];
            trozo.transform.localRotation = Quaternion.Euler(i * 25f, i * 47f, i * 19f);
            trozo.transform.localScale = new Vector3(0.34f, 0.22f, 0.28f);
            Destroy(trozo.GetComponent<Collider>());
            trozo.GetComponent<MeshRenderer>().sharedMaterial = matCarneCruda;
        }

        // Letrero flotante claro sobre el saco
        GameObject cartelObj = new GameObject("Cartel_Saco_Carne");
        cartelObj.transform.SetParent(sacoRoot.transform, false);
        cartelObj.transform.localPosition = new Vector3(0f, 1.45f, 0f);
        cartelObj.transform.localScale = new Vector3(0.022f, 0.022f, 0.022f);

        TextMesh txt = cartelObj.AddComponent<TextMesh>();
        txt.text = "SACO DE CARNE\n[E / CLIC] COGER";
        txt.fontSize = 36;
        txt.fontStyle = FontStyle.Bold;
        txt.alignment = TextAlignment.Center;
        txt.anchor = TextAnchor.MiddleCenter;
        txt.color = new Color(1.0f, 0.86f, 0.42f);
    }

    void Update()
    {
        desplazamientoUV = (desplazamientoUV + Time.deltaTime * 0.65f) % 10f;
        if (matBandaCinta != null)
        {
            matBandaCinta.SetTextureOffset("_BaseColorMap", new Vector2(0f, -desplazamientoUV));
        }

        // Actualizar cintas, rodillos y spawn de nuevas cajas
        for (int c = 0; c < cintas.Count; c++)
        {
            CintaTransportadora cinta = cintas[c];

            for (int r = 0; r < cinta.rodillos.Count; r++)
            {
                if (cinta.rodillos[r] != null)
                {
                    cinta.rodillos[r].Rotate(Vector3.up, cinta.velocidad * 180f * Time.deltaTime, Space.Self);
                }
            }

            cinta.temporizadorSpawn -= Time.deltaTime;
            if (cinta.temporizadorSpawn <= 0f)
            {
                cinta.temporizadorSpawn = cinta.intervaloSpawn;
                SpawnCajaEnCinta(c, -0.48f);
            }
        }

        // Mover todas las cajas a lo largo de sus cintas
        for (int i = cajas.Count - 1; i >= 0; i--)
        {
            CajaCirculante caja = cajas[i];
            if (caja.raiz == null)
            {
                cajas.RemoveAt(i);
                continue;
            }

            CintaTransportadora cinta = cintas[caja.indiceCinta];
            caja.progreso += (cinta.velocidad / cinta.largo) * Time.deltaTime;

            if (caja.progreso >= 0.48f)
            {
                Destroy(caja.raiz);
                cajas.RemoveAt(i);
                continue;
            }

            caja.raiz.transform.localPosition = new Vector3(0f, 0.21f, caja.progreso * cinta.largo);
        }
    }

    private void SpawnCajaEnCinta(int indiceCinta, float progresoInicial)
    {
        CintaTransportadora cinta = cintas[indiceCinta];

        GameObject cajaObj = new GameObject($"Caja_Circulante_{indiceCinta}");
        cajaObj.transform.SetParent(cinta.raiz, false);
        cajaObj.transform.localPosition = new Vector3(0f, 0.21f, progresoInicial * cinta.largo);

        // Caja abierta por arriba (fondo + 4 paredes de carton)
        float w = 0.56f;
        float h = 0.32f;
        float d = 0.56f;
        float g = 0.03f;

        CrearPiezaCinta("Fondo_Caja", cajaObj.transform, new Vector3(0f, -h * 0.5f + g * 0.5f, 0f), new Vector3(w, g, d), matCajaCarton);
        CrearPiezaCinta("Pared_Caja_N", cajaObj.transform, new Vector3(0f, 0f, d * 0.5f - g * 0.5f), new Vector3(w, h, g), matCajaCarton);
        CrearPiezaCinta("Pared_Caja_S", cajaObj.transform, new Vector3(0f, 0f, -d * 0.5f + g * 0.5f), new Vector3(w, h, g), matCajaCarton);
        CrearPiezaCinta("Pared_Caja_E", cajaObj.transform, new Vector3(w * 0.5f - g * 0.5f, 0f, 0f), new Vector3(g, h, d), matCajaCarton);
        CrearPiezaCinta("Pared_Caja_O", cajaObj.transform, new Vector3(-w * 0.5f + g * 0.5f, 0f, 0f), new Vector3(g, h, d), matCajaCarton);

        GameObject puntoInterior = new GameObject("Interior_Caja");
        puntoInterior.transform.SetParent(cajaObj.transform, false);
        puntoInterior.transform.localPosition = new Vector3(0f, -0.02f, 0f);

        CajaCirculante caja = new CajaCirculante
        {
            raiz = cajaObj,
            puntoInteriorCarne = puntoInterior.transform,
            indiceCinta = indiceCinta,
            progreso = progresoInicial,
            trozosCarneDentro = 0
        };

        if (cinta.interactivaJugador)
        {
            BoxCollider triggerCaja = cajaObj.AddComponent<BoxCollider>();
            triggerCaja.isTrigger = true;
            triggerCaja.center = new Vector3(0f, 0.08f, 0f);
            triggerCaja.size = new Vector3(w + 0.18f, h + 0.24f, d + 0.18f);

            ReceptorCajaCinta receptor = cajaObj.AddComponent<ReceptorCajaCinta>();
            receptor.Inicializar(this, caja);
        }
        else
        {
            // En las cintas secundarias algunas cajas ya llevan carne dentro
            if (Random.value > 0.35f)
            {
                AñadirCarneVisualACaja(caja);
            }
        }

        cajas.Add(caja);
    }

    public CajaCirculante BuscarCajaInteractivaCercana(Vector3 posMundo, float radioMaximo)
    {
        CajaCirculante mejor = null;
        float mejorDist = radioMaximo;

        for (int i = 0; i < cajas.Count; i++)
        {
            CajaCirculante c = cajas[i];
            if (c.raiz == null || !cintas[c.indiceCinta].interactivaJugador) continue;
            if (c.trozosCarneDentro >= 3) continue;

            float d = Vector3.Distance(posMundo, c.raiz.transform.position);
            if (d < mejorDist)
            {
                mejorDist = d;
                mejor = c;
            }
        }

        return mejor;
    }

    public bool DepositarCarneEnCaja(CajaCirculante caja)
    {
        if (caja == null || caja.raiz == null || caja.trozosCarneDentro >= 3) return false;

        AñadirCarneVisualACaja(caja);
        return true;
    }

    private void AñadirCarneVisualACaja(CajaCirculante caja)
    {
        int idx = caja.trozosCarneDentro;
        caja.trozosCarneDentro++;

        GameObject trozo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        trozo.name = $"Carne_Empaquetada_{idx}";
        trozo.transform.SetParent(caja.puntoInteriorCarne, false);
        trozo.transform.localPosition = new Vector3((idx - 1) * 0.09f, idx * 0.06f, ((idx % 2) - 0.5f) * 0.08f);
        trozo.transform.localRotation = Quaternion.Euler(15f * idx, 42f * idx, 10f);
        trozo.transform.localScale = new Vector3(0.32f, 0.20f, 0.28f);
        Destroy(trozo.GetComponent<Collider>());
        trozo.GetComponent<MeshRenderer>().sharedMaterial = matCarneCruda;
    }

    private static GameObject CrearPiezaCinta(string nombre, Transform padre, Vector3 posLocal, Vector3 escala, Material mat)
    {
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = nombre;
        obj.transform.SetParent(padre, false);
        obj.transform.localPosition = posLocal;
        obj.transform.localScale = escala;
        obj.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return obj;
    }

    private static Texture2D GenerarTexturaBandaCinta(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, true);
        Color[] pix = new Color[tamano * tamano];

        for (int y = 0; y < tamano; y++)
        {
            float v = (float)y / tamano;
            for (int x = 0; x < tamano; x++)
            {
                float u = (float)x / tamano;

                // Bandas laterales amarillas de seguridad industrial
                if (u < 0.08f || u > 0.92f)
                {
                    float franja = Mathf.Repeat(v * 6f + u * 6f, 1f);
                    pix[y * tamano + x] = franja < 0.5f
                        ? new Color(0.85f, 0.65f, 0.10f, 1f)
                        : new Color(0.10f, 0.09f, 0.10f, 1f);
                }
                else
                {
                    // Goma oscura con relieves transversales de traccion
                    float relieve = Mathf.Sin(v * Mathf.PI * 16f) * 0.04f;
                    float ruido = Mathf.PerlinNoise(u * 20f, v * 20f) * 0.05f;
                    float c = 0.11f + relieve + ruido;
                    pix[y * tamano + x] = new Color(c, c * 0.95f, c * 0.98f, 1f);
                }
            }
        }

        tex.SetPixels(pix);
        tex.Apply();
        return tex;
    }

    private static Texture2D GenerarTexturaCarneMarmoleada(int tamano)
    {
        Texture2D tex = new Texture2D(tamano, tamano, TextureFormat.RGBA32, true);
        Color[] pix = new Color[tamano * tamano];

        for (int y = 0; y < tamano; y++)
        {
            float v = (float)y / tamano;
            for (int x = 0; x < tamano; x++)
            {
                float u = (float)x / tamano;
                float musculo = Mathf.PerlinNoise(u * 7f + 1.5f, v * 7f + 3.2f);
                float vetaGrasa = Mathf.Abs(Mathf.PerlinNoise(u * 12f + 4.4f, v * 12f + 8.1f) - 0.5f);

                Color rojoCarne = Color.Lerp(new Color(0.55f, 0.05f, 0.07f), new Color(0.92f, 0.18f, 0.20f), musculo);
                Color grasaBlanca = new Color(0.98f, 0.86f, 0.84f);

                float factorGrasa = vetaGrasa < 0.055f ? (1f - vetaGrasa / 0.055f) : 0f;
                pix[y * tamano + x] = Color.Lerp(rojoCarne, grasaBlanca, factorGrasa * 0.85f);
            }
        }

        tex.SetPixels(pix);
        tex.Apply();
        return tex;
    }

    void OnDestroy()
    {
        for (int i = 0; i < recursos.Count; i++)
        {
            if (recursos[i] != null) Destroy(recursos[i]);
        }
    }
}

public class ReceptorCajaCinta : MonoBehaviour
{
    private CintasFabricaCarne sistemaCintas;
    private CintasFabricaCarne.CajaCirculante caja;

    public void Inicializar(CintasFabricaCarne sistema, CintasFabricaCarne.CajaCirculante cajaRef)
    {
        sistemaCintas = sistema;
        caja = cajaRef;
    }

    void OnTriggerEnter(Collider other)
    {
        TrozoCarneSuelto trozo = other.GetComponentInParent<TrozoCarneSuelto>();
        if (trozo == null || trozo.Empaquetado) return;

        if (sistemaCintas != null && sistemaCintas.DepositarCarneEnCaja(caja))
        {
            trozo.Empaquetado = true;
            Destroy(trozo.gameObject);
            InteraccionCarneJugador.Instance?.NotificarEntregaExitosa();
        }
    }
}

public class TrozoCarneSuelto : MonoBehaviour
{
    public bool Empaquetado = false;
    private float tiempoVida = 14f;

    void Update()
    {
        tiempoVida -= Time.deltaTime;
        if (tiempoVida <= 0f)
        {
            Destroy(gameObject);
        }
    }
}