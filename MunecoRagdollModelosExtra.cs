using UnityEngine;

public static class MunecoRagdollModelosExtra
{
    public static void ConstruirLincoln(
        Transform raiz, MunecoRagdollSack comp,
        Material matTrajeNegro, Material matOjos, PhysicsMaterial phys)
    {
        Material matPiel = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.80f, 0.68f));
        Material matBlanco = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.96f, 0.95f));
        Material matBarba = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.11f, 0.09f, 0.09f));
        Material matCinta = MunecoRagdollMateriales.CrearMaterialBotonPBR(new Color(0.18f, 0.18f, 0.22f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Lincoln", raiz, Vector3.zero, new Vector3(0.24f, 0.28f, 0.18f), 0.45f, matTrajeNegro, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        // Camisa blanca y pajarita
        MunecoRagdollHelpers.CrearDetalleVisual("Camisa_Lincoln", torso.transform, new Vector3(0f, 0.18f, 0.45f), new Vector3(0.32f, 0.48f, 0.12f), matBlanco);
        MunecoRagdollHelpers.CrearDetalleVisual("Pajarita_Lincoln", torso.transform, new Vector3(0f, 0.36f, 0.50f), new Vector3(0.26f, 0.09f, 0.07f), matBarba);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Lincoln", raiz, new Vector3(0f, 0.27f, 0.01f), new Vector3(0.27f, 0.26f, 0.25f), 0.34f, matPiel, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.45f, 0f), 26f);

        // Barba caracteristica alrededor de la mandibula
        MunecoRagdollHelpers.CrearDetalleVisual("Barba_Base", cabeza.transform, new Vector3(0f, -0.28f, 0.22f), new Vector3(0.76f, 0.34f, 0.66f), matBarba, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Patilla_Izq", cabeza.transform, new Vector3(-0.42f, -0.08f, 0.12f), new Vector3(0.16f, 0.42f, 0.36f), matBarba, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Patilla_Der", cabeza.transform, new Vector3(0.42f, -0.08f, 0.12f), new Vector3(0.16f, 0.42f, 0.36f), matBarba, PrimitiveType.Capsule);

        // Sombrero de copa alto
        MunecoRagdollHelpers.CrearDetalleVisual("Sombrero_Ala", cabeza.transform, new Vector3(0f, 0.44f, 0f), new Vector3(1.26f, 0.09f, 1.26f), matTrajeNegro, PrimitiveType.Cylinder);
        MunecoRagdollHelpers.CrearDetalleVisual("Sombrero_Copa", cabeza.transform, new Vector3(0f, 0.78f, 0f), new Vector3(0.76f, 0.58f, 0.76f), matTrajeNegro, PrimitiveType.Cylinder);
        MunecoRagdollHelpers.CrearDetalleVisual("Sombrero_Cinta", cabeza.transform, new Vector3(0f, 0.52f, 0f), new Vector3(0.79f, 0.11f, 0.79f), matCinta, PrimitiveType.Cylinder);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matBarba, 0.47f, 0.15f, 0.05f);
        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matTrajeNegro, phys);
    }

    public static void ConstruirMozart(
        Transform raiz, MunecoRagdollSack comp,
        Material matCasacaRoja, Material matOjos, PhysicsMaterial phys)
    {
        Material matPiel = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.97f, 0.84f, 0.74f));
        Material matPelucaBlanca = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.94f, 0.96f));
        Material matOro = MunecoRagdollMateriales.CrearMaterialMetalPBR(new Color(0.94f, 0.78f, 0.24f));
        Material matMejilla = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.54f, 0.64f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Mozart", raiz, Vector3.zero, new Vector3(0.24f, 0.27f, 0.18f), 0.44f, matCasacaRoja, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        // Chorreras blancas y botones dorados
        MunecoRagdollHelpers.CrearDetalleVisual("Chorrera_Mozart", torso.transform, new Vector3(0f, 0.22f, 0.47f), new Vector3(0.32f, 0.44f, 0.14f), matPelucaBlanca, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Boton_Mozart_1", torso.transform, new Vector3(-0.22f, 0.06f, 0.48f), new Vector3(0.08f, 0.08f, 0.06f), matOro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Boton_Mozart_2", torso.transform, new Vector3(0.22f, 0.06f, 0.48f), new Vector3(0.08f, 0.08f, 0.06f), matOro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Boton_Mozart_3", torso.transform, new Vector3(-0.22f, -0.14f, 0.48f), new Vector3(0.08f, 0.08f, 0.06f), matOro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Boton_Mozart_4", torso.transform, new Vector3(0.22f, -0.14f, 0.48f), new Vector3(0.08f, 0.08f, 0.06f), matOro, PrimitiveType.Sphere);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Mozart", raiz, new Vector3(0f, 0.26f, 0.01f), new Vector3(0.28f, 0.25f, 0.25f), 0.34f, matPiel, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.45f, 0f), 26f);

        // Peluca empolvada con rizos laterales y coleta
        MunecoRagdollHelpers.CrearDetalleVisual("Peluca_Top", cabeza.transform, new Vector3(0f, 0.28f, -0.06f), new Vector3(1.06f, 0.62f, 1.04f), matPelucaBlanca, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Rizo_Mozart_I1", cabeza.transform, new Vector3(-0.52f, 0.06f, -0.02f), new Vector3(0.24f, 0.24f, 0.34f), matPelucaBlanca, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Rizo_Mozart_I2", cabeza.transform, new Vector3(-0.50f, -0.14f, -0.02f), new Vector3(0.24f, 0.24f, 0.34f), matPelucaBlanca, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Rizo_Mozart_D1", cabeza.transform, new Vector3(0.52f, 0.06f, -0.02f), new Vector3(0.24f, 0.24f, 0.34f), matPelucaBlanca, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Rizo_Mozart_D2", cabeza.transform, new Vector3(0.50f, -0.14f, -0.02f), new Vector3(0.24f, 0.24f, 0.34f), matPelucaBlanca, PrimitiveType.Capsule);
        MunecoRagdollHelpers.CrearDetalleVisual("Coleta_Mozart", cabeza.transform, new Vector3(0f, -0.22f, -0.48f), new Vector3(0.22f, 0.44f, 0.22f), matPelucaBlanca, PrimitiveType.Capsule);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matMejilla, 0.47f, 0.15f, 0.03f);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Mozart_I", cabeza.transform, new Vector3(-0.30f, -0.06f, 0.43f), new Vector3(0.14f, 0.09f, 0.06f), matMejilla, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Mozart_D", cabeza.transform, new Vector3(0.30f, -0.06f, 0.43f), new Vector3(0.14f, 0.09f, 0.06f), matMejilla, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matCasacaRoja, phys);
    }

    public static void ConstruirEinstein(
        Transform raiz, MunecoRagdollSack comp,
        Material matSueterGris, Material matOjos, PhysicsMaterial phys)
    {
        Material matPiel = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.95f, 0.81f, 0.70f));
        Material matPeloBlanco = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.96f, 0.97f));
        Material matCuello = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.84f, 0.84f, 0.86f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Einstein", raiz, Vector3.zero, new Vector3(0.25f, 0.27f, 0.19f), 0.45f, matSueterGris, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());
        MunecoRagdollHelpers.CrearDetalleVisual("Cuello_Sueter_Einstein", torso.transform, new Vector3(0f, 0.40f, 0f), new Vector3(0.88f, 0.20f, 0.88f), matCuello, PrimitiveType.Cylinder);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Einstein", raiz, new Vector3(0f, 0.26f, 0.01f), new Vector3(0.28f, 0.25f, 0.25f), 0.34f, matPiel, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.45f, 0f), 26f);

        // Melena blanca alborotada en nube por los lados y atras
        MunecoRagdollHelpers.CrearDetalleVisual("Pelo_Einstein_I1", cabeza.transform, new Vector3(-0.52f, 0.18f, -0.05f), new Vector3(0.42f, 0.38f, 0.42f), matPeloBlanco, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pelo_Einstein_I2", cabeza.transform, new Vector3(-0.56f, -0.04f, -0.04f), new Vector3(0.40f, 0.36f, 0.40f), matPeloBlanco, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pelo_Einstein_D1", cabeza.transform, new Vector3(0.52f, 0.18f, -0.05f), new Vector3(0.42f, 0.38f, 0.42f), matPeloBlanco, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pelo_Einstein_D2", cabeza.transform, new Vector3(0.56f, -0.04f, -0.04f), new Vector3(0.40f, 0.36f, 0.40f), matPeloBlanco, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pelo_Einstein_Atras", cabeza.transform, new Vector3(0f, 0.08f, -0.36f), new Vector3(0.98f, 0.72f, 0.56f), matPeloBlanco, PrimitiveType.Sphere);

        // Ojos y bigote espeso blanco
        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matPiel, 0.47f, 0.15f, 0.08f);
        MunecoRagdollHelpers.CrearDetalleVisual("Bigote_Einstein", cabeza.transform, new Vector3(0f, -0.10f, 0.49f), new Vector3(0.44f, 0.15f, 0.14f), matPeloBlanco, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matSueterGris, phys);
    }

    public static void ConstruirNapoleon(
        Transform raiz, MunecoRagdollSack comp,
        Material matAbrigoAzul, Material matOjos, PhysicsMaterial phys)
    {
        Material matPiel = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.82f, 0.71f));
        Material matBlanco = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.96f, 0.96f, 0.96f));
        Material matRojo = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.86f, 0.16f, 0.20f));
        Material matNegro = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.10f, 0.10f, 0.12f));
        Material matOro = MunecoRagdollMateriales.CrearMaterialMetalPBR(new Color(0.95f, 0.78f, 0.22f));

        GameObject torso = MunecoRagdollHelpers.CrearParteFisica("Torso_Napoleon", raiz, Vector3.zero, new Vector3(0.24f, 0.26f, 0.19f), 0.44f, matAbrigoAzul, phys);
        comp.AsignarTorso(torso.GetComponent<Rigidbody>());

        // Chaleco blanco, solapas rojas y charreteras doradas
        MunecoRagdollHelpers.CrearDetalleVisual("Chaleco_Napoleon", torso.transform, new Vector3(0f, 0.04f, 0.45f), new Vector3(0.42f, 0.72f, 0.12f), matBlanco);
        MunecoRagdollHelpers.CrearDetalleVisual("Solapa_Napoleon_I", torso.transform, new Vector3(-0.24f, 0.08f, 0.47f), new Vector3(0.13f, 0.62f, 0.10f), matRojo);
        MunecoRagdollHelpers.CrearDetalleVisual("Solapa_Napoleon_D", torso.transform, new Vector3(0.24f, 0.08f, 0.47f), new Vector3(0.13f, 0.62f, 0.10f), matRojo);
        MunecoRagdollHelpers.CrearDetalleVisual("Charretera_I", torso.transform, new Vector3(-0.54f, 0.36f, 0f), new Vector3(0.24f, 0.12f, 0.32f), matOro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Charretera_D", torso.transform, new Vector3(0.54f, 0.36f, 0f), new Vector3(0.24f, 0.12f, 0.32f), matOro, PrimitiveType.Sphere);

        GameObject cabeza = MunecoRagdollHelpers.CrearParteFisica("Cabeza_Napoleon", raiz, new Vector3(0f, 0.25f, 0.01f), new Vector3(0.27f, 0.25f, 0.25f), 0.34f, matPiel, phys, PrimitiveType.Sphere);
        MunecoRagdollHelpers.UnirConJoint(cabeza, comp.TorsoRb, new Vector3(0f, -0.45f, 0f), 26f);

        // Bicornio historico puesto de lado con escarapela tricolor
        MunecoRagdollHelpers.CrearDetalleVisual("Bicornio_Ala", cabeza.transform, new Vector3(0f, 0.46f, 0.02f), new Vector3(1.56f, 0.36f, 0.48f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Bicornio_Copa", cabeza.transform, new Vector3(0f, 0.56f, 0.02f), new Vector3(0.92f, 0.36f, 0.42f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Escarapela_Azul", cabeza.transform, new Vector3(0.18f, 0.52f, 0.24f), new Vector3(0.16f, 0.16f, 0.06f), matAbrigoAzul, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Escarapela_Blanca", cabeza.transform, new Vector3(0.18f, 0.52f, 0.25f), new Vector3(0.11f, 0.11f, 0.06f), matBlanco, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Escarapela_Roja", cabeza.transform, new Vector3(0.18f, 0.52f, 0.26f), new Vector3(0.06f, 0.06f, 0.06f), matRojo, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirCaraBasica(cabeza.transform, matOjos, matOjos, 0.47f, 0.15f, 0.03f);
        MunecoRagdollHelpers.AñadirExtremidadesEstandar(raiz, comp.TorsoRb, matAbrigoAzul, phys);
    }

    public static void ConstruirMariquita(
        Transform raiz, MunecoRagdollSack comp,
        Material matRojoCaparazon, Material matOjos, PhysicsMaterial phys)
    {
        Material matNegro = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.11f, 0.10f, 0.13f));
        Material matMejillaRosa = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(new Color(0.98f, 0.52f, 0.68f));

        // Cuerpo gordito de peluche
        GameObject cuerpo = MunecoRagdollHelpers.CrearParteFisica("Cuerpo_Mariquita", raiz, Vector3.zero, new Vector3(0.32f, 0.28f, 0.34f), 0.52f, matRojoCaparazon, phys, PrimitiveType.Sphere);
        comp.AsignarTorso(cuerpo.GetComponent<Rigidbody>());

        // Barriguita suave oscura
        MunecoRagdollHelpers.CrearDetalleVisual("Barriga_Mariquita", cuerpo.transform, new Vector3(0f, -0.24f, 0f), new Vector3(0.84f, 0.54f, 0.86f), matNegro, PrimitiveType.Sphere);

        // Linea central de los elitros y 6 lunares negros simetricos
        MunecoRagdollHelpers.CrearDetalleVisual("Linea_Elitros", cuerpo.transform, new Vector3(0f, 0.16f, -0.06f), new Vector3(0.05f, 0.72f, 0.88f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lunar_I1", cuerpo.transform, new Vector3(-0.26f, 0.34f, 0.04f), new Vector3(0.16f, 0.14f, 0.16f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lunar_D1", cuerpo.transform, new Vector3(0.26f, 0.34f, 0.04f), new Vector3(0.16f, 0.14f, 0.16f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lunar_I2", cuerpo.transform, new Vector3(-0.34f, 0.14f, -0.20f), new Vector3(0.18f, 0.16f, 0.18f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lunar_D2", cuerpo.transform, new Vector3(0.34f, 0.14f, -0.20f), new Vector3(0.18f, 0.16f, 0.18f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lunar_I3", cuerpo.transform, new Vector3(-0.22f, -0.04f, -0.38f), new Vector3(0.15f, 0.14f, 0.15f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Lunar_D3", cuerpo.transform, new Vector3(0.22f, -0.04f, -0.38f), new Vector3(0.15f, 0.14f, 0.15f), matNegro, PrimitiveType.Sphere);

        // Cabecita negra frontal con cara super mona y antenitas con bolitas
        GameObject cabecita = MunecoRagdollHelpers.CrearDetalleVisual("Cabeza_Mariquita", cuerpo.transform, new Vector3(0f, 0.04f, 0.42f), new Vector3(0.56f, 0.52f, 0.42f), matNegro, PrimitiveType.Sphere);

        GameObject antI = MunecoRagdollHelpers.CrearDetalleVisual("Antena_Mariquita_I", cabecita.transform, new Vector3(-0.24f, 0.58f, 0.05f), new Vector3(0.08f, 0.42f, 0.08f), matNegro, PrimitiveType.Capsule);
        antI.transform.localRotation = Quaternion.Euler(14f, 0f, 22f);
        MunecoRagdollHelpers.CrearDetalleVisual("Punta_Antena_I", antI.transform, new Vector3(0f, 0.48f, 0f), new Vector3(2.2f, 0.45f, 2.2f), matRojoCaparazon, PrimitiveType.Sphere);

        GameObject antD = MunecoRagdollHelpers.CrearDetalleVisual("Antena_Mariquita_D", cabecita.transform, new Vector3(0.24f, 0.58f, 0.05f), new Vector3(0.08f, 0.42f, 0.08f), matNegro, PrimitiveType.Capsule);
        antD.transform.localRotation = Quaternion.Euler(14f, 0f, -22f);
        MunecoRagdollHelpers.CrearDetalleVisual("Punta_Antena_D", antD.transform, new Vector3(0f, 0.48f, 0f), new Vector3(2.2f, 0.45f, 2.2f), matRojoCaparazon, PrimitiveType.Sphere);

        MunecoRagdollHelpers.AñadirCaraBasica(cabecita.transform, matOjos, matMejillaRosa, 0.46f, 0.20f, 0.06f);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Mariquita_I", cabecita.transform, new Vector3(-0.34f, -0.06f, 0.40f), new Vector3(0.18f, 0.11f, 0.08f), matMejillaRosa, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Mejilla_Mariquita_D", cabecita.transform, new Vector3(0.34f, -0.06f, 0.40f), new Vector3(0.18f, 0.11f, 0.08f), matMejillaRosa, PrimitiveType.Sphere);

        // 4 patitas cortas de peluche
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Mariquita_FI", cuerpo.transform, new Vector3(-0.28f, -0.44f, 0.22f), new Vector3(0.18f, 0.20f, 0.18f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Mariquita_FD", cuerpo.transform, new Vector3(0.28f, -0.44f, 0.22f), new Vector3(0.18f, 0.20f, 0.18f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Mariquita_BI", cuerpo.transform, new Vector3(-0.28f, -0.44f, -0.22f), new Vector3(0.18f, 0.20f, 0.18f), matNegro, PrimitiveType.Sphere);
        MunecoRagdollHelpers.CrearDetalleVisual("Pata_Mariquita_BD", cuerpo.transform, new Vector3(0.28f, -0.44f, -0.22f), new Vector3(0.18f, 0.20f, 0.18f), matNegro, PrimitiveType.Sphere);
    }
}