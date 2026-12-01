using UnityEngine;
using UnityEngine.Rendering.HighDefinition;

public static class TragaperrasConstructor
{
    public struct ReferenciasMaquina
    {
        public Transform raiz;
        public MeshRenderer[,] celdasGrid;
        public Transform pivotePalanca;
        public Transform puntoSalidaTickets;
        public Light luzMarquesina;
        public Light luzPantallaSimbolos;
        public TextMesh textoEstadoPantalla;
        public AudioSource audioSource;
    }

    public static ReferenciasMaquina ConstruirMaquina(
        Transform padreScript,
        Vector3 posicionEnSala,
        Vector3 rotacionEuler,
        long costeGiroActual,
        float intensidadLuzMarquesina,
        float intensidadEmisionSimbolos)
    {
        ReferenciasMaquina refs = new ReferenciasMaquina
        {
            celdasGrid = new MeshRenderer[3, 3]
        };

        GameObject raiz = new GameObject("Maquina_Tragaperras_3x3");
        raiz.transform.SetParent(padreScript);
        raiz.transform.position = posicionEnSala;
        raiz.transform.rotation = Quaternion.Euler(rotacionEuler);
        refs.raiz = raiz.transform;

        refs.audioSource = raiz.AddComponent<AudioSource>();
        refs.audioSource.playOnAwake = false;
        refs.audioSource.spatialBlend = 0.25f;

        // Materiales de Oro Hiperrealista PBR + detalles oscuros de contraste
        Material matOroCepillado = TragaperrasOroPBR.CrearMaterialOroPBR(pulidoEspejo: false);
        Material matOroPulido = TragaperrasOroPBR.CrearMaterialOroPBR(pulidoEspejo: true);
        Material matFondoPantalla = TragaperrasConfig.CrearMaterialHDRP(new Color(0.02f, 0.02f, 0.03f), 0.1f, 0.0f);
        Material matRejillaOroOscuro = TragaperrasConfig.CrearMaterialHDRP(new Color(0.42f, 0.30f, 0.08f), 0.85f, 1.0f);
        Material matPomoRubi = TragaperrasConfig.CrearMaterialHDRP(new Color(0.82f, 0.06f, 0.10f), 0.90f, 0.15f);
        Material matRanuraOscura = TragaperrasConfig.CrearMaterialHDRP(new Color(0.02f, 0.02f, 0.02f), 0.1f, 0.0f);

        // 1. Base inferior en oro cepillado
        TragaperrasConfig.CrearPieza("Base", new Vector3(0f, 0.5f, 0f), new Vector3(1.35f, 1.0f, 0.95f), matOroCepillado, raiz.transform);

        // 2. Cuerpo central en oro cepillado
        TragaperrasConfig.CrearPieza("Cuerpo", new Vector3(0f, 1.45f, -0.05f), new Vector3(1.35f, 0.95f, 0.82f), matOroCepillado, raiz.transform);

        // 3. Marquesina superior en oro pulido espejo
        TragaperrasConfig.CrearPieza("Marquesina", new Vector3(0f, 2.15f, -0.02f), new Vector3(1.38f, 0.45f, 0.88f), matOroPulido, raiz.transform);

        // 4. Dispensador frontal de tickets en oro pulido
        TragaperrasConfig.CrearPieza("Marco_Dispensador", new Vector3(0f, 0.88f, 0.48f), new Vector3(0.62f, 0.16f, 0.12f), matOroPulido, raiz.transform);
        TragaperrasConfig.CrearPieza("Ranura_Dispensador", new Vector3(0f, 0.88f, 0.53f), new Vector3(0.46f, 0.05f, 0.04f), matRanuraOscura, raiz.transform);

        GameObject salidaObj = new GameObject("Punto_Salida_Tickets");
        salidaObj.transform.SetParent(raiz.transform);
        salidaObj.transform.localPosition = new Vector3(0f, 0.88f, 0.56f);
        salidaObj.transform.localRotation = Quaternion.identity;
        refs.puntoSalidaTickets = salidaObj.transform;

        // 5. Marco exterior y fondo de pantalla 3x3
        TragaperrasConfig.CrearPieza("Marco_Pantalla", new Vector3(0f, 1.48f, 0.37f), new Vector3(1.12f, 0.82f, 0.08f), matOroPulido, raiz.transform);
        TragaperrasConfig.CrearPieza("Fondo_Pantalla", new Vector3(0f, 1.48f, 0.40f), new Vector3(0.98f, 0.68f, 0.04f), matFondoPantalla, raiz.transform);

        // 6. Rejilla 3x3 de rodillos
        float anchoCelda = 0.27f;
        float altoCelda = 0.185f;
        float espaciadoX = 0.31f;
        float espaciadoY = 0.215f;
        Vector3 centroGrid = new Vector3(0f, 1.48f, 0.425f);

        for (int f = 0; f < 3; f++)
        {
            for (int c = 0; c < 3; c++)
            {
                float posX = (c - 1) * espaciadoX;
                float posY = (1 - f) * espaciadoY;

                GameObject celda = GameObject.CreatePrimitive(PrimitiveType.Quad);
                celda.name = $"Ranura_{f}_{c}";
                celda.transform.SetParent(raiz.transform);
                celda.transform.localPosition = centroGrid + new Vector3(posX, posY, 0f);
                celda.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                celda.transform.localScale = new Vector3(anchoCelda, altoCelda, 1f);

                Object.Destroy(celda.GetComponent<Collider>());

                MeshRenderer mr = celda.GetComponent<MeshRenderer>();
                mr.material = TragaperrasConfig.CrearMaterialCeldaHDRP(intensidadEmisionSimbolos);
                refs.celdasGrid[f, c] = mr;
            }
        }

        // Separadores fisicos dorados entre columnas y filas
        TragaperrasConfig.CrearPieza("Separador_V1", centroGrid + new Vector3(-espaciadoX * 0.5f, 0f, 0.005f), new Vector3(0.025f, 0.66f, 0.02f), matRejillaOroOscuro, raiz.transform);
        TragaperrasConfig.CrearPieza("Separador_V2", centroGrid + new Vector3(espaciadoX * 0.5f, 0f, 0.005f), new Vector3(0.025f, 0.66f, 0.02f), matRejillaOroOscuro, raiz.transform);
        TragaperrasConfig.CrearPieza("Separador_H1", centroGrid + new Vector3(0f, espaciadoY * 0.5f, 0.005f), new Vector3(0.96f, 0.02f, 0.02f), matRejillaOroOscuro, raiz.transform);
        TragaperrasConfig.CrearPieza("Separador_H2", centroGrid + new Vector3(0f, -espaciadoY * 0.5f, 0.005f), new Vector3(0.96f, 0.02f, 0.02f), matRejillaOroOscuro, raiz.transform);

        // 7. Palanca lateral derecha en oro pulido y pomo rubi
        TragaperrasConfig.CrearPieza("Soporte_Palanca", new Vector3(0.73f, 1.32f, 0.05f), new Vector3(0.14f, 0.22f, 0.22f), matOroPulido, raiz.transform);

        GameObject pivoteObj = new GameObject("Pivote_Palanca");
        pivoteObj.transform.SetParent(raiz.transform);
        pivoteObj.transform.localPosition = new Vector3(0.78f, 1.32f, 0.05f);
        pivoteObj.transform.localRotation = Quaternion.identity;
        refs.pivotePalanca = pivoteObj.transform;

        GameObject brazo = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        brazo.name = "Brazo_Palanca";
        brazo.transform.SetParent(refs.pivotePalanca);
        brazo.transform.localPosition = new Vector3(0f, 0.32f, 0f);
        brazo.transform.localScale = new Vector3(0.045f, 0.32f, 0.045f);
        brazo.GetComponent<MeshRenderer>().sharedMaterial = matOroPulido;

        GameObject pomo = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        pomo.name = "Pomo_Palanca";
        pomo.transform.SetParent(refs.pivotePalanca);
        pomo.transform.localPosition = new Vector3(0f, 0.66f, 0f);
        pomo.transform.localScale = new Vector3(0.16f, 0.16f, 0.16f);
        pomo.GetComponent<MeshRenderer>().sharedMaterial = matPomoRubi;

        // 8. Texto 3D oscuro grabado sobre marquesina dorada para legibilidad perfecta
        GameObject textoObj = new GameObject("Texto_Marquesina");
        textoObj.transform.SetParent(raiz.transform);
        textoObj.transform.localPosition = new Vector3(0f, 2.15f, 0.44f);
        textoObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        textoObj.transform.localScale = new Vector3(0.025f, 0.025f, 0.025f);

        refs.textoEstadoPantalla = textoObj.AddComponent<TextMesh>();
        refs.textoEstadoPantalla.text = $"PULSA [E] (${costeGiroActual})";
        refs.textoEstadoPantalla.fontSize = 44;
        refs.textoEstadoPantalla.fontStyle = FontStyle.Bold;
        refs.textoEstadoPantalla.alignment = TextAlignment.Center;
        refs.textoEstadoPantalla.anchor = TextAnchor.MiddleCenter;
        refs.textoEstadoPantalla.color = new Color(0.14f, 0.08f, 0.02f);

        // 9. Luz puntual HDRP de marquesina
        GameObject luzObj = new GameObject("Luz_Tragaperras_HDRP");
        luzObj.transform.SetParent(raiz.transform);
        luzObj.transform.localPosition = new Vector3(0f, 1.95f, 0.85f);

        refs.luzMarquesina = luzObj.AddComponent<Light>();
        refs.luzMarquesina.type = LightType.Point;
        refs.luzMarquesina.intensity = intensidadLuzMarquesina;
        refs.luzMarquesina.range = 4.5f;
        refs.luzMarquesina.color = new Color(1f, 0.78f, 0.35f);

        HDAdditionalLightData hdLight = luzObj.AddComponent<HDAdditionalLightData>();
        hdLight.EnableShadows(false);

        // 10. Luz sutil de glow frontal en la pantalla de simbolos
        GameObject luzPantallaObj = new GameObject("Luz_Pantalla_Simbolos_HDRP");
        luzPantallaObj.transform.SetParent(raiz.transform);
        luzPantallaObj.transform.localPosition = new Vector3(0f, 1.48f, 0.62f);

        refs.luzPantallaSimbolos = luzPantallaObj.AddComponent<Light>();
        refs.luzPantallaSimbolos.type = LightType.Point;
        refs.luzPantallaSimbolos.intensity = 65f;
        refs.luzPantallaSimbolos.range = 1.8f;
        refs.luzPantallaSimbolos.color = new Color(1f, 0.92f, 0.78f);

        HDAdditionalLightData hdLightPantalla = luzPantallaObj.AddComponent<HDAdditionalLightData>();
        hdLightPantalla.EnableShadows(false);

        return refs;
    }
}