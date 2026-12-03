using UnityEngine;

public class MunecoRagdollSack : MonoBehaviour
{
    public string idMuneco;
    public string nombreMuneco;

    private Rigidbody torsoRb;
    private bool capturado = false;

    public Rigidbody TorsoRb => torsoRb;
    public bool Capturado => capturado;

    public void MarcarCapturado()
    {
        capturado = true;
    }

    public static MunecoRagdollSack CrearMunecoSack(
        string id,
        string nombre,
        Vector3 posicionMundo,
        Color colorTela,
        Color colorOjos,
        string tipoAccesorio,
        Transform padre)
    {
        GameObject raiz = new GameObject($"Muneco_Ragdoll_{id}");
        raiz.transform.SetParent(padre);
        raiz.transform.position = posicionMundo;

        MunecoRagdollSack componente = raiz.AddComponent<MunecoRagdollSack>();
        componente.idMuneco = id;
        componente.nombreMuneco = nombre;

        Material matTelaPBR = CrearMaterialTelaSackPBR(colorTela);
        Material matCosturaPBR = CrearMaterialCosturaPBR();
        Material matBotonPBR = CrearMaterialBotonPBR(colorOjos);
        Material matMetalCremallera = CrearMaterialMetalPBR(new Color(0.78f, 0.78f, 0.82f));

        PhysicsMaterial physTela = new PhysicsMaterial("TelaSack_Phys");
        physTela.dynamicFriction = 0.95f;
        physTela.staticFriction = 1.0f;
        physTela.bounciness = 0.0f;
        physTela.frictionCombine = PhysicsMaterialCombine.Maximum;

        switch (tipoAccesorio)
        {
            case "Squishmallow":
                ConstruirSquishmallow(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Jellycat":
                ConstruirJellycatAguacate(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Ajolote":
                ConstruirAjolote(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Capibara":
                ConstruirCapibaraTortuga(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "PalmPal":
                ConstruirPalmPal(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Cinnamoroll":
                ConstruirCinnamoroll(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Pulpo":
                ConstruirPulpoReversible(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "GatoLargo":
                ConstruirGatoLargo(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Boba":
                ConstruirBobaTea(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Abeja":
                ConstruirAbejaGordita(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Totoro":
                ConstruirTotoro(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Pikachu":
                ConstruirPikachu(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "HelloKitty":
                ConstruirHelloKitty(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Pochita":
                ConstruirPochita(raiz.transform, componente, matTelaPBR, matBotonPBR, matMetalCremallera, physTela);
                break;

            case "Chopper":
                ConstruirChopper(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Kirby":
                ConstruirKirby(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Stitch":
                ConstruirStitch(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Snoopy":
                ConstruirSnoopy(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "BMO":
                ConstruirBMO(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Grogu":
                ConstruirGrogu(raiz.transform, componente, matTelaPBR, matBotonPBR, physTela);
                break;

            default:
                ConstruirSackboyClasico(raiz.transform, componente, matTelaPBR, matCosturaPBR, matBotonPBR, matMetalCremallera, tipoAccesorio, physTela);
                break;
        }

        raiz.transform.rotation = Quaternion.Euler(Random.Range(-25f, 25f), Random.Range(0f, 360f), Random.Range(-25f, 25f));
        return componente;
    }

    // =========================================================================
    // 1. SACKBOYS CLASICOS ORIGINALES
    // =========================================================================
    static void ConstruirSackboyClasico(
        Transform raiz, MunecoRagdollSack comp,
        Material matTela, Material matCostura, Material matBoton, Material matMetal,
        string tipoAccesorio, PhysicsMaterial phys)
    {
        GameObject torso = CrearParteFisica("Torso", raiz, Vector3.zero, new Vector3(0.24f, 0.28f, 0.18f), 0.45f, matTela, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        CrearDetalleVisual("Cremallera_Linea", torso.transform, new Vector3(0f, 0.02f, 0.48f), new Vector3(0.08f, 0.78f, 0.08f), matMetal);
        CrearDetalleVisual("Cremallera_Tirador", torso.transform, new Vector3(0f, 0.25f, 0.54f), new Vector3(0.16f, 0.22f, 0.08f), matMetal);
        CrearDetalleVisual("Costura_Torso_I", torso.transform, new Vector3(-0.48f, 0f, 0f), new Vector3(0.06f, 0.85f, 0.12f), matCostura);
        CrearDetalleVisual("Costura_Torso_D", torso.transform, new Vector3(0.48f, 0f, 0f), new Vector3(0.06f, 0.85f, 0.12f), matCostura);

        GameObject cabeza = CrearParteFisica("Cabeza", raiz, new Vector3(0f, 0.27f, 0.01f), new Vector3(0.29f, 0.27f, 0.27f), 0.35f, matTela, phys);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.45f, 0f), 28f);

        AñadirCaraBasica(cabeza.transform, matBoton, matCostura, 0.47f, 0.20f);
        CrearDetalleVisual("Costura_Cabeza", cabeza.transform, new Vector3(0f, 0.48f, 0f), new Vector3(0.06f, 0.06f, 0.85f), matCostura);

        if (tipoAccesorio == "Corona")
        {
            CrearDetalleVisual("Corona_Base", cabeza.transform, new Vector3(0f, 0.56f, 0f), new Vector3(0.45f, 0.14f, 0.45f), matMetal);
            CrearDetalleVisual("Corona_Pico1", cabeza.transform, new Vector3(-0.16f, 0.68f, 0.16f), new Vector3(0.10f, 0.16f, 0.10f), matMetal);
            CrearDetalleVisual("Corona_Pico2", cabeza.transform, new Vector3(0.16f, 0.68f, 0.16f), new Vector3(0.10f, 0.16f, 0.10f), matMetal);
            CrearDetalleVisual("Corona_Pico3", cabeza.transform, new Vector3(0f, 0.68f, -0.16f), new Vector3(0.10f, 0.16f, 0.10f), matMetal);
        }
        else if (tipoAccesorio == "Orejas")
        {
            CrearDetalleVisual("Oreja_Conejo_I", cabeza.transform, new Vector3(-0.22f, 0.72f, 0f), new Vector3(0.14f, 0.48f, 0.08f), matCostura);
            CrearDetalleVisual("Oreja_Conejo_D", cabeza.transform, new Vector3(0.22f, 0.72f, 0f), new Vector3(0.14f, 0.48f, 0.08f), matCostura);
        }

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matTela, phys);
    }

    // =========================================================================
    // 2. SQUISHMALLOW
    // =========================================================================
    static void ConstruirSquishmallow(
        Transform raiz, MunecoRagdollSack comp,
        Material matTela, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        GameObject cuerpo = CrearParteFisica("Cuerpo_Squish", raiz, Vector3.zero, new Vector3(0.36f, 0.34f, 0.34f), 0.65f, matTela, phys, PrimitiveType.Sphere);
        comp.torsoRb = cuerpo.GetComponent<Rigidbody>();

        CrearDetalleVisual("Barriga_Crema", cuerpo.transform, new Vector3(0f, -0.08f, 0.38f), new Vector3(0.62f, 0.56f, 0.35f), matCrema, PrimitiveType.Sphere);
        CrearDetalleVisual("Oreja_Squish_I", cuerpo.transform, new Vector3(-0.26f, 0.44f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matTela, PrimitiveType.Sphere);
        CrearDetalleVisual("Oreja_Squish_D", cuerpo.transform, new Vector3(0.26f, 0.44f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matTela, PrimitiveType.Sphere);
        AñadirCaraBasica(cuerpo.transform, matOjos, matOjos, 0.48f, 0.12f);
    }

    // =========================================================================
    // 3. JELLYCAT AMUSEABLES
    // =========================================================================
    static void ConstruirJellycatAguacate(
        Transform raiz, MunecoRagdollSack comp,
        Material matVerdeExt, Material matPulpaCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matHuesoMarron = CrearMaterialTelaSackPBR(new Color(0.42f, 0.23f, 0.11f));
        Material matPanaOscura = CrearMaterialTelaSackPBR(new Color(0.24f, 0.16f, 0.12f));

        GameObject cuerpo = CrearParteFisica("Aguacate_Cuerpo", raiz, Vector3.zero, new Vector3(0.30f, 0.36f, 0.22f), 0.55f, matVerdeExt, phys);
        comp.torsoRb = cuerpo.GetComponent<Rigidbody>();

        CrearDetalleVisual("Pulpa_Aguacate", cuerpo.transform, new Vector3(0f, 0f, 0.28f), new Vector3(0.84f, 0.86f, 0.55f), matPulpaCrema, PrimitiveType.Capsule);
        CrearDetalleVisual("Hueso_Aguacate", cuerpo.transform, new Vector3(0f, -0.14f, 0.48f), new Vector3(0.46f, 0.38f, 0.34f), matHuesoMarron, PrimitiveType.Sphere);
        AñadirCaraBasica(cuerpo.transform, matOjos, matOjos, 0.52f, 0.11f, 0.22f);

        GameObject pataI = CrearParteFisica("Pata_Pana_I", raiz, new Vector3(-0.07f, -0.24f, 0.02f), new Vector3(0.055f, 0.16f, 0.07f), 0.12f, matPanaOscura, phys);
        UnirConJoint(pataI, comp.torsoRb, new Vector3(0f, 0.45f, 0f), 50f);

        GameObject pataD = CrearParteFisica("Pata_Pana_D", raiz, new Vector3(0.07f, -0.24f, 0.02f), new Vector3(0.055f, 0.16f, 0.07f), 0.12f, matPanaOscura, phys);
        UnirConJoint(pataD, comp.torsoRb, new Vector3(0f, 0.45f, 0f), 50f);
    }

    // =========================================================================
    // 4. AJOLOTE PASTEL
    // =========================================================================
    static void ConstruirAjolote(
        Transform raiz, MunecoRagdollSack comp,
        Material matCuerpoPastel, Material matBranquiaFucsia, Material matOjos, PhysicsMaterial phys)
    {
        Material matBranquia = CrearMaterialTelaSackPBR(new Color(0.96f, 0.36f, 0.58f));

        GameObject torso = CrearParteFisica("Torso_Ajolote", raiz, Vector3.zero, new Vector3(0.24f, 0.26f, 0.20f), 0.42f, matCuerpoPastel, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        GameObject cabeza = CrearParteFisica("Cabeza_Ajolote", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.32f, 0.24f, 0.26f), 0.32f, matCuerpoPastel, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        float[] alturasBranquia = { 0.24f, 0.02f, -0.20f };
        for (int i = 0; i < 3; i++)
        {
            GameObject bI = CrearDetalleVisual($"Branquia_I_{i}", cabeza.transform, new Vector3(-0.56f, alturasBranquia[i], 0f), new Vector3(0.34f, 0.12f, 0.12f), matBranquia, PrimitiveType.Capsule);
            bI.transform.localRotation = Quaternion.Euler(0f, 0f, 20f - i * 18f);

            GameObject bD = CrearDetalleVisual($"Branquia_D_{i}", cabeza.transform, new Vector3(0.56f, alturasBranquia[i], 0f), new Vector3(0.34f, 0.12f, 0.12f), matBranquia, PrimitiveType.Capsule);
            bD.transform.localRotation = Quaternion.Euler(0f, 0f, -20f + i * 18f);
        }

        AñadirCaraBasica(cabeza.transform, matOjos, matBranquia, 0.47f, 0.14f);
        CrearDetalleVisual("Cola_Ajolote", torso.transform, new Vector3(0f, -0.24f, -0.58f), new Vector3(0.14f, 0.36f, 0.52f), matBranquia, PrimitiveType.Capsule);
        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matCuerpoPastel, phys);
    }

    // =========================================================================
    // 5. CAPIBARA CON MOCHILA DE TORTUGA
    // =========================================================================
    static void ConstruirCapibaraTortuga(
        Transform raiz, MunecoRagdollSack comp,
        Material matMarronCapi, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matCaparazonVerde = CrearMaterialTelaSackPBR(new Color(0.24f, 0.56f, 0.28f));
        Material matBordeCaparazon = CrearMaterialTelaSackPBR(new Color(0.84f, 0.72f, 0.42f));

        GameObject torso = CrearParteFisica("Torso_Capibara", raiz, Vector3.zero, new Vector3(0.27f, 0.28f, 0.24f), 0.48f, matMarronCapi, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        CrearDetalleVisual("Mochila_Tortuga_Borde", torso.transform, new Vector3(0f, 0.04f, -0.46f), new Vector3(0.76f, 0.68f, 0.24f), matBordeCaparazon, PrimitiveType.Sphere);
        CrearDetalleVisual("Mochila_Tortuga_Caparazon", torso.transform, new Vector3(0f, 0.04f, -0.54f), new Vector3(0.66f, 0.58f, 0.28f), matCaparazonVerde, PrimitiveType.Sphere);

        GameObject cabeza = CrearParteFisica("Cabeza_Capibara", raiz, new Vector3(0f, 0.25f, 0.03f), new Vector3(0.26f, 0.23f, 0.31f), 0.34f, matMarronCapi, phys);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 25f);

        CrearDetalleVisual("Oreja_Capi_I", cabeza.transform, new Vector3(-0.34f, 0.44f, -0.10f), new Vector3(0.16f, 0.20f, 0.12f), matMarronCapi, PrimitiveType.Sphere);
        CrearDetalleVisual("Oreja_Capi_D", cabeza.transform, new Vector3(0.34f, 0.44f, -0.10f), new Vector3(0.16f, 0.20f, 0.12f), matMarronCapi, PrimitiveType.Sphere);
        CrearDetalleVisual("Ojo_Capi_I", cabeza.transform, new Vector3(-0.24f, 0.14f, 0.46f), new Vector3(0.24f, 0.07f, 0.08f), matOjos);
        CrearDetalleVisual("Ojo_Capi_D", cabeza.transform, new Vector3(0.24f, 0.14f, 0.46f), new Vector3(0.24f, 0.07f, 0.08f), matOjos);
        CrearDetalleVisual("Hocico_Capi", cabeza.transform, new Vector3(0f, -0.10f, 0.48f), new Vector3(0.34f, 0.22f, 0.12f), matCrema, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matMarronCapi, phys);
    }

    // =========================================================================
    // 6. PALM PALS DE AURORA
    // =========================================================================
    static void ConstruirPalmPal(
        Transform raiz, MunecoRagdollSack comp,
        Material matTela, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        GameObject mini = CrearParteFisica("Cuerpo_PalmPal", raiz, Vector3.zero, new Vector3(0.22f, 0.22f, 0.20f), 0.45f, matTela, phys, PrimitiveType.Sphere);
        comp.torsoRb = mini.GetComponent<Rigidbody>();

        CrearDetalleVisual("Panza_PalmPal", mini.transform, new Vector3(0f, -0.10f, 0.38f), new Vector3(0.58f, 0.52f, 0.30f), matCrema, PrimitiveType.Sphere);
        CrearDetalleVisual("Patita_Palm_I", mini.transform, new Vector3(-0.26f, -0.38f, 0.24f), new Vector3(0.24f, 0.20f, 0.26f), matCrema, PrimitiveType.Sphere);
        CrearDetalleVisual("Patita_Palm_D", mini.transform, new Vector3(0.26f, -0.38f, 0.24f), new Vector3(0.24f, 0.20f, 0.26f), matCrema, PrimitiveType.Sphere);
        CrearDetalleVisual("Oreja_Palm_I", mini.transform, new Vector3(-0.28f, 0.42f, 0f), new Vector3(0.22f, 0.26f, 0.14f), matTela, PrimitiveType.Sphere);
        CrearDetalleVisual("Oreja_Palm_D", mini.transform, new Vector3(0.28f, 0.42f, 0f), new Vector3(0.22f, 0.26f, 0.14f), matTela, PrimitiveType.Sphere);
        AñadirCaraBasica(mini.transform, matOjos, matOjos, 0.48f, 0.14f);
    }

    // =========================================================================
    // 7. CINNAMOROLL SANRIO
    // =========================================================================
    static void ConstruirCinnamoroll(
        Transform raiz, MunecoRagdollSack comp,
        Material matBlancoNube, Material matCrema, Material matOjosAzules, PhysicsMaterial phys)
    {
        Material matMejillaRosa = CrearMaterialTelaSackPBR(new Color(0.98f, 0.56f, 0.68f));

        GameObject torso = CrearParteFisica("Torso_Cinna", raiz, Vector3.zero, new Vector3(0.22f, 0.22f, 0.18f), 0.38f, matBlancoNube, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        GameObject cabeza = CrearParteFisica("Cabeza_Cinna", raiz, new Vector3(0f, 0.24f, 0.01f), new Vector3(0.32f, 0.24f, 0.25f), 0.34f, matBlancoNube, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        GameObject orejaI = CrearParteFisica("Oreja_Larga_I", raiz, new Vector3(-0.24f, 0.16f, 0f), new Vector3(0.10f, 0.28f, 0.07f), 0.12f, matBlancoNube, phys);
        UnirConJoint(orejaI, cabeza.GetComponent<Rigidbody>(), new Vector3(0.15f, 0.42f, 0f), 45f);

        GameObject orejaD = CrearParteFisica("Oreja_Larga_D", raiz, new Vector3(0.24f, 0.16f, 0f), new Vector3(0.10f, 0.28f, 0.07f), 0.12f, matBlancoNube, phys);
        UnirConJoint(orejaD, cabeza.GetComponent<Rigidbody>(), new Vector3(-0.15f, 0.42f, 0f), 45f);

        AñadirCaraBasica(cabeza.transform, matOjosAzules, matOjosAzules, 0.47f, 0.15f);
        CrearDetalleVisual("Mejilla_I", cabeza.transform, new Vector3(-0.32f, -0.06f, 0.43f), new Vector3(0.18f, 0.11f, 0.08f), matMejillaRosa, PrimitiveType.Sphere);
        CrearDetalleVisual("Mejilla_D", cabeza.transform, new Vector3(0.32f, -0.06f, 0.43f), new Vector3(0.18f, 0.11f, 0.08f), matMejillaRosa, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matBlancoNube, phys);
    }

    // =========================================================================
    // 8. PULPO REVERSIBLE PASTEL
    // =========================================================================
    static void ConstruirPulpoReversible(
        Transform raiz, MunecoRagdollSack comp,
        Material matTurquesa, Material matRosaInterior, Material matOjos, PhysicsMaterial phys)
    {
        Material matRosa = CrearMaterialTelaSackPBR(new Color(0.95f, 0.52f, 0.72f));

        GameObject cupula = CrearParteFisica("Cupula_Pulpo", raiz, Vector3.zero, new Vector3(0.30f, 0.28f, 0.30f), 0.52f, matTurquesa, phys, PrimitiveType.Sphere);
        comp.torsoRb = cupula.GetComponent<Rigidbody>();

        CrearDetalleVisual("Base_Reversible_Rosa", cupula.transform, new Vector3(0f, -0.24f, 0f), new Vector3(0.94f, 0.48f, 0.94f), matRosa, PrimitiveType.Sphere);
        AñadirCaraBasica(cupula.transform, matOjos, matOjos, 0.48f, 0.15f, 0.08f);

        for (int i = 0; i < 6; i++)
        {
            float ang = i * 60f * Mathf.Deg2Rad;
            Vector3 posTent = new Vector3(Mathf.Cos(ang) * 0.11f, -0.16f, Mathf.Sin(ang) * 0.11f);
            GameObject tent = CrearParteFisica($"Tentaculo_{i}", raiz, posTent, new Vector3(0.07f, 0.13f, 0.07f), 0.10f, (i % 2 == 0) ? matTurquesa : matRosa, phys);
            UnirConJoint(tent, comp.torsoRb, new Vector3(0f, 0.45f, 0f), 60f);
        }
    }

    // =========================================================================
    // 9. MEWAII GATO LARGO
    // =========================================================================
    static void ConstruirGatoLargo(
        Transform raiz, MunecoRagdollSack comp,
        Material matGato, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        GameObject tramoSup = CrearParteFisica("Gato_Tramo_Sup", raiz, new Vector3(0f, 0.14f, 0f), new Vector3(0.22f, 0.30f, 0.20f), 0.40f, matGato, phys);
        comp.torsoRb = tramoSup.GetComponent<Rigidbody>();

        GameObject tramoInf = CrearParteFisica("Gato_Tramo_Inf", raiz, new Vector3(0f, -0.16f, 0f), new Vector3(0.22f, 0.30f, 0.20f), 0.40f, matGato, phys);
        UnirConJoint(tramoInf, comp.torsoRb, new Vector3(0f, 0.45f, 0f), 42f);

        CrearDetalleVisual("Oreja_Gato_I", tramoSup.transform, new Vector3(-0.28f, 0.50f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matGato);
        CrearDetalleVisual("Oreja_Gato_D", tramoSup.transform, new Vector3(0.28f, 0.50f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matGato);
        CrearDetalleVisual("Barriga_Gato", tramoInf.transform, new Vector3(0f, 0f, 0.42f), new Vector3(0.62f, 0.78f, 0.25f), matCrema, PrimitiveType.Capsule);
        CrearDetalleVisual("Cola_Gato", tramoInf.transform, new Vector3(0f, -0.35f, -0.45f), new Vector3(0.22f, 0.55f, 0.22f), matGato, PrimitiveType.Capsule);

        AñadirCaraBasica(tramoSup.transform, matOjos, matOjos, 0.48f, 0.14f, 0.24f);
    }

    // =========================================================================
    // 10. PELUCHE DE BOBA
    // =========================================================================
    static void ConstruirBobaTea(
        Transform raiz, MunecoRagdollSack comp,
        Material matTeLeche, Material matTapaCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matPerla = CrearMaterialBotonPBR(new Color(0.08f, 0.06f, 0.08f));
        Material matPajita = CrearMaterialTelaSackPBR(new Color(0.95f, 0.38f, 0.52f));

        GameObject vaso = CrearParteFisica("Vaso_Boba", raiz, Vector3.zero, new Vector3(0.25f, 0.32f, 0.25f), 0.55f, matTeLeche, phys, PrimitiveType.Cylinder);
        comp.torsoRb = vaso.GetComponent<Rigidbody>();

        CrearDetalleVisual("Tapa_Boba", vaso.transform, new Vector3(0f, 0.52f, 0f), new Vector3(1.06f, 0.14f, 1.06f), matTapaCrema, PrimitiveType.Cylinder);
        GameObject pajita = CrearDetalleVisual("Pajita_Boba", vaso.transform, new Vector3(0.14f, 0.78f, 0f), new Vector3(0.16f, 0.48f, 0.16f), matPajita, PrimitiveType.Cylinder);
        pajita.transform.localRotation = Quaternion.Euler(0f, 0f, -14f);

        CrearDetalleVisual("Perla_1", vaso.transform, new Vector3(-0.22f, -0.34f, 0.42f), new Vector3(0.16f, 0.16f, 0.12f), matPerla, PrimitiveType.Sphere);
        CrearDetalleVisual("Perla_2", vaso.transform, new Vector3(0.04f, -0.38f, 0.45f), new Vector3(0.16f, 0.16f, 0.12f), matPerla, PrimitiveType.Sphere);
        CrearDetalleVisual("Perla_3", vaso.transform, new Vector3(0.26f, -0.32f, 0.40f), new Vector3(0.16f, 0.16f, 0.12f), matPerla, PrimitiveType.Sphere);

        AñadirCaraBasica(vaso.transform, matOjos, matOjos, 0.49f, 0.13f, 0.10f);
    }

    // =========================================================================
    // 11. ABEJA GORDITA
    // =========================================================================
    static void ConstruirAbejaGordita(
        Transform raiz, MunecoRagdollSack comp,
        Material matAmarilloMiel, Material matAlaBlanca, Material matOjos, PhysicsMaterial phys)
    {
        Material matRayaOscura = CrearMaterialTelaSackPBR(new Color(0.16f, 0.12f, 0.10f));

        GameObject cuerpo = CrearParteFisica("Cuerpo_Abeja", raiz, Vector3.zero, new Vector3(0.28f, 0.28f, 0.34f), 0.52f, matAmarilloMiel, phys, PrimitiveType.Sphere);
        comp.torsoRb = cuerpo.GetComponent<Rigidbody>();

        CrearDetalleVisual("Raya_Abeja_1", cuerpo.transform, new Vector3(0f, 0f, 0.02f), new Vector3(1.02f, 1.02f, 0.22f), matRayaOscura, PrimitiveType.Sphere);
        CrearDetalleVisual("Raya_Abeja_2", cuerpo.transform, new Vector3(0f, 0f, -0.26f), new Vector3(0.92f, 0.92f, 0.20f), matRayaOscura, PrimitiveType.Sphere);
        CrearDetalleVisual("Aguijon_Abeja", cuerpo.transform, new Vector3(0f, 0f, -0.52f), new Vector3(0.16f, 0.16f, 0.24f), matRayaOscura, PrimitiveType.Sphere);

        GameObject alaI = CrearDetalleVisual("Ala_Abeja_I", cuerpo.transform, new Vector3(-0.34f, 0.44f, -0.05f), new Vector3(0.42f, 0.08f, 0.28f), matAlaBlanca, PrimitiveType.Sphere);
        alaI.transform.localRotation = Quaternion.Euler(0f, 0f, -22f);
        GameObject alaD = CrearDetalleVisual("Ala_Abeja_D", cuerpo.transform, new Vector3(0.34f, 0.44f, -0.05f), new Vector3(0.42f, 0.08f, 0.28f), matAlaBlanca, PrimitiveType.Sphere);
        alaD.transform.localRotation = Quaternion.Euler(0f, 0f, 22f);

        AñadirCaraBasica(cuerpo.transform, matOjos, matRayaOscura, 0.48f, 0.14f);
    }

    // =========================================================================
    // 12. TOTORO (Espiritu del bosque gris gordito con barriga crema y bigotes)
    // =========================================================================
    static void ConstruirTotoro(
        Transform raiz, MunecoRagdollSack comp,
        Material matGrisTotoro, Material matBarrigaCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matBlancoOjo = CrearMaterialTelaSackPBR(new Color(0.96f, 0.96f, 0.95f));

        GameObject cuerpo = CrearParteFisica("Cuerpo_Totoro", raiz, Vector3.zero, new Vector3(0.36f, 0.38f, 0.32f), 0.72f, matGrisTotoro, phys, PrimitiveType.Sphere);
        comp.torsoRb = cuerpo.GetComponent<Rigidbody>();

        CrearDetalleVisual("Barriga_Totoro", cuerpo.transform, new Vector3(0f, -0.08f, 0.36f), new Vector3(0.68f, 0.62f, 0.34f), matBarrigaCrema, PrimitiveType.Sphere);
        // Marcas grises en el pecho
        CrearDetalleVisual("Marca_Totoro_1", cuerpo.transform, new Vector3(-0.14f, 0.04f, 0.51f), new Vector3(0.08f, 0.04f, 0.04f), matGrisTotoro);
        CrearDetalleVisual("Marca_Totoro_2", cuerpo.transform, new Vector3(0f, 0.06f, 0.52f), new Vector3(0.08f, 0.04f, 0.04f), matGrisTotoro);
        CrearDetalleVisual("Marca_Totoro_3", cuerpo.transform, new Vector3(0.14f, 0.04f, 0.51f), new Vector3(0.08f, 0.04f, 0.04f), matGrisTotoro);

        // Orejas puntiagudas
        CrearDetalleVisual("Oreja_Totoro_I", cuerpo.transform, new Vector3(-0.20f, 0.56f, 0f), new Vector3(0.11f, 0.28f, 0.11f), matGrisTotoro, PrimitiveType.Capsule);
        CrearDetalleVisual("Oreja_Totoro_D", cuerpo.transform, new Vector3(0.20f, 0.56f, 0f), new Vector3(0.11f, 0.28f, 0.11f), matGrisTotoro, PrimitiveType.Capsule);

        // Ojos blancos con pupila negra + bigotes
        CrearDetalleVisual("Ojo_Blanco_I", cuerpo.transform, new Vector3(-0.18f, 0.24f, 0.43f), new Vector3(0.14f, 0.14f, 0.06f), matBlancoOjo, PrimitiveType.Sphere);
        CrearDetalleVisual("Ojo_Blanco_D", cuerpo.transform, new Vector3(0.18f, 0.24f, 0.43f), new Vector3(0.14f, 0.14f, 0.06f), matBlancoOjo, PrimitiveType.Sphere);
        CrearDetalleVisual("Pupila_I", cuerpo.transform, new Vector3(-0.18f, 0.24f, 0.46f), new Vector3(0.06f, 0.06f, 0.04f), matOjos, PrimitiveType.Sphere);
        CrearDetalleVisual("Pupila_D", cuerpo.transform, new Vector3(0.18f, 0.24f, 0.46f), new Vector3(0.06f, 0.06f, 0.04f), matOjos, PrimitiveType.Sphere);
        CrearDetalleVisual("Nariz_Totoro", cuerpo.transform, new Vector3(0f, 0.18f, 0.47f), new Vector3(0.10f, 0.05f, 0.05f), matOjos, PrimitiveType.Sphere);

        CrearDetalleVisual("Bigote_I", cuerpo.transform, new Vector3(-0.36f, 0.14f, 0.36f), new Vector3(0.22f, 0.02f, 0.02f), matOjos);
        CrearDetalleVisual("Bigote_D", cuerpo.transform, new Vector3(0.36f, 0.14f, 0.36f), new Vector3(0.22f, 0.02f, 0.02f), matOjos);
    }

    // =========================================================================
    // 13. PIKACHU (Amarillo, orejas con punta negra, mejillas rojas y cola rayo)
    // =========================================================================
    static void ConstruirPikachu(
        Transform raiz, MunecoRagdollSack comp,
        Material matAmarilloPika, Material matOjos, PhysicsMaterial phys)
    {
        Material matNegro = CrearMaterialTelaSackPBR(new Color(0.08f, 0.08f, 0.09f));
        Material matRojoMejilla = CrearMaterialTelaSackPBR(new Color(0.95f, 0.16f, 0.16f));

        GameObject torso = CrearParteFisica("Torso_Pikachu", raiz, Vector3.zero, new Vector3(0.25f, 0.26f, 0.21f), 0.44f, matAmarilloPika, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        GameObject cabeza = CrearParteFisica("Cabeza_Pikachu", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.29f, 0.25f, 0.25f), 0.34f, matAmarilloPika, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        // Orejas con puntas negras
        GameObject orejaI = CrearDetalleVisual("Oreja_Pika_I", cabeza.transform, new Vector3(-0.24f, 0.62f, 0f), new Vector3(0.12f, 0.42f, 0.09f), matAmarilloPika, PrimitiveType.Capsule);
        orejaI.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
        CrearDetalleVisual("Punta_Pika_I", orejaI.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.02f, 0.34f, 1.02f), matNegro, PrimitiveType.Capsule);

        GameObject orejaD = CrearDetalleVisual("Oreja_Pika_D", cabeza.transform, new Vector3(0.24f, 0.62f, 0f), new Vector3(0.12f, 0.42f, 0.09f), matAmarilloPika, PrimitiveType.Capsule);
        orejaD.transform.localRotation = Quaternion.Euler(0f, 0f, -18f);
        CrearDetalleVisual("Punta_Pika_D", orejaD.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.02f, 0.34f, 1.02f), matNegro, PrimitiveType.Capsule);

        AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.14f);
        CrearDetalleVisual("Mejilla_Pika_I", cabeza.transform, new Vector3(-0.30f, -0.05f, 0.43f), new Vector3(0.15f, 0.15f, 0.07f), matRojoMejilla, PrimitiveType.Sphere);
        CrearDetalleVisual("Mejilla_Pika_D", cabeza.transform, new Vector3(0.30f, -0.05f, 0.43f), new Vector3(0.15f, 0.15f, 0.07f), matRojoMejilla, PrimitiveType.Sphere);

        // Cola en rayo
        GameObject cola = CrearDetalleVisual("Cola_Rayo_Pika", torso.transform, new Vector3(0f, 0.10f, -0.52f), new Vector3(0.08f, 0.55f, 0.24f), matAmarilloPika);
        cola.transform.localRotation = Quaternion.Euler(-28f, 0f, 15f);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matAmarilloPika, phys);
    }

    // =========================================================================
    // 14. HELLO KITTY (Gatita blanca con peto azul, nariz amarilla y lazo rojo)
    // =========================================================================
    static void ConstruirHelloKitty(
        Transform raiz, MunecoRagdollSack comp,
        Material matBlancoKitty, Material matOjos, PhysicsMaterial phys)
    {
        Material matLazoRojo = CrearMaterialTelaSackPBR(new Color(0.92f, 0.12f, 0.18f));
        Material matPetoAzul = CrearMaterialTelaSackPBR(new Color(0.20f, 0.44f, 0.84f));
        Material matNarizAmarilla = CrearMaterialBotonPBR(new Color(0.98f, 0.80f, 0.12f));

        GameObject torso = CrearParteFisica("Torso_Kitty", raiz, Vector3.zero, new Vector3(0.23f, 0.24f, 0.19f), 0.40f, matPetoAzul, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        GameObject cabeza = CrearParteFisica("Cabeza_Kitty", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.32f, 0.24f, 0.25f), 0.34f, matBlancoKitty, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 25f);

        // Orejas de gatita
        CrearDetalleVisual("Oreja_Kitty_I", cabeza.transform, new Vector3(-0.28f, 0.46f, 0f), new Vector3(0.18f, 0.22f, 0.14f), matBlancoKitty);
        CrearDetalleVisual("Oreja_Kitty_D", cabeza.transform, new Vector3(0.28f, 0.46f, 0f), new Vector3(0.18f, 0.22f, 0.14f), matBlancoKitty);

        // Lazo rojo en oreja izquierda (derecha desde frente)
        CrearDetalleVisual("Lazo_Kitty_Centro", cabeza.transform, new Vector3(0.26f, 0.38f, 0.26f), new Vector3(0.10f, 0.10f, 0.08f), matLazoRojo, PrimitiveType.Sphere);
        CrearDetalleVisual("Lazo_Kitty_AlaI", cabeza.transform, new Vector3(0.16f, 0.40f, 0.25f), new Vector3(0.14f, 0.14f, 0.07f), matLazoRojo, PrimitiveType.Sphere);
        CrearDetalleVisual("Lazo_Kitty_AlaD", cabeza.transform, new Vector3(0.36f, 0.36f, 0.25f), new Vector3(0.14f, 0.14f, 0.07f), matLazoRojo, PrimitiveType.Sphere);

        // Ojos ovalados y nariz amarilla (sin boca)
        CrearDetalleVisual("Ojo_Kitty_I", cabeza.transform, new Vector3(-0.22f, 0.02f, 0.47f), new Vector3(0.09f, 0.13f, 0.06f), matOjos, PrimitiveType.Sphere);
        CrearDetalleVisual("Ojo_Kitty_D", cabeza.transform, new Vector3(0.22f, 0.02f, 0.47f), new Vector3(0.09f, 0.13f, 0.06f), matOjos, PrimitiveType.Sphere);
        CrearDetalleVisual("Nariz_Kitty", cabeza.transform, new Vector3(0f, -0.08f, 0.48f), new Vector3(0.11f, 0.07f, 0.06f), matNarizAmarilla, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matBlancoKitty, phys);
    }

    // =========================================================================
    // 15. POCHITA (Perrito naranja con hoja de motosierra y asa negra en el lomo)
    // =========================================================================
    static void ConstruirPochita(
        Transform raiz, MunecoRagdollSack comp,
        Material matNaranjaPochita, Material matOjos, Material matMetalHoja, PhysicsMaterial phys)
    {
        Material matAsaNegra = CrearMaterialTelaSackPBR(new Color(0.12f, 0.12f, 0.14f));

        GameObject cuerpo = CrearParteFisica("Cuerpo_Pochita", raiz, Vector3.zero, new Vector3(0.26f, 0.24f, 0.34f), 0.50f, matNaranjaPochita, phys, PrimitiveType.Sphere);
        comp.torsoRb = cuerpo.GetComponent<Rigidbody>();

        // Hoja de motosierra frontal
        CrearDetalleVisual("Hoja_Motosierra", cuerpo.transform, new Vector3(0f, 0.14f, 0.62f), new Vector3(0.08f, 0.22f, 0.54f), matMetalHoja);
        // Asa negra superior en el lomo
        CrearDetalleVisual("Asa_Pochita_Sup", cuerpo.transform, new Vector3(0f, 0.64f, -0.05f), new Vector3(0.10f, 0.09f, 0.48f), matAsaNegra);
        CrearDetalleVisual("Asa_Pochita_Front", cuerpo.transform, new Vector3(0f, 0.52f, 0.16f), new Vector3(0.10f, 0.24f, 0.09f), matAsaNegra);
        CrearDetalleVisual("Asa_Pochita_Back", cuerpo.transform, new Vector3(0f, 0.52f, -0.26f), new Vector3(0.10f, 0.24f, 0.09f), matAsaNegra);

        // Colita de anilla
        CrearDetalleVisual("Cola_Anilla_Pochita", cuerpo.transform, new Vector3(0f, 0.12f, -0.54f), new Vector3(0.12f, 0.12f, 0.14f), matAsaNegra, PrimitiveType.Sphere);

        AñadirCaraBasica(cuerpo.transform, matOjos, matOjos, 0.46f, 0.13f, -0.04f);

        // 4 patitas cortas
        CrearDetalleVisual("Pata_Pochita_FI", cuerpo.transform, new Vector3(-0.26f, -0.44f, 0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
        CrearDetalleVisual("Pata_Pochita_FD", cuerpo.transform, new Vector3(0.26f, -0.44f, 0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
        CrearDetalleVisual("Pata_Pochita_BI", cuerpo.transform, new Vector3(-0.26f, -0.44f, -0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
        CrearDetalleVisual("Pata_Pochita_BD", cuerpo.transform, new Vector3(0.26f, -0.44f, -0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
    }

    // =========================================================================
    // 16. CHOPPER (Reno diminuto con nariz azul y gran gorro rosa con cruz)
    // =========================================================================
    static void ConstruirChopper(
        Transform raiz, MunecoRagdollSack comp,
        Material matMarronReno, Material matOjos, PhysicsMaterial phys)
    {
        Material matGorroRosa = CrearMaterialTelaSackPBR(new Color(0.95f, 0.42f, 0.62f));
        Material matNarizAzul = CrearMaterialBotonPBR(new Color(0.14f, 0.46f, 0.92f));
        Material matBlancoCruz = CrearMaterialTelaSackPBR(new Color(0.98f, 0.98f, 0.99f));
        Material matCuerno = CrearMaterialTelaSackPBR(new Color(0.32f, 0.20f, 0.12f));

        GameObject torso = CrearParteFisica("Torso_Chopper", raiz, Vector3.zero, new Vector3(0.20f, 0.20f, 0.17f), 0.35f, matMarronReno, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();

        GameObject cabeza = CrearParteFisica("Cabeza_Chopper", raiz, new Vector3(0f, 0.23f, 0.01f), new Vector3(0.26f, 0.22f, 0.24f), 0.30f, matMarronReno, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        // Gran gorro rosa de copa y ala
        CrearDetalleVisual("Gorro_Chopper_Ala", cabeza.transform, new Vector3(0f, 0.42f, 0f), new Vector3(1.25f, 0.18f, 1.25f), matGorroRosa, PrimitiveType.Cylinder);
        CrearDetalleVisual("Gorro_Chopper_Copa", cabeza.transform, new Vector3(0f, 0.68f, 0f), new Vector3(0.92f, 0.42f, 0.92f), matGorroRosa, PrimitiveType.Cylinder);
        // Cruz blanca frontal del gorro
        CrearDetalleVisual("Cruz_Chopper_V", cabeza.transform, new Vector3(0f, 0.68f, 0.47f), new Vector3(0.08f, 0.24f, 0.05f), matBlancoCruz);
        CrearDetalleVisual("Cruz_Chopper_H", cabeza.transform, new Vector3(0f, 0.68f, 0.47f), new Vector3(0.24f, 0.08f, 0.05f), matBlancoCruz);

        // Astas laterales
        CrearDetalleVisual("Cuerno_Chopper_I", cabeza.transform, new Vector3(-0.66f, 0.48f, 0f), new Vector3(0.28f, 0.12f, 0.08f), matCuerno);
        CrearDetalleVisual("Cuerno_Chopper_D", cabeza.transform, new Vector3(0.66f, 0.48f, 0f), new Vector3(0.28f, 0.12f, 0.08f), matCuerno);

        AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.14f);
        CrearDetalleVisual("Nariz_Azul_Chopper", cabeza.transform, new Vector3(0f, -0.05f, 0.49f), new Vector3(0.14f, 0.11f, 0.10f), matNarizAzul, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matMarronReno, phys);
    }

    // =========================================================================
    // 17. KIRBY (Esfera rosada con bracitos cortos y zapatitos rojos)
    // =========================================================================
    static void ConstruirKirby(
        Transform raiz, MunecoRagdollSack comp,
        Material matRosaKirby, Material matOjosAzules, PhysicsMaterial phys)
    {
        Material matZapatoRojo = CrearMaterialTelaSackPBR(new Color(0.88f, 0.14f, 0.22f));
        Material matMejilla = CrearMaterialTelaSackPBR(new Color(0.95f, 0.36f, 0.56f));

        GameObject esfera = CrearParteFisica("Cuerpo_Kirby", raiz, Vector3.zero, new Vector3(0.32f, 0.31f, 0.31f), 0.58f, matRosaKirby, phys, PrimitiveType.Sphere);
        comp.torsoRb = esfera.GetComponent<Rigidbody>();

        // Bracitos cortos
        CrearDetalleVisual("Brazo_Kirby_I", esfera.transform, new Vector3(-0.48f, 0.05f, 0.05f), new Vector3(0.26f, 0.22f, 0.22f), matRosaKirby, PrimitiveType.Sphere);
        CrearDetalleVisual("Brazo_Kirby_D", esfera.transform, new Vector3(0.48f, 0.05f, 0.05f), new Vector3(0.26f, 0.22f, 0.22f), matRosaKirby, PrimitiveType.Sphere);

        // Zapatitos rojos ovalados
        CrearDetalleVisual("Zapato_Kirby_I", esfera.transform, new Vector3(-0.24f, -0.45f, 0.14f), new Vector3(0.30f, 0.18f, 0.42f), matZapatoRojo, PrimitiveType.Sphere);
        CrearDetalleVisual("Zapato_Kirby_D", esfera.transform, new Vector3(0.24f, -0.45f, 0.14f), new Vector3(0.30f, 0.18f, 0.42f), matZapatoRojo, PrimitiveType.Sphere);

        // Ojos altos ovalados y mejillas
        CrearDetalleVisual("Ojo_Kirby_I", esfera.transform, new Vector3(-0.16f, 0.14f, 0.46f), new Vector3(0.09f, 0.19f, 0.06f), matOjosAzules, PrimitiveType.Sphere);
        CrearDetalleVisual("Ojo_Kirby_D", esfera.transform, new Vector3(0.16f, 0.14f, 0.46f), new Vector3(0.09f, 0.19f, 0.06f), matOjosAzules, PrimitiveType.Sphere);
        CrearDetalleVisual("Mejilla_Kirby_I", esfera.transform, new Vector3(-0.28f, 0.02f, 0.44f), new Vector3(0.13f, 0.08f, 0.05f), matMejilla, PrimitiveType.Sphere);
        CrearDetalleVisual("Mejilla_Kirby_D", esfera.transform, new Vector3(0.28f, 0.02f, 0.44f), new Vector3(0.13f, 0.08f, 0.05f), matMejilla, PrimitiveType.Sphere);
        CrearDetalleVisual("Boca_Kirby", esfera.transform, new Vector3(0f, -0.08f, 0.48f), new Vector3(0.12f, 0.10f, 0.05f), matZapatoRojo, PrimitiveType.Sphere);
    }

    // =========================================================================
    // 18. STITCH (Extraterrestre azul con orejas grandes con interior rosa)
    // =========================================================================
    static void ConstruirStitch(
        Transform raiz, MunecoRagdollSack comp,
        Material matAzulStitch, Material matOjos, PhysicsMaterial phys)
    {
        Material matAzulClaro = CrearMaterialTelaSackPBR(new Color(0.56f, 0.78f, 0.96f));
        Material matInteriorOreja = CrearMaterialTelaSackPBR(new Color(0.92f, 0.52f, 0.72f));
        Material matNarizAzulOscuro = CrearMaterialBotonPBR(new Color(0.10f, 0.22f, 0.55f));

        GameObject torso = CrearParteFisica("Torso_Stitch", raiz, Vector3.zero, new Vector3(0.24f, 0.25f, 0.20f), 0.44f, matAzulStitch, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();
        CrearDetalleVisual("Pecho_Stitch", torso.transform, new Vector3(0f, 0f, 0.42f), new Vector3(0.62f, 0.68f, 0.24f), matAzulClaro, PrimitiveType.Sphere);

        GameObject cabeza = CrearParteFisica("Cabeza_Stitch", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.30f, 0.24f, 0.26f), 0.34f, matAzulStitch, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        // Orejas grandes abiertas
        GameObject orejaI = CrearDetalleVisual("Oreja_Stitch_I", cabeza.transform, new Vector3(-0.56f, 0.36f, 0f), new Vector3(0.46f, 0.22f, 0.08f), matAzulStitch, PrimitiveType.Capsule);
        orejaI.transform.localRotation = Quaternion.Euler(0f, 0f, 28f);
        CrearDetalleVisual("Oreja_Int_I", orejaI.transform, new Vector3(0f, 0f, 0.25f), new Vector3(0.75f, 0.65f, 0.65f), matInteriorOreja, PrimitiveType.Capsule);

        GameObject orejaD = CrearDetalleVisual("Oreja_Stitch_D", cabeza.transform, new Vector3(0.56f, 0.36f, 0f), new Vector3(0.46f, 0.22f, 0.08f), matAzulStitch, PrimitiveType.Capsule);
        orejaD.transform.localRotation = Quaternion.Euler(0f, 0f, -28f);
        CrearDetalleVisual("Oreja_Int_D", orejaD.transform, new Vector3(0f, 0f, 0.25f), new Vector3(0.75f, 0.65f, 0.65f), matInteriorOreja, PrimitiveType.Capsule);

        AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.17f);
        CrearDetalleVisual("Nariz_Stitch", cabeza.transform, new Vector3(0f, -0.02f, 0.49f), new Vector3(0.20f, 0.14f, 0.09f), matNarizAzulOscuro, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matAzulStitch, phys);
    }

    // =========================================================================
    // 19. SNOOPY (Perrito blanco con orejas negras caidas y collar rojo)
    // =========================================================================
    static void ConstruirSnoopy(
        Transform raiz, MunecoRagdollSack comp,
        Material matBlancoSnoopy, Material matOjos, PhysicsMaterial phys)
    {
        Material matNegro = CrearMaterialTelaSackPBR(new Color(0.08f, 0.08f, 0.09f));
        Material matCollarRojo = CrearMaterialTelaSackPBR(new Color(0.88f, 0.14f, 0.16f));

        GameObject torso = CrearParteFisica("Torso_Snoopy", raiz, Vector3.zero, new Vector3(0.22f, 0.24f, 0.19f), 0.40f, matBlancoSnoopy, phys);
        comp.torsoRb = torso.GetComponent<Rigidbody>();
        CrearDetalleVisual("Collar_Snoopy", torso.transform, new Vector3(0f, 0.44f, 0f), new Vector3(0.85f, 0.14f, 0.85f), matCollarRojo, PrimitiveType.Cylinder);

        GameObject cabeza = CrearParteFisica("Cabeza_Snoopy", raiz, new Vector3(0f, 0.24f, 0.04f), new Vector3(0.24f, 0.22f, 0.32f), 0.32f, matBlancoSnoopy, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, -0.08f), 26f);

        // Orejas negras caidas
        CrearDetalleVisual("Oreja_Snoopy_I", cabeza.transform, new Vector3(-0.46f, -0.05f, -0.05f), new Vector3(0.14f, 0.44f, 0.26f), matNegro, PrimitiveType.Sphere);
        CrearDetalleVisual("Oreja_Snoopy_D", cabeza.transform, new Vector3(0.46f, -0.05f, -0.05f), new Vector3(0.14f, 0.44f, 0.26f), matNegro, PrimitiveType.Sphere);

        // Nariz negra en la punta del hocico alargado
        CrearDetalleVisual("Nariz_Snoopy", cabeza.transform, new Vector3(0f, 0.08f, 0.49f), new Vector3(0.16f, 0.13f, 0.12f), matNegro, PrimitiveType.Sphere);
        CrearDetalleVisual("Ojo_Snoopy_I", cabeza.transform, new Vector3(-0.22f, 0.16f, 0.24f), new Vector3(0.08f, 0.12f, 0.08f), matOjos, PrimitiveType.Sphere);
        CrearDetalleVisual("Ojo_Snoopy_D", cabeza.transform, new Vector3(0.22f, 0.16f, 0.24f), new Vector3(0.08f, 0.12f, 0.08f), matOjos, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matBlancoSnoopy, phys);
    }

    // =========================================================================
    // 20. BMO (Consola retro turquesa con pantalla clara y botones de colores)
    // =========================================================================
    static void ConstruirBMO(
        Transform raiz, MunecoRagdollSack comp,
        Material matTurquesaBMO, Material matOjos, PhysicsMaterial phys)
    {
        Material matPantalla = CrearMaterialTelaSackPBR(new Color(0.76f, 0.94f, 0.84f));
        Material matBotonAmarillo = CrearMaterialBotonPBR(new Color(0.98f, 0.84f, 0.16f));
        Material matBotonRojo = CrearMaterialBotonPBR(new Color(0.92f, 0.22f, 0.24f));
        Material matBotonAzul = CrearMaterialBotonPBR(new Color(0.22f, 0.56f, 0.94f));

        GameObject caja = CrearParteFisica("Cuerpo_BMO", raiz, Vector3.zero, new Vector3(0.25f, 0.31f, 0.18f), 0.54f, matTurquesaBMO, phys, PrimitiveType.Cube);
        comp.torsoRb = caja.GetComponent<Rigidbody>();

        // Pantalla frontal
        CrearDetalleVisual("Pantalla_BMO", caja.transform, new Vector3(0f, 0.20f, 0.49f), new Vector3(0.76f, 0.42f, 0.06f), matPantalla);
        AñadirCaraBasica(caja.transform, matOjos, matOjos, 0.52f, 0.09f, 0.23f);

        // Cruceta y botones inferiores
        CrearDetalleVisual("Cruceta_BMO_H", caja.transform, new Vector3(-0.22f, -0.20f, 0.51f), new Vector3(0.20f, 0.06f, 0.05f), matBotonAmarillo);
        CrearDetalleVisual("Cruceta_BMO_V", caja.transform, new Vector3(-0.22f, -0.20f, 0.51f), new Vector3(0.06f, 0.20f, 0.05f), matBotonAmarillo);
        CrearDetalleVisual("Boton_Rojo_BMO", caja.transform, new Vector3(0.22f, -0.16f, 0.51f), new Vector3(0.11f, 0.11f, 0.06f), matBotonRojo, PrimitiveType.Sphere);
        CrearDetalleVisual("Boton_Azul_BMO", caja.transform, new Vector3(0.12f, -0.28f, 0.51f), new Vector3(0.09f, 0.09f, 0.06f), matBotonAzul, PrimitiveType.Sphere);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matTurquesaBMO, phys);
    }

    // =========================================================================
    // 21. GROGU / BABY YODA (Tunicas beige, cabecita verde y orejas largas)
    // =========================================================================
    static void ConstruirGrogu(
        Transform raiz, MunecoRagdollSack comp,
        Material matVerdeGrogu, Material matOjos, PhysicsMaterial phys)
    {
        Material matTunicaBeige = CrearMaterialTelaSackPBR(new Color(0.78f, 0.68f, 0.52f));
        Material matCuelloBeige = CrearMaterialTelaSackPBR(new Color(0.86f, 0.78f, 0.64f));

        GameObject tunica = CrearParteFisica("Tunica_Grogu", raiz, Vector3.zero, new Vector3(0.25f, 0.25f, 0.21f), 0.44f, matTunicaBeige, phys);
        comp.torsoRb = tunica.GetComponent<Rigidbody>();
        CrearDetalleVisual("Cuello_Tunica_Grogu", tunica.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.95f, 0.22f, 0.95f), matCuelloBeige, PrimitiveType.Cylinder);

        GameObject cabeza = CrearParteFisica("Cabeza_Grogu", raiz, new Vector3(0f, 0.23f, 0.01f), new Vector3(0.28f, 0.21f, 0.24f), 0.30f, matVerdeGrogu, phys, PrimitiveType.Sphere);
        UnirConJoint(cabeza, comp.torsoRb, new Vector3(0f, -0.42f, 0f), 25f);

        // Orejas puntiagudas horizontales
        GameObject orejaI = CrearDetalleVisual("Oreja_Grogu_I", cabeza.transform, new Vector3(-0.66f, 0.05f, 0f), new Vector3(0.58f, 0.20f, 0.08f), matVerdeGrogu, PrimitiveType.Capsule);
        orejaI.transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
        GameObject orejaD = CrearDetalleVisual("Oreja_Grogu_D", cabeza.transform, new Vector3(0.66f, 0.05f, 0f), new Vector3(0.58f, 0.20f, 0.08f), matVerdeGrogu, PrimitiveType.Capsule);
        orejaD.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);

        // Ojos grandes oscuros y expresivos
        AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.19f, 0.04f);

        AñadirExtremidadesEstandar(raiz, comp.torsoRb, matTunicaBeige, phys);
    }

    // =========================================================================
    // HELPERS COMUNES DE CARA, ARTICULACIONES Y MATERIALES PBR
    // =========================================================================
    static void AñadirCaraBasica(Transform padre, Material matOjo, Material matBoca, float zCara, float tamOjo, float offsetY = 0.06f)
    {
        GameObject ojoI = CrearDetalleVisual("Ojo_Izq", padre, new Vector3(-0.22f, offsetY, zCara), new Vector3(tamOjo, tamOjo, 0.08f), matOjo, PrimitiveType.Sphere);
        ojoI.transform.localRotation = Quaternion.Euler(0f, -15f, 0f);
        GameObject ojoD = CrearDetalleVisual("Ojo_Der", padre, new Vector3(0.22f, offsetY, zCara), new Vector3(tamOjo, tamOjo, 0.08f), matOjo, PrimitiveType.Sphere);
        ojoD.transform.localRotation = Quaternion.Euler(0f, 15f, 0f);

        CrearDetalleVisual("Boca_Sonrisa", padre, new Vector3(0f, offsetY - 0.22f, zCara + 0.01f), new Vector3(0.30f, 0.07f, 0.06f), matBoca);
    }

    static void AñadirExtremidadesEstandar(Transform raiz, Rigidbody torsoRb, Material matTela, PhysicsMaterial phys)
    {
        GameObject brazoI = CrearParteFisica("Brazo_Izq", raiz, new Vector3(-0.19f, 0.04f, 0f), new Vector3(0.095f, 0.22f, 0.095f), 0.15f, matTela, phys);
        UnirConJoint(brazoI, torsoRb, new Vector3(0f, 0.45f, 0f), 55f);

        GameObject brazoD = CrearParteFisica("Brazo_Der", raiz, new Vector3(0.19f, 0.04f, 0f), new Vector3(0.095f, 0.22f, 0.095f), 0.15f, matTela, phys);
        UnirConJoint(brazoD, torsoRb, new Vector3(0f, 0.45f, 0f), 55f);

        GameObject piernaI = CrearParteFisica("Pierna_Izq", raiz, new Vector3(-0.075f, -0.23f, 0f), new Vector3(0.105f, 0.21f, 0.11f), 0.18f, matTela, phys);
        UnirConJoint(piernaI, torsoRb, new Vector3(0f, 0.45f, 0f), 45f);

        GameObject piernaD = CrearParteFisica("Pierna_Der", raiz, new Vector3(0.075f, -0.23f, 0f), new Vector3(0.105f, 0.21f, 0.11f), 0.18f, matTela, phys);
        UnirConJoint(piernaD, torsoRb, new Vector3(0f, 0.45f, 0f), 45f);
    }

    static GameObject CrearParteFisica(
        string nombre, Transform padre, Vector3 posLocal, Vector3 escala, float masa,
        Material mat, PhysicsMaterial physMat, PrimitiveType forma = PrimitiveType.Capsule)
    {
        GameObject parte = GameObject.CreatePrimitive(forma);
        parte.name = nombre;
        parte.transform.SetParent(padre);
        parte.transform.localPosition = posLocal;
        parte.transform.localScale = escala;

        parte.GetComponent<MeshRenderer>().sharedMaterial = mat;
        Collider col = parte.GetComponent<Collider>();
        if (col != null) col.material = physMat;

        Rigidbody rb = parte.AddComponent<Rigidbody>();
        rb.mass = masa;
        rb.linearDamping = 1.2f;
        rb.angularDamping = 1.8f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        return parte;
    }

    static void UnirConJoint(GameObject hijo, Rigidbody cuerpoConectado, Vector3 anchorLocal, float limiteAngular)
    {
        CharacterJoint joint = hijo.AddComponent<CharacterJoint>();
        joint.connectedBody = cuerpoConectado;
        joint.anchor = anchorLocal;
        joint.axis = Vector3.right;
        joint.swingAxis = Vector3.forward;

        joint.lowTwistLimit = new SoftJointLimit { limit = -limiteAngular };
        joint.highTwistLimit = new SoftJointLimit { limit = limiteAngular };
        joint.swing1Limit = new SoftJointLimit { limit = limiteAngular };
        joint.swing2Limit = new SoftJointLimit { limit = limiteAngular };
        joint.enableProjection = true;
    }

    static GameObject CrearDetalleVisual(
        string nombre, Transform padre, Vector3 posLocal, Vector3 escalaLocal,
        Material mat, PrimitiveType forma = PrimitiveType.Cube)
    {
        GameObject obj = GameObject.CreatePrimitive(forma);
        obj.name = nombre;
        obj.transform.SetParent(padre);
        obj.transform.localPosition = posLocal;
        obj.transform.localScale = escalaLocal;
        Destroy(obj.GetComponent<Collider>());
        obj.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return obj;
    }

    static Material CrearMaterialTelaSackPBR(Color colorBase)
    {
        int res = 256;
        Texture2D albedoMap = new Texture2D(res, res, TextureFormat.RGBA32, true);
        Texture2D normalMap = new Texture2D(res, res, TextureFormat.RGBA32, true, true);
        Texture2D maskMap = new Texture2D(res, res, TextureFormat.RGBA32, true, true);

        float[,] alturas = new float[res, res];

        for (int y = 0; y < res; y++)
        {
            for (int x = 0; x < res; x++)
            {
                float u = (float)x / res * 24f;
                float v = (float)y / res * 24f;

                int celdaX = Mathf.FloorToInt(u);
                int celdaY = Mathf.FloorToInt(v);
                float fx = (u - celdaX) * 2f - 1f;
                float fy = (v - celdaY) * 2f - 1f;

                bool par = ((celdaX + celdaY) % 2) == 0;
                float hiloA = par
                    ? Mathf.Cos(fx * Mathf.PI * 0.5f) * Mathf.Cos(fy * Mathf.PI * 0.35f)
                    : Mathf.Cos(fy * Mathf.PI * 0.5f) * Mathf.Cos(fx * Mathf.PI * 0.35f);

                float microFibra = Mathf.PerlinNoise(x * 0.35f, y * 0.35f) * 0.25f;
                float variacionHilo = Mathf.PerlinNoise(celdaX * 0.7f, celdaY * 0.7f) * 0.20f;

                float h = Mathf.Clamp01(hiloA * 0.75f + microFibra + variacionHilo);
                alturas[x, y] = h;

                float sombraSurco = Mathf.Lerp(0.42f, 1.12f, h);
                Color colPixel = colorBase * sombraSurco;
                colPixel.a = 1f;
                albedoMap.SetPixel(x, y, colPixel);

                float ao = Mathf.Lerp(0.25f, 1.0f, h);
                float smoothness = Mathf.Lerp(0.06f, 0.22f, h);
                maskMap.SetPixel(x, y, new Color(0f, ao, 0f, smoothness));
            }
        }

        float fuerzaBump = 5.5f;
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
                Color nCol = new Color(normal.x * 0.5f + 0.5f, normal.y * 0.5f + 0.5f, normal.z * 0.5f + 0.5f, 1f);
                normalMap.SetPixel(x, y, nCol);
            }
        }

        albedoMap.Apply();
        normalMap.Apply();
        maskMap.Apply();

        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");

        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", Color.white);
        mat.SetTexture("_BaseColorMap", albedoMap);
        mat.SetTexture("_MainTex", albedoMap);

        mat.SetTexture("_NormalMap", normalMap);
        mat.SetTexture("_BumpMap", normalMap);
        mat.SetFloat("_NormalScale", 1.8f);
        mat.EnableKeyword("_NORMALMAP");
        mat.EnableKeyword("_NORMALMAP_TANGENT_SPACE");

        mat.SetTexture("_MaskMap", maskMap);
        mat.EnableKeyword("_MASKMAP");
        mat.SetFloat("_Metallic", 0f);
        mat.SetFloat("_Smoothness", 0.22f);

        mat.SetTextureScale("_BaseColorMap", new Vector2(2.2f, 2.2f));
        mat.SetTextureScale("_NormalMap", new Vector2(2.2f, 2.2f));
        mat.SetTextureScale("_MaskMap", new Vector2(2.2f, 2.2f));

        return mat;
    }

    static Material CrearMaterialCosturaPBR()
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", new Color(0.95f, 0.93f, 0.88f));
        mat.SetFloat("_Smoothness", 0.15f);
        mat.SetFloat("_Metallic", 0f);
        return mat;
    }

    static Material CrearMaterialBotonPBR(Color color)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.85f);
        mat.SetFloat("_Metallic", 0.05f);
        return mat;
    }

    static Material CrearMaterialMetalPBR(Color color)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", 0.78f);
        mat.SetFloat("_Metallic", 0.92f);
        return mat;
    }
}