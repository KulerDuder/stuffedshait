using UnityEngine;

public static class MunecoRagdollModelos
{
    public static void ConstruirPorTipo(
        string tipoAccesorio,
        Transform raiz,
        MunecoRagdollSack comp,
        Material matTelaPBR,
        Material matCosturaPBR,
        Material matBotonPBR,
        Material matMetalCremallera,
        PhysicsMaterial physTela)
    {
        switch (tipoAccesorio)
        {
            case "Squishmallow":
                ConstruirSquishmallow(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Jellycat":
                ConstruirJellycatAguacate(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Ajolote":
                ConstruirAjolote(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Capibara":
                ConstruirCapibaraTortuga(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "PalmPal":
                ConstruirPalmPal(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Cinnamoroll":
                ConstruirCinnamoroll(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Pulpo":
                ConstruirPulpoReversible(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "GatoLargo":
                ConstruirGatoLargo(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Boba":
                ConstruirBobaTea(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Abeja":
                ConstruirAbejaGordita(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Totoro":
                ConstruirTotoro(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, physTela);
                break;

            case "Pikachu":
                ConstruirPikachu(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "HelloKitty":
                ConstruirHelloKitty(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Pochita":
                ConstruirPochita(raiz, comp, matTelaPBR, matBotonPBR, matMetalCremallera, physTela);
                break;

            case "Chopper":
                ConstruirChopper(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Kirby":
                ConstruirKirby(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Stitch":
                ConstruirStitch(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Snoopy":
                ConstruirSnoopy(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "BMO":
                ConstruirBMO(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Grogu":
                ConstruirGrogu(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Lincoln":
                MunecoRagdollModelosExtra.ConstruirLincoln(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Mozart":
                MunecoRagdollModelosExtra.ConstruirMozart(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Einstein":
                MunecoRagdollModelosExtra.ConstruirEinstein(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Napoleon":
                MunecoRagdollModelosExtra.ConstruirNapoleon(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            case "Mariquita":
                MunecoRagdollModelosExtra.ConstruirMariquita(raiz, comp, matTelaPBR, matBotonPBR, physTela);
                break;

            default:
                ConstruirSackboyClasico(raiz, comp, matTelaPBR, matCosturaPBR, matBotonPBR, matMetalCremallera, tipoAccesorio, physTela);
                break;
        }
    }

    static void ConstruirSackboyClasico(
        Transform raiz, MunecoRagdollSack comp,
        Material matTela, Material matCostura, Material matBoton, Material matMetal,
        string tipoAccesorio, PhysicsMaterial phys)
    {
        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso", raiz, Vector3.zero, new Vector3(0.24f, 0.28f, 0.18f), 0.45f, matTela, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Cremallera_Linea", torso.transform, new Vector3(0f, 0.02f, 0.48f), new Vector3(0.08f, 0.78f, 0.08f), matMetal);
        MunecoRagdollHelpers.CrearDetalleVisual("Cremallera_Tirador", torso.transform, new Vector3(0f, 0.25f, 0.54f), new Vector3(0.16f, 0.22f, 0.08f), matMetal);
        MunecoRagdollHelpers.CrearDetalleVisual("Costura_Torso_I", torso.transform, new Vector3(-0.48f, 0f, 0f), new Vector3(0.06f, 0.85f, 0.12f), matCostura);
        MunecoRagdollHelpers.CrearDetalleVisual("Costura_Torso_D", torso.transform, new Vector3(0.48f, 0f, 0f), new Vector3(0.06f, 0.85f, 0.12f), matCostura);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza", raiz, new Vector3(0f, 0.27f, 0.01f), new Vector3(0.29f, 0.27f, 0.27f), 0.35f, matTela, phys);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.45f, 0f), 28f);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matBoton, matCostura, 0.47f, 0.20f);
        MunecoRagdollHelpers.CrearDetalleVisual("Costura_Cabeza", cabeza.transform, new Vector3(0f, 0.48f, 0f), new Vector3(0.06f, 0.06f, 0.85f), matCostura);

        if (tipoAccesorio == "Corona")
        {
            MunecoRagdollHelpers.CrearDetalleVisual("Corona_Base", cabeza.transform, new Vector3(0f, 0.56f, 0f), new Vector3(0.45f, 0.14f, 0.45f), matMetal);
            MunecoRagdollHelpers.CrearDetalleVisual("Corona_Pico1", cabeza.transform, new Vector3(-0.16f, 0.68f, 0.16f), new Vector3(0.10f, 0.16f, 0.10f), matMetal);
            MunecoRagdollHelpers.CrearDetalleVisual("Corona_Pico2", cabeza.transform, new Vector3(0.16f, 0.68f, 0.16f), new Vector3(0.10f, 0.16f, 0.10f), matMetal);
            MunecoRagdollHelpers.CrearDetalleVisual("Corona_Pico3", cabeza.transform, new Vector3(0f, 0.68f, -0.16f), new Vector3(0.10f, 0.16f, 0.10f), matMetal);
        }
        else if (tipoAccesorio == "Orejas")
        {
            MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Conejo_I", cabeza.transform, new Vector3(-0.22f, 0.72f, 0f), new Vector3(0.14f, 0.48f, 0.08f), matCostura);
            MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Conejo_D", cabeza.transform, new Vector3(0.22f, 0.72f, 0f), new Vector3(0.14f, 0.48f, 0.08f), matCostura);
        }

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matTela, phys);
    }

    static void ConstruirSquishmallow(
        Transform raiz, MunecoRagdollSack comp,
        Material matTela, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        GameObject cuerpo = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_Squish", raiz, Vector3.zero, new Vector3(0.36f, 0.34f, 0.34f), 0.65f, matTela, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(cuerpo.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Barriga_Crema", cuerpo.transform, new Vector3(0f, -0.08f, 0.38f), new Vector3(0.62f, 0.56f, 0.35f), matCrema, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Squish_I", cuerpo.transform, new Vector3(-0.26f, 0.44f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matTela, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Squish_D", cuerpo.transform, new Vector3(0.26f, 0.44f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matTela, PrimitiveType.Sphere);
        MunecoRagdollHelpers.AñadirCaraBasica(cuerpo.transform, matOjos, matOjos, 0.48f, 0.12f);
    }

    static void ConstruirJellycatAguacate(
        Transform raiz, MunecoRagdollSack comp,
        Material matVerdeExt, Material matPulpaCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matHuesoMarron = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.42f, 0.23f, 0.11f));
        Material matPanaOscura = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.24f, 0.16f, 0.12f));

        GameObject cuerpo = MunecoRagdollHelpers.CrearParteFisica("Aguacate_Cuerpo", raiz, Vector3.zero, new Vector3(0.30f, 0.36f, 0.22f), 0.55f, matVerdeExt, phys);
        comp.AsignarTorso(cuerpo.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Pulpa_Aguacate", cuerpo.transform, new Vector3(0f, 0f, 0.28f), new Vector3(0.84f, 0.86f, 0.55f), matPulpaCrema, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Hueso_Aguacate", cuerpo.transform, new Vector3(0f, -0.14f, 0.48f), new Vector3(0.46f, 0.38f, 0.34f), matHuesoMarron, PrimitiveType.Sphere);
        MunecoRagdollHelpers.AñadirCaraBasica(cuerpo.transform, matOjos, matOjos, 0.52f, 0.11f, 0.22f);

        GameObject pataI = MunecoRagdollHelpers.CrearParteFisica("Pata_Pana_I", raiz, new Vector3(-0.07f, -0.24f, 0.02f), new Vector3(0.055f, 0.16f, 0.07f), 0.12f, matPanaOscura, phys);
        MunecoRagdollHelpers.UnirConJoint(pataI, comp.TorsoRb, new Vector3(0f, 0.45f, 0f), 50f);

        GameObject pataD = MunecoRagdollHelpers.CrearParteFisica("Pata_Pana_D", raiz, new Vector3(0.07f, -0.24f, 0.02f), new Vector3(0.055f, 0.16f, 0.07f), 0.12f, matPanaOscura, phys);
        MunecoRagdollHelpers.UnirConJoint(pataD, comp.TorsoRb, new Vector3(0f, 0.45f, 0f), 50f);
    }

    static void ConstruirAjolote(
        Transform raiz, MunecoRagdollSack comp,
        Material matCuerpoPastel, Material matBranquiaFucsia, Material matOjos, PhysicsMaterial phys)
    {
        Material matBranquia = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.36f, 0.58f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Ajolote", raiz, Vector3.zero, new Vector3(0.24f, 0.26f, 0.20f), 0.42f, matCuerpoPastel, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Ajolote", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.32f, 0.24f, 0.26f), 0.32f, matCuerpoPastel, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        float[] alturasBranquia = { 0.24f, 0.02f, -0.20f };
        for (int i = 0; i < 3; i++)
        {
            GameObject bI = MunecoRagdollHelpers.CrearDetalleVisual($"Branquia_I_{i}", cabeza.transform, new Vector3(-0.56f, alturasBranquia[i], 0f), new Vector3(0.34f, 0.12f, 0.12f), matBranquia, PrimitiveType.Capsule);
            bI.transform.localRotation = Quaternion.Euler(0f, 0f, 20f - i * 18f);

            GameObject bD = MunecoRagdollHelpers.CrearDetalleVisual($"Branquia_D_{i}", cabeza.transform, new Vector3(0.56f, alturasBranquia[i], 0f), new Vector3(0.34f, 0.12f, 0.12f), matBranquia, PrimitiveType.Capsule);
            bD.transform.localRotation = Quaternion.Euler(0f, 0f, -20f + i * 18f);
        }

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matBranquia, 0.47f, 0.14f);
        MunecoRagdollHelpers.CrearDetalleVisual("Cola_Ajolote", torso.transform, new Vector3(0f, -0.24f, -0.58f), new Vector3(0.14f, 0.36f, 0.52f), matBranquia, PrimitiveType.Capsule);
        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matCuerpoPastel, phys);
    }

    static void ConstruirCapibaraTortuga(
        Transform raiz, MunecoRagdollSack comp,
        Material matMarronCapi, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matCaparazonVerde = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.24f, 0.56f, 0.28f));
        Material matBordeCaparazon = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.84f, 0.72f, 0.42f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Capibara", raiz, Vector3.zero, new Vector3(0.27f, 0.28f, 0.24f), 0.48f, matMarronCapi, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Mochila_Tortuga_Borde", torso.transform, new Vector3(0f, 0.04f, -0.46f), new Vector3(0.76f, 0.68f, 0.24f), matBordeCaparazon, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mochila_Tortuga_Caparazon", torso.transform, new Vector3(0f, 0.04f, -0.54f), new Vector3(0.66f, 0.58f, 0.28f), matCaparazonVerde, PrimitiveType.Sphere);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Capibara", raiz, new Vector3(0f, 0.25f, 0.03f), new Vector3(0.26f, 0.23f, 0.31f), 0.34f, matMarronCapi, phys);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 25f);

        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Capi_I", cabeza.transform, new Vector3(-0.34f, 0.44f, -0.10f), new Vector3(0.16f, 0.20f, 0.12f), matMarronCapi, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Capi_D", cabeza.transform, new Vector3(0.34f, 0.44f, -0.10f), new Vector3(0.16f, 0.20f, 0.12f), matMarronCapi, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Capi_I", cabeza.transform, new Vector3(-0.24f, 0.14f, 0.46f), new Vector3(0.24f, 0.07f, 0.08f), matOjos);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Capi_D", cabeza.transform, new Vector3(0.24f, 0.14f, 0.46f), new Vector3(0.24f, 0.07f, 0.08f), matOjos);
        MunecoRagdollHelpers.CrearDetalleVisual("Hocico_Capi", cabeza.transform, new Vector3(0f, -0.10f, 0.48f), new Vector3(0.34f, 0.22f, 0.12f), matCrema, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matMarronCapi, phys);
    }

    static void ConstruirPalmPal(
        Transform raiz, MunecoRagdollSack comp,
        Material matTela, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        GameObject mini = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_PalmPal", raiz, Vector3.zero, new Vector3(0.22f, 0.22f, 0.20f), 0.45f, matTela, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(mini.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Panza_PalmPal", mini.transform, new Vector3(0f, -0.10f, 0.38f), new Vector3(0.58f, 0.52f, 0.30f), matCrema, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Patita_Palm_I", mini.transform, new Vector3(-0.26f, -0.38f, 0.24f), new Vector3(0.24f, 0.20f, 0.26f), matCrema, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Patita_Palm_D", mini.transform, new Vector3(0.26f, -0.38f, 0.24f), new Vector3(0.24f, 0.20f, 0.26f), matCrema, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Palm_I", mini.transform, new Vector3(-0.28f, 0.42f, 0f), new Vector3(0.22f, 0.26f, 0.14f), matTela, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Palm_D", mini.transform, new Vector3(0.28f, 0.42f, 0f), new Vector3(0.22f, 0.26f, 0.14f), matTela, PrimitiveType.Sphere);
        MunecoRagdollHelpers.AñadirCaraBasica(mini.transform, matOjos, matOjos, 0.48f, 0.14f);
    }

    static void ConstruirCinnamoroll(
        Transform raiz, MunecoRagdollSack comp,
        Material matBlancoNube, Material matCrema, Material matOjosAzules, PhysicsMaterial phys)
    {
        Material matMejillaRosa = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.98f, 0.56f, 0.68f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Cinna", raiz, Vector3.zero, new Vector3(0.22f, 0.22f, 0.18f), 0.38f, matBlancoNube, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Cinna", raiz, new Vector3(0f, 0.24f, 0.01f), new Vector3(0.32f, 0.24f, 0.25f), 0.34f, matBlancoNube, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        GameObject orejaI = MunecoRagdollHelpers.CrearParteFisica("Oreja_Larga_I", raiz, new Vector3(-0.24f, 0.16f, 0f), new Vector3(0.10f, 0.28f, 0.07f), 0.12f, matBlancoNube, phys);
        MunecoRagdollHelpers.UnirConJoint(orejaI, cabeza.GetComponent<Rigidbody>(), new Vector3(0.15f, 0.42f, 0f), 45f);

        GameObject orejaD = MunecoRagdollHelpers.CrearParteFisica("Oreja_Larga_D", raiz, new Vector3(0.24f, 0.16f, 0f), new Vector3(0.10f, 0.28f, 0.07f), 0.12f, matBlancoNube, phys);
        MunecoRagdollHelpers.UnirConJoint(orejaD, cabeza.GetComponent<Rigidbody>(), new Vector3(-0.15f, 0.42f, 0f), 45f);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjosAzules, matOjosAzules, 0.47f, 0.15f);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_I", cabeza.transform, new Vector3(-0.32f, -0.06f, 0.43f), new Vector3(0.18f, 0.11f, 0.08f), matMejillaRosa, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_D", cabeza.transform, new Vector3(0.32f, -0.06f, 0.43f), new Vector3(0.18f, 0.11f, 0.08f), matMejillaRosa, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matBlancoNube, phys);
    }

    static void ConstruirPulpoReversible(
        Transform raiz, MunecoRagdollSack comp,
        Material matTurquesa, Material matRosaInterior, Material matOjos, PhysicsMaterial phys)
    {
        Material matRosa = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.52f, 0.72f));

        GameObject cupula = MunecoRagdollHelpers.CrearParteFisica("Cupula_Pulpo", raiz, Vector3.zero, new Vector3(0.30f, 0.28f, 0.30f), 0.52f, matTurquesa, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(cupula.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Base_Reversible_Rosa", cupula.transform, new Vector3(0f, -0.24f, 0f), new Vector3(0.94f, 0.48f, 0.94f), matRosa, PrimitiveType.Sphere);
        MunecoRagdollHelpers.AñadirCaraBasica(cupula.transform, matOjos, matOjos, 0.48f, 0.15f, 0.08f);

        for (int i = 0; i < 6; i++)
        {
            float ang = i * 60f * Mathf.Deg2Rad;
            Vector3 posTent = new Vector3(Mathf.Cos(ang) * 0.11f, -0.16f, Mathf.Sin(ang) * 0.11f);
            GameObject tent = MunecoRagdollHelpers.CrearParteFisica($"Tentaculo_{i}", raiz, posTent, new Vector3(0.07f, 0.13f, 0.07f), 0.10f, (i % 2 == 0) ? matTurquesa : matRosa, phys);
            MunecoRagdollHelpers.UnirConJoint(tent, comp.TorsoRb, new Vector3(0f, 0.45f, 0f), 60f);
        }
    }

    static void ConstruirGatoLargo(
        Transform raiz, MunecoRagdollSack comp,
        Material matGato, Material matCrema, Material matOjos, PhysicsMaterial phys)
    {
        GameObject tramoSup = MunecoRagdollHelpers.CrearParteFisica("Gato_Tramo_Sup", raiz, new Vector3(0f, 0.14f, 0f), new Vector3(0.22f, 0.30f, 0.20f), 0.40f, matGato, phys);
        comp.AsignarTorso(tramoSup.GetComponent<Rigidbody>());

        GameObject tramoInf = MunecoRagdollHelpers.CrearParteFisica("Gato_Tramo_Inf", raiz, new Vector3(0f, -0.16f, 0f), new Vector3(0.22f, 0.30f, 0.20f), 0.40f, matGato, phys);
        MunecoRagdollHelpers.UnirConJoint(tramoInf, comp.TorsoRb, new Vector3(0f, 0.45f, 0f), 42f);

        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Gato_I", tramoSup.transform, new Vector3(-0.28f, 0.50f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matGato);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Gato_D", tramoSup.transform, new Vector3(0.28f, 0.50f, 0f), new Vector3(0.22f, 0.24f, 0.14f), matGato);
        MunecoRagdollHelpers.CrearDetalleVisual("Barriga_Gato", tramoInf.transform, new Vector3(0f, 0f, 0.42f), new Vector3(0.62f, 0.78f, 0.25f), matCrema, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Cola_Gato", tramoInf.transform, new Vector3(0f, -0.35f, -0.45f), new Vector3(0.22f, 0.55f, 0.22f), matGato, PrimitiveType.Capsule);

        MunecoRagdollHelpers.AñadirCaraBasica(tramoSup.transform, matOjos, matOjos, 0.48f, 0.14f, 0.24f);
    }

    static void ConstruirBobaTea(
        Transform raiz, MunecoRagdollSack comp,
        Material matTeLeche, Material matTapaCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matPerla = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.08f, 0.06f, 0.08f));
        Material matPajita = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.38f, 0.52f));

        GameObject vaso = MunecoRagdollHelpers.CrearParteFisica("Vaso_Boba", raiz, Vector3.zero, new Vector3(0.25f, 0.32f, 0.25f), 0.55f, matTeLeche, phys, PrimitiveType.Cylinder);
        comp.AsignarTorso(vaso.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Tapa_Boba", vaso.transform, new Vector3(0f, 0.52f, 0f), new Vector3(1.06f, 0.14f, 1.06f), matTapaCrema, PrimitiveType.Cylinder);
        GameObject pajita = MunecoRagdollHelpers.CrearDetalleVisual("Pajita_Boba", vaso.transform, new Vector3(0.14f, 0.78f, 0f), new Vector3(0.16f, 0.48f, 0.16f), matPajita, PrimitiveType.Cylinder);
        pajita.transform.localRotation = Quaternion.Euler(0f, 0f, -14f);

        MunecoRagdollHelpers.CrearDetalleVisual("Perla_1", vaso.transform, new Vector3(-0.22f, -0.34f, 0.42f), new Vector3(0.16f, 0.16f, 0.12f), matPerla, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Perla_2", vaso.transform, new Vector3(0.04f, -0.38f, 0.45f), new Vector3(0.16f, 0.16f, 0.12f), matPerla, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Perla_3", vaso.transform, new Vector3(0.26f, -0.32f, 0.40f), new Vector3(0.16f, 0.16f, 0.12f), matPerla, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirCaraBasica(vaso.transform, matOjos, matOjos, 0.49f, 0.13f, 0.10f);
    }

    static void ConstruirAbejaGordita(
        Transform raiz, MunecoRagdollSack comp,
        Material matAmarilloMiel, Material matAlaBlanca, Material matOjos, PhysicsMaterial phys)
    {
        Material matRayaOscura = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.16f, 0.12f, 0.10f));

        GameObject cuerpo = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_Abeja", raiz, Vector3.zero, new Vector3(0.28f, 0.28f, 0.34f), 0.52f, matAmarilloMiel, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(cuerpo.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Raya_Abeja_1", cuerpo.transform, new Vector3(0f, 0f, 0.02f), new Vector3(1.02f, 1.02f, 0.22f), matRayaOscura, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Raya_Abeja_2", cuerpo.transform, new Vector3(0f, 0f, -0.26f), new Vector3(0.92f, 0.92f, 0.20f), matRayaOscura, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Aguijon_Abeja", cuerpo.transform, new Vector3(0f, 0f, -0.52f), new Vector3(0.16f, 0.16f, 0.24f), matRayaOscura, PrimitiveType.Sphere);

        GameObject alaI = MunecoRagdollHelpers.CrearDetalleVisual("Ala_Abeja_I", cuerpo.transform, new Vector3(-0.34f, 0.44f, -0.05f), new Vector3(0.42f, 0.08f, 0.28f), matAlaBlanca, PrimitiveType.Sphere);
        alaI.transform.localRotation = Quaternion.Euler(0f, 0f, -22f);
        GameObject alaD = MunecoRagdollHelpers.CrearDetalleVisual("Ala_Abeja_D", cuerpo.transform, new Vector3(0.34f, 0.44f, -0.05f), new Vector3(0.42f, 0.08f, 0.28f), matAlaBlanca, PrimitiveType.Sphere);
        alaD.transform.localRotation = Quaternion.Euler(0f, 0f, 22f);

        MunecoRagdollHelpers.AñadirCaraBasica(cuerpo.transform, matOjos, matRayaOscura, 0.48f, 0.14f);
    }

    static void ConstruirTotoro(
        Transform raiz, MunecoRagdollSack comp,
        Material matGrisTotoro, Material matBarrigaCrema, Material matOjos, PhysicsMaterial phys)
    {
        Material matBlancoOjo = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.96f, 0.95f));

        GameObject cuerpo = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_Totoro", raiz, Vector3.zero, new Vector3(0.36f, 0.38f, 0.32f), 0.72f, matGrisTotoro, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(cuerpo.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Barriga_Totoro", cuerpo.transform, new Vector3(0f, -0.08f, 0.36f), new Vector3(0.68f, 0.62f, 0.34f), matBarrigaCrema, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Marca_Totoro_1", cuerpo.transform, new Vector3(-0.14f, 0.04f, 0.51f), new Vector3(0.08f, 0.04f, 0.04f), matGrisTotoro);
        MunecoRagdollHelpers.CrearDetalleVisual("Marca_Totoro_2", cuerpo.transform, new Vector3(0f, 0.06f, 0.52f), new Vector3(0.08f, 0.04f, 0.04f), matGrisTotoro);
        MunecoRagdollHelpers.CrearDetalleVisual("Marca_Totoro_3", cuerpo.transform, new Vector3(0.14f, 0.04f, 0.51f), new Vector3(0.08f, 0.04f, 0.04f), matGrisTotoro);

        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Totoro_I", cuerpo.transform, new Vector3(-0.20f, 0.56f, 0f), new Vector3(0.11f, 0.28f, 0.11f), matGrisTotoro, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Totoro_D", cuerpo.transform, new Vector3(0.20f, 0.56f, 0f), new Vector3(0.11f, 0.28f, 0.11f), matGrisTotoro, PrimitiveType.Capsule);

        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Blanco_I", cuerpo.transform, new Vector3(-0.18f, 0.24f, 0.43f), new Vector3(0.14f, 0.14f, 0.06f), matBlancoOjo, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Blanco_D", cuerpo.transform, new Vector3(0.18f, 0.24f, 0.43f), new Vector3(0.14f, 0.14f, 0.06f), matBlancoOjo, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pupila_I", cuerpo.transform, new Vector3(-0.18f, 0.24f, 0.46f), new Vector3(0.06f, 0.06f, 0.04f), matOjos, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pupila_D", cuerpo.transform, new Vector3(0.18f, 0.24f, 0.46f), new Vector3(0.06f, 0.06f, 0.04f), matOjos, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Nariz_Totoro", cuerpo.transform, new Vector3(0f, 0.18f, 0.47f), new Vector3(0.10f, 0.05f, 0.05f), matOjos, PrimitiveType.Sphere);

        MunecoRagdollHelpers.CrearDetalleVisual("Bigote_I", cuerpo.transform, new Vector3(-0.36f, 0.14f, 0.36f), new Vector3(0.22f, 0.02f, 0.02f), matOjos);
        MunecoRagdollHelpers.CrearDetalleVisual("Bigote_D", cuerpo.transform, new Vector3(0.36f, 0.14f, 0.36f), new Vector3(0.22f, 0.02f, 0.02f), matOjos);
    }

    static void ConstruirPikachu(
        Transform raiz, MunecoRagdollSack comp,
        Material matAmarilloPika, Material matOjos, PhysicsMaterial phys)
    {
        Material matNegro = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.08f, 0.08f, 0.09f));
        Material matRojoMejilla = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.16f, 0.16f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Pikachu", raiz, Vector3.zero, new Vector3(0.25f, 0.26f, 0.21f), 0.44f, matAmarilloPika, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Pikachu", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.29f, 0.25f, 0.25f), 0.34f, matAmarilloPika, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        GameObject orejaI = MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Pika_I", cabeza.transform, new Vector3(-0.24f, 0.62f, 0f), new Vector3(0.12f, 0.42f, 0.09f), matAmarilloPika, PrimitiveType.Capsule);
        orejaI.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
        MunecoRagdollHelpers.CrearDetalleVisual("Punta_Pika_I", orejaI.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.02f, 0.34f, 1.02f), matNegro, PrimitiveType.Capsule);

        GameObject orejaD = MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Pika_D", cabeza.transform, new Vector3(0.24f, 0.62f, 0f), new Vector3(0.12f, 0.42f, 0.09f), matAmarilloPika, PrimitiveType.Capsule);
        orejaD.transform.localRotation = Quaternion.Euler(0f, 0f, -18f);
        MunecoRagdollHelpers.CrearDetalleVisual("Punta_Pika_D", orejaD.transform, new Vector3(0f, 0.34f, 0f), new Vector3(1.02f, 0.34f, 1.02f), matNegro, PrimitiveType.Capsule);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.14f);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Pika_I", cabeza.transform, new Vector3(-0.30f, -0.05f, 0.43f), new Vector3(0.15f, 0.15f, 0.07f), matRojoMejilla, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Pika_D", cabeza.transform, new Vector3(0.30f, -0.05f, 0.43f), new Vector3(0.15f, 0.15f, 0.07f), matRojoMejilla, PrimitiveType.Sphere);

        GameObject cola = MunecoRagdollHelpers.CrearDetalleVisual("Cola_Rayo_Pika", torso.transform, new Vector3(0f, 0.10f, -0.52f), new Vector3(0.08f, 0.55f, 0.24f), matAmarilloPika);
        cola.transform.localRotation = Quaternion.Euler(-28f, 0f, 15f);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matAmarilloPika, phys);
    }

    static void ConstruirHelloKitty(
        Transform raiz, MunecoRagdollSack comp,
        Material matBlancoKitty, Material matOjos, PhysicsMaterial phys)
    {
        Material matLazoRojo = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.92f, 0.12f, 0.18f));
        Material matPetoAzul = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.20f, 0.44f, 0.84f));
        Material matNarizAmarilla = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.98f, 0.80f, 0.12f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Kitty", raiz, Vector3.zero, new Vector3(0.23f, 0.24f, 0.19f), 0.40f, matPetoAzul, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Kitty", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.32f, 0.24f, 0.25f), 0.34f, matBlancoKitty, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 25f);

        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Kitty_I", cabeza.transform, new Vector3(-0.28f, 0.46f, 0f), new Vector3(0.18f, 0.22f, 0.14f), matBlancoKitty);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Kitty_D", cabeza.transform, new Vector3(0.28f, 0.46f, 0f), new Vector3(0.18f, 0.22f, 0.14f), matBlancoKitty);

        MunecoRagdollHelpers.CrearDetalleVisual("Lazo_Kitty_Centro", cabeza.transform, new Vector3(0.26f, 0.38f, 0.26f), new Vector3(0.10f, 0.10f, 0.08f), matLazoRojo, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lazo_Kitty_AlaI", cabeza.transform, new Vector3(0.16f, 0.40f, 0.25f), new Vector3(0.14f, 0.14f, 0.07f), matLazoRojo, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lazo_Kitty_AlaD", cabeza.transform, new Vector3(0.36f, 0.36f, 0.25f), new Vector3(0.14f, 0.14f, 0.07f), matLazoRojo, PrimitiveType.Sphere);

        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Kitty_I", cabeza.transform, new Vector3(-0.22f, 0.02f, 0.47f), new Vector3(0.09f, 0.13f, 0.06f), matOjos, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Kitty_D", cabeza.transform, new Vector3(0.22f, 0.02f, 0.47f), new Vector3(0.09f, 0.13f, 0.06f), matOjos, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Nariz_Kitty", cabeza.transform, new Vector3(0f, -0.08f, 0.48f), new Vector3(0.11f, 0.07f, 0.06f), matNarizAmarilla, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matBlancoKitty, phys);
    }

    static void ConstruirPochita(
        Transform raiz, MunecoRagdollSack comp,
        Material matNaranjaPochita, Material matOjos, Material matMetalHoja, PhysicsMaterial phys)
    {
        Material matAsaNegra = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.12f, 0.12f, 0.14f));

        GameObject cuerpo = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_Pochita", raiz, Vector3.zero, new Vector3(0.26f, 0.24f, 0.34f), 0.50f, matNaranjaPochita, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(cuerpo.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Hoja_Motosierra", cuerpo.transform, new Vector3(0f, 0.14f, 0.62f), new Vector3(0.08f, 0.22f, 0.54f), matMetalHoja);
        MunecoRagdollHelpers.CrearDetalleVisual("Asa_Pochita_Sup", cuerpo.transform, new Vector3(0f, 0.64f, -0.05f), new Vector3(0.10f, 0.09f, 0.48f), matAsaNegra);
        MunecoRagdollHelpers.CrearDetalleVisual("Asa_Pochita_Front", cuerpo.transform, new Vector3(0f, 0.52f, 0.16f), new Vector3(0.10f, 0.24f, 0.09f), matAsaNegra);
        MunecoRagdollHelpers.CrearDetalleVisual("Asa_Pochita_Back", cuerpo.transform, new Vector3(0f, 0.52f, -0.26f), new Vector3(0.10f, 0.24f, 0.09f), matAsaNegra);

        MunecoRagdollHelpers.CrearDetalleVisual("Cola_Anilla_Pochita", cuerpo.transform, new Vector3(0f, 0.12f, -0.54f), new Vector3(0.12f, 0.12f, 0.14f), matAsaNegra, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirCaraBasica(cuerpo.transform, matOjos, matOjos, 0.46f, 0.13f, -0.04f);

        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Pochita_FI", cuerpo.transform, new Vector3(-0.26f, -0.44f, 0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Pochita_FD", cuerpo.transform, new Vector3(0.26f, -0.44f, 0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Pochita_BI", cuerpo.transform, new Vector3(-0.26f, -0.44f, -0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Pochita_BD", cuerpo.transform, new Vector3(0.26f, -0.44f, -0.24f), new Vector3(0.20f, 0.24f, 0.18f), matNaranjaPochita, PrimitiveType.Capsule);
    }

    static void ConstruirChopper(
        Transform raiz, MunecoRagdollSack comp,
        Material matMarronReno, Material matOjos, PhysicsMaterial phys)
    {
        Material matGorroRosa = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.42f, 0.62f));
        Material matNarizAzul = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.14f, 0.46f, 0.92f));
        Material matBlancoCruz = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.98f, 0.98f, 0.99f));
        Material matCuerno = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.32f, 0.20f, 0.12f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Chopper", raiz, Vector3.zero, new Vector3(0.20f, 0.20f, 0.17f), 0.35f, matMarronReno, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Chopper", raiz, new Vector3(0f, 0.23f, 0.01f), new Vector3(0.26f, 0.22f, 0.24f), 0.30f, matMarronReno, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        MunecoRagdollHelpers.CrearDetalleVisual("Gorro_Chopper_Ala", cabeza.transform, new Vector3(0f, 0.42f, 0f), new Vector3(1.25f, 0.18f, 1.25f), matGorroRosa, PrimitiveType.Cylinder);
        MunecoRagdollHelpers.CrearDetalleVisual("Gorro_Chopper_Copa", cabeza.transform, new Vector3(0f, 0.68f, 0f), new Vector3(0.92f, 0.42f, 0.92f), matGorroRosa, PrimitiveType.Cylinder);
        MunecoRagdollHelpers.CrearDetalleVisual("Cruz_Chopper_V", cabeza.transform, new Vector3(0f, 0.68f, 0.47f), new Vector3(0.08f, 0.24f, 0.05f), matBlancoCruz);
        MunecoRagdollHelpers.CrearDetalleVisual("Cruz_Chopper_H", cabeza.transform, new Vector3(0f, 0.68f, 0.47f), new Vector3(0.24f, 0.08f, 0.05f), matBlancoCruz);

        MunecoRagdollHelpers.CrearDetalleVisual("Cuerno_Chopper_I", cabeza.transform, new Vector3(-0.66f, 0.48f, 0f), new Vector3(0.28f, 0.12f, 0.08f), matCuerno);
        MunecoRagdollHelpers.CrearDetalleVisual("Cuerno_Chopper_D", cabeza.transform, new Vector3(0.66f, 0.48f, 0f), new Vector3(0.28f, 0.12f, 0.08f), matCuerno);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.14f);
        MunecoRagdollHelpers.CrearDetalleVisual("Nariz_Azul_Chopper", cabeza.transform, new Vector3(0f, -0.05f, 0.49f), new Vector3(0.14f, 0.11f, 0.10f), matNarizAzul, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matMarronReno, phys);
    }

    static void ConstruirKirby(
        Transform raiz, MunecoRagdollSack comp,
        Material matRosaKirby, Material matOjosAzules, PhysicsMaterial phys)
    {
        Material matZapatoRojo = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.88f, 0.14f, 0.22f));
        Material matMejilla = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.36f, 0.56f));

        GameObject esfera = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_Kirby", raiz, Vector3.zero, new Vector3(0.32f, 0.31f, 0.31f), 0.58f, matRosaKirby, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(esfera.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Brazo_Kirby_I", esfera.transform, new Vector3(-0.48f, 0.05f, 0.05f), new Vector3(0.26f, 0.22f, 0.22f), matRosaKirby, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Brazo_Kirby_D", esfera.transform, new Vector3(0.48f, 0.05f, 0.05f), new Vector3(0.26f, 0.22f, 0.22f), matRosaKirby, PrimitiveType.Sphere);

        MunecoRagdollHelpers.CrearDetalleVisual("Zapato_Kirby_I", esfera.transform, new Vector3(-0.24f, -0.45f, 0.14f), new Vector3(0.30f, 0.18f, 0.42f), matZapatoRojo, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Zapato_Kirby_D", esfera.transform, new Vector3(0.24f, -0.45f, 0.14f), new Vector3(0.30f, 0.18f, 0.42f), matZapatoRojo, PrimitiveType.Sphere);

        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Kirby_I", esfera.transform, new Vector3(-0.16f, 0.14f, 0.46f), new Vector3(0.09f, 0.19f, 0.06f), matOjosAzules, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Kirby_D", esfera.transform, new Vector3(0.16f, 0.14f, 0.46f), new Vector3(0.09f, 0.19f, 0.06f), matOjosAzules, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Kirby_I", esfera.transform, new Vector3(-0.28f, 0.02f, 0.44f), new Vector3(0.13f, 0.08f, 0.05f), matMejilla, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Kirby_D", esfera.transform, new Vector3(0.28f, 0.02f, 0.44f), new Vector3(0.13f, 0.08f, 0.05f), matMejilla, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Boca_Kirby", esfera.transform, new Vector3(0f, -0.08f, 0.48f), new Vector3(0.12f, 0.10f, 0.05f), matZapatoRojo, PrimitiveType.Sphere);
    }

    static void ConstruirStitch(
        Transform raiz, MunecoRagdollSack comp,
        Material matAzulStitch, Material matOjos, PhysicsMaterial phys)
    {
        Material matAzulClaro = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.56f, 0.78f, 0.96f));
        Material matInteriorOreja = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.92f, 0.52f, 0.72f));
        Material matNarizAzulOscuro = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.10f, 0.22f, 0.55f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Stitch", raiz, Vector3.zero, new Vector3(0.24f, 0.25f, 0.20f), 0.44f, matAzulStitch, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());
        MunecoRagdollHelpers.CrearDetalleVisual("Pecho_Stitch", torso.transform, new Vector3(0f, 0f, 0.42f), new Vector3(0.62f, 0.68f, 0.24f), matAzulClaro, PrimitiveType.Sphere);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Stitch", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.30f, 0.24f, 0.26f), 0.34f, matAzulStitch, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 26f);

        GameObject orejaI = MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Stitch_I", cabeza.transform, new Vector3(-0.56f, 0.36f, 0f), new Vector3(0.46f, 0.22f, 0.08f), matAzulStitch, PrimitiveType.Capsule);
        orejaI.transform.localRotation = Quaternion.Euler(0f, 0f, 28f);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Int_I", orejaI.transform, new Vector3(0f, 0f, 0.25f), new Vector3(0.75f, 0.65f, 0.65f), matInteriorOreja, PrimitiveType.Capsule);

        GameObject orejaD = MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Stitch_D", cabeza.transform, new Vector3(0.56f, 0.36f, 0f), new Vector3(0.46f, 0.22f, 0.08f), matAzulStitch, PrimitiveType.Capsule);
        orejaD.transform.localRotation = Quaternion.Euler(0f, 0f, -28f);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Int_D", orejaD.transform, new Vector3(0f, 0f, 0.25f), new Vector3(0.75f, 0.65f, 0.65f), matInteriorOreja, PrimitiveType.Capsule);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.17f);
        MunecoRagdollHelpers.CrearDetalleVisual("Nariz_Stitch", cabeza.transform, new Vector3(0f, -0.02f, 0.49f), new Vector3(0.20f, 0.14f, 0.09f), matNarizAzulOscuro, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matAzulStitch, phys);
    }

    static void ConstruirSnoopy(
        Transform raiz, MunecoRagdollSack comp,
        Material matBlancoSnoopy, Material matOjos, PhysicsMaterial phys)
    {
        Material matNegro = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.08f, 0.08f, 0.09f));
        Material matCollarRojo = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.88f, 0.14f, 0.16f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Snoopy", raiz, Vector3.zero, new Vector3(0.22f, 0.24f, 0.19f), 0.40f, matBlancoSnoopy, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());
        MunecoRagdollHelpers.CrearDetalleVisual("Collar_Snoopy", torso.transform, new Vector3(0f, 0.44f, 0f), new Vector3(0.85f, 0.14f, 0.85f), matCollarRojo, PrimitiveType.Cylinder);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Snoopy", raiz, new Vector3(0f, 0.24f, 0.04f), new Vector3(0.24f, 0.22f, 0.32f), 0.32f, matBlancoSnoopy, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, -0.08f), 26f);

        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Snoopy_I", cabeza.transform, new Vector3(-0.46f, -0.05f, -0.05f), new Vector3(0.14f, 0.44f, 0.26f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Snoopy_D", cabeza.transform, new Vector3(0.46f, -0.05f, -0.05f), new Vector3(0.14f, 0.44f, 0.26f), matNegro, PrimitiveType.Sphere);

        MunecoRagdollHelpers.CrearDetalleVisual("Nariz_Snoopy", cabeza.transform, new Vector3(0f, 0.08f, 0.49f), new Vector3(0.16f, 0.13f, 0.12f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Snoopy_I", cabeza.transform, new Vector3(-0.22f, 0.16f, 0.24f), new Vector3(0.08f, 0.12f, 0.08f), matOjos, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Ojo_Snoopy_D", cabeza.transform, new Vector3(0.22f, 0.16f, 0.24f), new Vector3(0.08f, 0.12f, 0.08f), matOjos, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matBlancoSnoopy, phys);
    }

    static void ConstruirBMO(
        Transform raiz, MunecoRagdollSack comp,
        Material matTurquesaBMO, Material matOjos, PhysicsMaterial phys)
    {
        Material matPantalla = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.76f, 0.94f, 0.84f));
        Material matBotonAmarillo = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.98f, 0.84f, 0.16f));
        Material matBotonRojo = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.92f, 0.22f, 0.24f));
        Material matBotonAzul = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.22f, 0.56f, 0.94f));

        GameObject caja = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_BMO", raiz, Vector3.zero, new Vector3(0.25f, 0.31f, 0.18f), 0.54f, matTurquesaBMO, phys, PrimitiveType.Cube);
        comp.AsignarTorso(caja.GetComponent<Rigidbody>());

        MunecoRagdollHelpers.CrearDetalleVisual("Pantalla_BMO", caja.transform, new Vector3(0f, 0.20f, 0.49f), new Vector3(0.76f, 0.42f, 0.06f), matPantalla);
        MunecoRagdollHelpers.AñadirCaraBasica(caja.transform, matOjos, matOjos, 0.52f, 0.09f, 0.23f);

        MunecoRagdollHelpers.CrearDetalleVisual("Cruceta_BMO_H", caja.transform, new Vector3(-0.22f, -0.20f, 0.51f), new Vector3(0.20f, 0.06f, 0.05f), matBotonAmarillo);
        MunecoRagdollHelpers.CrearDetalleVisual("Cruceta_BMO_V", caja.transform, new Vector3(-0.22f, -0.20f, 0.51f), new Vector3(0.06f, 0.20f, 0.05f), matBotonAmarillo);
        MunecoRagdollHelpers.CrearDetalleVisual("Boton_Rojo_BMO", caja.transform, new Vector3(0.22f, -0.16f, 0.51f), new Vector3(0.11f, 0.11f, 0.06f), matBotonRojo, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Boton_Azul_BMO", caja.transform, new Vector3(0.12f, -0.28f, 0.51f), new Vector3(0.09f, 0.09f, 0.06f), matBotonAzul, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matTurquesaBMO, phys);
    }

    static void ConstruirGrogu(
        Transform raiz, MunecoRagdollSack comp,
        Material matVerdeGrogu, Material matOjos, PhysicsMaterial phys)
    {
        Material matTunicaBeige = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.78f, 0.68f, 0.52f));
        Material matCuelloBeige = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.86f, 0.78f, 0.64f));

        GameObject tunica = MunecoRagdollHelpers.CrearParteFisica("Tunica_Grogu", raiz, Vector3.zero, new Vector3(0.25f, 0.25f, 0.21f), 0.44f, matTunicaBeige, phys);
        comp.AsignarTorso(tunica.GetComponent<Rigidbody>());
        MunecoRagdollHelpers.CrearDetalleVisual("Cuello_Tunica_Grogu", tunica.transform, new Vector3(0f, 0.42f, 0f), new Vector3(0.95f, 0.22f, 0.95f), matCuelloBeige, PrimitiveType.Cylinder);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Grogu", raiz, new Vector3(0f, 0.23f, 0.01f), new Vector3(0.28f, 0.21f, 0.24f), 0.30f, matVerdeGrogu, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.42f, 0f), 25f);

        GameObject orejaI = MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Grogu_I", cabeza.transform, new Vector3(-0.66f, 0.05f, 0f), new Vector3(0.58f, 0.20f, 0.08f), matVerdeGrogu, PrimitiveType.Capsule);
        orejaI.transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
        GameObject orejaD = MunecoRagdollHelpers.CrearDetalleVisual("Oreja_Grogu_D", cabeza.transform, new Vector3(0.66f, 0.05f, 0f), new Vector3(0.58f, 0.20f, 0.08f), matVerdeGrogu, PrimitiveType.Capsule);
        orejaD.transform.localRotation = Quaternion.Euler(0f, 0f, 8f);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.19f, 0.04f);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matTunicaBeige, phys);
    }
}