using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class MaquinaGarrasConstructor
{
    public struct ReferenciasCabina
    {
        public Transform raizMaquina;
        public Transform carroSuperior;
        public Transform puntoSalidaPremio;
        public Rigidbody rbCarro;
        public Rigidbody rbCabezalGarra;
        public ConfigurableJoint cableJoint;
        public List<HingeJoint> dedosJoints;
        public Transform joystickPalanca;
        public TextMesh textoDisplay;
        public AudioSource audioSource;
    }

    public static ReferenciasCabina ConstruirMaquinaModular(Transform padreScript, int costeTickets, float largoCableInicial)
    {
        ReferenciasCabina refs = new ReferenciasCabina
        {
            dedosJoints = new List<HingeJoint>()
        };

        GameObject raiz = new GameObject("Maquina_Garras_Modular");
        raiz.transform.SetParent(padreScript);
        raiz.transform.localPosition = Vector3.zero;
        raiz.transform.localRotation = Quaternion.identity;
        refs.raizMaquina = raiz.transform;

        refs.audioSource = raiz.AddComponent<AudioSource>();
        refs.audioSource.playOnAwake = false;
        refs.audioSource.spatialBlend = 0.2f;

        Material matGabineteRojo = MaquinaGarrasConfig.CrearMaterialHDRP(new Color(0.55f, 0.08f, 0.10f), 0.55f, 0.25f);
        Material matMetalCromo = MaquinaGarrasConfig.CrearMaterialHDRP(new Color(0.65f, 0.67f, 0.72f), 0.82f, 0.92f);
        Material matSueloMunecos = MaquinaGarrasConfig.CrearMaterialHDRP(new Color(0.16f, 0.22f, 0.32f), 0.25f, 0.05f);
        Material matSueloDesnivel = MaquinaGarrasConfig.CrearMaterialHDRP(new Color(0.88f, 0.65f, 0.15f), 0.45f, 0.20f);
        Material matTraseraCabina = MaquinaGarrasConfig.CrearMaterialHDRP(new Color(0.06f, 0.07f, 0.09f), 0.35f, 0.40f);
        Material matCristalHDRP = MaquinaGarrasConfig.CrearMaterialCristalHDRP();
        Material matGarra = MaquinaGarrasConfig.CrearMaterialHDRP(new Color(0.78f, 0.80f, 0.84f), 0.85f, 0.95f);

        float anchoTotal = MaquinaGarrasConfig.ANCHO_AREA_MUNECOS + MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL;
        float medioX = anchoTotal * 0.5f;
        float medioZ = MaquinaGarrasConfig.FONDO_MAQUINA * 0.5f;

        float xDivision = -medioX + MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL;
        float centroXMunecos = xDivision + (MaquinaGarrasConfig.ANCHO_AREA_MUNECOS * 0.5f);
        float centroXDesnivel = -medioX + (MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL * 0.5f);

        refs.joystickPalanca = ConstruirPiezaAreaMunecos(
            raiz.transform, centroXMunecos, xDivision, medioZ,
            matGabineteRojo, matSueloMunecos, matMetalCromo, matTraseraCabina);

        refs.puntoSalidaPremio = ConstruirPiezaAreaDesnivel(
            raiz.transform, centroXDesnivel, medioZ,
            matGabineteRojo, matSueloDesnivel, matMetalCromo, matTraseraCabina);

        Collider colTecho = ConstruirPiezaCerramientoCristal(
            raiz.transform, medioX, medioZ, xDivision,
            matMetalCromo, matCristalHDRP, matTraseraCabina, matGabineteRojo);

        ConstruirPiezaSistemaGarra(
            raiz.transform, medioZ, costeTickets, largoCableInicial,
            matMetalCromo, matGarra, colTecho, ref refs);

        return refs;
    }

    static Transform ConstruirPiezaAreaMunecos(
        Transform padre, float centroX, float xDivision, float medioZ,
        Material matGabinete, Material matSuelo, Material matCromo, Material matOscuro)
    {
        GameObject pieza1 = new GameObject("Pieza1_Area_Munecos");
        pieza1.transform.SetParent(padre);
        pieza1.transform.localPosition = Vector3.zero;

        float alturaBase = MaquinaGarrasConfig.ALTO_AREA_MUNECOS - 0.032f;
        MaquinaGarrasConfig.CrearBloque("Bloque_Base_Munecos",
            new Vector3(centroX, 0.002f + alturaBase * 0.5f, 0f),
            new Vector3(MaquinaGarrasConfig.ANCHO_AREA_MUNECOS, alturaBase, MaquinaGarrasConfig.FONDO_MAQUINA),
            matGabinete, pieza1.transform);

        MaquinaGarrasConfig.CrearBloque("Suelo_Area_Munecos",
            new Vector3(centroX, MaquinaGarrasConfig.ALTO_AREA_MUNECOS - 0.015f, 0f),
            new Vector3(MaquinaGarrasConfig.ANCHO_AREA_MUNECOS, 0.03f, MaquinaGarrasConfig.FONDO_MAQUINA),
            matSuelo, pieza1.transform);

        MaquinaGarrasConfig.CrearBloque("Reborde_Contencion_Desnivel",
            new Vector3(xDivision + 0.02f, MaquinaGarrasConfig.ALTO_AREA_MUNECOS + MaquinaGarrasConfig.ALTURA_BORDE_RETENCION * 0.5f, 0f),
            new Vector3(0.04f, MaquinaGarrasConfig.ALTURA_BORDE_RETENCION, MaquinaGarrasConfig.FONDO_MAQUINA - 0.02f),
            matCromo, pieza1.transform);

        MaquinaGarrasConfig.CrearBloque("Panel_Controles",
            new Vector3(centroX, MaquinaGarrasConfig.ALTO_AREA_MUNECOS - 0.06f, medioZ + 0.145f),
            new Vector3(MaquinaGarrasConfig.ANCHO_AREA_MUNECOS - 0.12f, 0.14f, 0.27f),
            matCromo, pieza1.transform);

        MaquinaGarrasConfig.CrearBloque("Base_Joystick",
            new Vector3(centroX - 0.35f, MaquinaGarrasConfig.ALTO_AREA_MUNECOS + 0.025f, medioZ + 0.145f),
            new Vector3(0.15f, 0.035f, 0.15f), matOscuro, pieza1.transform);

        GameObject pivoteJoy = new GameObject("Pivote_Joystick");
        pivoteJoy.transform.SetParent(pieza1.transform);
        pivoteJoy.transform.localPosition = new Vector3(centroX - 0.35f, MaquinaGarrasConfig.ALTO_AREA_MUNECOS + 0.035f, medioZ + 0.145f);

        GameObject paloJoy = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        paloJoy.transform.SetParent(pivoteJoy.transform);
        paloJoy.transform.localPosition = new Vector3(0f, 0.08f, 0f);
        paloJoy.transform.localScale = new Vector3(0.024f, 0.08f, 0.024f);
        paloJoy.GetComponent<MeshRenderer>().sharedMaterial = matCromo;

        GameObject bolaJoy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bolaJoy.transform.SetParent(pivoteJoy.transform);
        bolaJoy.transform.localPosition = new Vector3(0f, 0.17f, 0f);
        bolaJoy.transform.localScale = new Vector3(0.085f, 0.085f, 0.085f);
        bolaJoy.GetComponent<MeshRenderer>().sharedMaterial = matGabinete;

        MaquinaGarrasConfig.CrearBloque("Boton_Drop",
            new Vector3(centroX + 0.35f, MaquinaGarrasConfig.ALTO_AREA_MUNECOS + 0.035f, medioZ + 0.145f),
            new Vector3(0.15f, 0.055f, 0.15f), matGabinete, pieza1.transform);

        return pivoteJoy.transform;
    }

    static Transform ConstruirPiezaAreaDesnivel(
        Transform padre, float centroX, float medioZ,
        Material matGabinete, Material matSueloDesnivel, Material matCromo, Material matOscuro)
    {
        GameObject pieza2 = new GameObject("Pieza2_Area_Desnivel");
        pieza2.transform.SetParent(padre);
        pieza2.transform.localPosition = Vector3.zero;

        float alturaBase = MaquinaGarrasConfig.ALTO_AREA_DESNIVEL - 0.032f;
        MaquinaGarrasConfig.CrearBloque("Bloque_Base_Desnivel",
            new Vector3(centroX, 0.002f + alturaBase * 0.5f, 0f),
            new Vector3(MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL, alturaBase, MaquinaGarrasConfig.FONDO_MAQUINA),
            matGabinete, pieza2.transform);

        MaquinaGarrasConfig.CrearBloque("Suelo_Desnivel_Premio",
            new Vector3(centroX, MaquinaGarrasConfig.ALTO_AREA_DESNIVEL - 0.015f, 0f),
            new Vector3(MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL, 0.03f, MaquinaGarrasConfig.FONDO_MAQUINA),
            matSueloDesnivel, pieza2.transform);

        GameObject lblDropObj = new GameObject("Etiqueta_Zona_Caida");
        lblDropObj.transform.SetParent(pieza2.transform);
        lblDropObj.transform.localPosition = new Vector3(centroX, MaquinaGarrasConfig.ALTO_AREA_DESNIVEL + 0.18f, medioZ - 0.03f);
        lblDropObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        lblDropObj.transform.localScale = new Vector3(0.016f, 0.016f, 0.016f);
        TextMesh txtDrop = lblDropObj.AddComponent<TextMesh>();
        txtDrop.text = "ZONA DE PREMIO\n▼";
        txtDrop.fontSize = 36;
        txtDrop.fontStyle = FontStyle.Bold;
        txtDrop.alignment = TextAlignment.Center;
        txtDrop.anchor = TextAnchor.MiddleCenter;
        txtDrop.color = new Color(1.0f, 0.88f, 0.25f);

        float anchoMarco = 0.54f;
        float altoMarco = 0.30f;
        float grosorListon = 0.035f;
        float centroYMarco = 0.21f;
        float zMarco = medioZ + 0.015f;

        MaquinaGarrasConfig.CrearBloque("Marco_Salida_Izq", new Vector3(centroX - (anchoMarco - grosorListon) * 0.5f, centroYMarco, zMarco), new Vector3(grosorListon, altoMarco, 0.03f), matCromo, pieza2.transform);
        MaquinaGarrasConfig.CrearBloque("Marco_Salida_Der", new Vector3(centroX + (anchoMarco - grosorListon) * 0.5f, centroYMarco, zMarco), new Vector3(grosorListon, altoMarco, 0.03f), matCromo, pieza2.transform);
        MaquinaGarrasConfig.CrearBloque("Marco_Salida_Sup", new Vector3(centroX, centroYMarco + (altoMarco - grosorListon) * 0.5f, zMarco), new Vector3(anchoMarco, grosorListon, 0.03f), matCromo, pieza2.transform);
        MaquinaGarrasConfig.CrearBloque("Marco_Salida_Inf", new Vector3(centroX, centroYMarco - (altoMarco - grosorListon) * 0.5f, zMarco), new Vector3(anchoMarco, grosorListon, 0.03f), matCromo, pieza2.transform);
        MaquinaGarrasConfig.CrearBloque("Fondo_Boca_Salida", new Vector3(centroX, centroYMarco, medioZ + 0.006f), new Vector3(anchoMarco - grosorListon * 2f, altoMarco - grosorListon * 2f, 0.012f), matOscuro, pieza2.transform);

        GameObject salidaObj = new GameObject("Punto_Salida_Premio");
        salidaObj.transform.SetParent(pieza2.transform);
        salidaObj.transform.localPosition = new Vector3(centroX, centroYMarco, medioZ + 0.06f);

        GameObject triggerObj = new GameObject("Sensor_Area_Desnivel");
        triggerObj.transform.SetParent(pieza2.transform);
        triggerObj.transform.localPosition = new Vector3(centroX, MaquinaGarrasConfig.ALTO_AREA_DESNIVEL + 0.14f, 0f);
        BoxCollider boxTrigger = triggerObj.AddComponent<BoxCollider>();
        boxTrigger.isTrigger = true;
        boxTrigger.size = new Vector3(MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL - 0.08f, 0.24f, MaquinaGarrasConfig.FONDO_MAQUINA - 0.12f);
        triggerObj.AddComponent<SensorDesnivelPremio>();

        return salidaObj.transform;
    }

    static Collider ConstruirPiezaCerramientoCristal(
        Transform padre, float medioX, float medioZ, float xDivision,
        Material matMarco, Material matCristal, Material matTrasera, Material matTecho)
    {
        GameObject pieza3 = new GameObject("Pieza3_Cerramiento_Cristal");
        pieza3.transform.SetParent(padre);
        pieza3.transform.localPosition = Vector3.zero;

        List<Vector3> verts = new List<Vector3>();
        List<Vector2> uvs = new List<Vector2>();
        List<int> trisMarco = new List<int>();
        List<int> trisTrasera = new List<int>();

        float borde = 0.08f;
        float xIn = medioX - borde;
        float zIn = medioZ - borde;

        float yMinIzq = MaquinaGarrasConfig.ALTO_AREA_DESNIVEL;
        float yMinDer = MaquinaGarrasConfig.ALTO_AREA_MUNECOS;
        float yMax = MaquinaGarrasConfig.ALTO_TECHO;

        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(-medioX, yMinIzq, medioZ), new Vector3(-xIn, yMinIzq, medioZ), new Vector3(-xIn, yMax, medioZ), new Vector3(-medioX, yMax, medioZ));
        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(xIn, yMinDer, medioZ), new Vector3(medioX, yMinDer, medioZ), new Vector3(medioX, yMax, medioZ), new Vector3(xIn, yMax, medioZ));
        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(-xIn, yMax - borde, medioZ), new Vector3(xIn, yMax - borde, medioZ), new Vector3(xIn, yMax, medioZ), new Vector3(-xIn, yMax, medioZ));

        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(-medioX, yMinIzq, -medioZ), new Vector3(-medioX, yMinIzq, -zIn), new Vector3(-medioX, yMax, -zIn), new Vector3(-medioX, yMax, -medioZ));
        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(-medioX, yMinIzq, zIn), new Vector3(-medioX, yMinIzq, medioZ), new Vector3(-medioX, yMax, medioZ), new Vector3(-medioX, yMax, zIn));
        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(-medioX, yMax - borde, -zIn), new Vector3(-medioX, yMax - borde, zIn), new Vector3(-medioX, yMax, zIn), new Vector3(-medioX, yMax, -zIn));

        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(medioX, yMinDer, medioZ), new Vector3(medioX, yMinDer, zIn), new Vector3(medioX, yMax, zIn), new Vector3(medioX, yMax, medioZ));
        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(medioX, yMinDer, -zIn), new Vector3(medioX, yMinDer, -medioZ), new Vector3(medioX, yMax, -medioZ), new Vector3(medioX, yMax, -zIn));
        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisMarco, new Vector3(medioX, yMax - borde, zIn), new Vector3(medioX, yMax - borde, -zIn), new Vector3(medioX, yMax, -zIn), new Vector3(medioX, yMax, zIn));

        MaquinaGarrasConfig.AñadirQuad(verts, uvs, trisTrasera, new Vector3(medioX, yMinIzq, -medioZ), new Vector3(-medioX, yMinIzq, -medioZ), new Vector3(-medioX, yMax, -medioZ), new Vector3(medioX, yMax, -medioZ));

        Mesh mesh = new Mesh();
        mesh.name = "Malla_Marco_Cabina";
        mesh.subMeshCount = 2;
        mesh.SetVertices(verts);
        mesh.SetUVs(0, uvs);
        mesh.SetTriangles(trisMarco, 0);
        mesh.SetTriangles(trisTrasera, 1);
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        pieza3.AddComponent<MeshFilter>().sharedMesh = mesh;
        pieza3.AddComponent<MeshRenderer>().sharedMaterials = new Material[] { matMarco, matTrasera };

        float grosorCristal = 0.008f;
        float altoCristalIzq = (yMax - borde) - yMinIzq;
        float altoCristalDer = (yMax - borde) - yMinDer;

        float anchoFrontIzq = xDivision - (-xIn);
        CrearPanelCristal("Cristal_Frontal_Izq",
            new Vector3(-xIn + anchoFrontIzq * 0.5f, yMinIzq + altoCristalIzq * 0.5f, medioZ - 0.005f),
            new Vector3(anchoFrontIzq, altoCristalIzq, grosorCristal),
            matCristal, pieza3.transform);

        float anchoFrontDer = xIn - xDivision;
        CrearPanelCristal("Cristal_Frontal_Der",
            new Vector3(xDivision + anchoFrontDer * 0.5f, yMinDer + altoCristalDer * 0.5f, medioZ - 0.005f),
            new Vector3(anchoFrontDer, altoCristalDer, grosorCristal),
            matCristal, pieza3.transform);

        float largoLateral = zIn * 2f;
        CrearPanelCristal("Cristal_Lateral_Izq",
            new Vector3(-medioX + 0.005f, yMinIzq + altoCristalIzq * 0.5f, 0f),
            new Vector3(grosorCristal, altoCristalIzq, largoLateral),
            matCristal, pieza3.transform);

        CrearPanelCristal("Cristal_Lateral_Der",
            new Vector3(medioX - 0.005f, yMinDer + altoCristalDer * 0.5f, 0f),
            new Vector3(grosorCristal, altoCristalDer, largoLateral),
            matCristal, pieza3.transform);

        float altoTotal = yMax - yMinIzq;
        float centroY = (yMinIzq + yMax) * 0.5f;

        MaquinaGarrasConfig.AñadirParedCollider(pieza3, new Vector3(0f, centroY, medioZ + 0.04f), new Vector3(medioX * 2f + 0.16f, altoTotal, 0.08f));
        MaquinaGarrasConfig.AñadirParedCollider(pieza3, new Vector3(0f, centroY, -medioZ + 0.04f), new Vector3(medioX * 2f + 0.16f, altoTotal, 0.08f));
        MaquinaGarrasConfig.AñadirParedCollider(pieza3, new Vector3(-medioX - 0.04f, centroY, 0.04f), new Vector3(0.08f, altoTotal, medioZ * 2f + 0.08f));
        MaquinaGarrasConfig.AñadirParedCollider(pieza3, new Vector3(medioX + 0.04f, centroY, 0.04f), new Vector3(0.08f, altoTotal, medioZ * 2f + 0.08f));

        GameObject techo = MaquinaGarrasConfig.CrearBloque("Techo_Cabina",
            new Vector3(0f, MaquinaGarrasConfig.ALTO_TECHO + 0.13f, 0.015f),
            new Vector3(medioX * 2f + 0.04f, 0.26f, medioZ * 2f + 0.03f),
            matTecho, pieza3.transform);

        return techo.GetComponent<Collider>();
    }

    static void CrearPanelCristal(string nombre, Vector3 posLocal, Vector3 escala, Material matCristal, Transform padre)
    {
        GameObject panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
        panel.name = nombre;
        panel.transform.SetParent(padre);
        panel.transform.localPosition = posLocal;
        panel.transform.localScale = escala;
        Object.Destroy(panel.GetComponent<Collider>());

        MeshRenderer mr = panel.GetComponent<MeshRenderer>();
        mr.sharedMaterial = matCristal;
        mr.shadowCastingMode = ShadowCastingMode.Off;
        mr.receiveShadows = false;
    }

    static void ConstruirPiezaSistemaGarra(
        Transform padre, float medioZ, int costeTickets, float largoCableInicial,
        Material matCromo, Material matGarra, Collider colTecho, ref ReferenciasCabina refs)
    {
        GameObject pieza4 = new GameObject("Pieza4_Sistema_Garra");
        pieza4.transform.SetParent(padre);
        pieza4.transform.localPosition = Vector3.zero;

        GameObject carroObj = new GameObject("Carro_Puente_Garra");
        carroObj.transform.SetParent(pieza4.transform);
        carroObj.transform.localPosition = new Vector3(0.42f, 2.42f, 0f);
        refs.carroSuperior = carroObj.transform;

        GameObject visualCarro = MaquinaGarrasConfig.CrearBloque("Visual_Carro", Vector3.zero, new Vector3(0.26f, 0.09f, 0.26f), matCromo, refs.carroSuperior);
        Object.Destroy(visualCarro.GetComponent<Collider>());

        refs.rbCarro = carroObj.AddComponent<Rigidbody>();
        refs.rbCarro.isKinematic = true;

        GameObject cabezalObj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        cabezalObj.name = "Cabezal_Garra";
        cabezalObj.transform.SetParent(pieza4.transform);
        cabezalObj.transform.localPosition = new Vector3(0.42f, 2.12f, 0f);
        cabezalObj.transform.localScale = new Vector3(0.16f, 0.07f, 0.16f);
        cabezalObj.GetComponent<MeshRenderer>().sharedMaterial = matGarra;

        Collider colCabezal = cabezalObj.GetComponent<Collider>();
        if (colTecho != null && colCabezal != null)
        {
            Physics.IgnoreCollision(colCabezal, colTecho, true);
        }

        refs.rbCabezalGarra = cabezalObj.AddComponent<Rigidbody>();
        refs.rbCabezalGarra.mass = 2.4f;
        refs.rbCabezalGarra.linearDamping = 2.0f;
        refs.rbCabezalGarra.angularDamping = 4.0f;
        refs.rbCabezalGarra.interpolation = RigidbodyInterpolation.Interpolate;

        refs.cableJoint = cabezalObj.AddComponent<ConfigurableJoint>();
        refs.cableJoint.connectedBody = refs.rbCarro;
        refs.cableJoint.autoConfigureConnectedAnchor = false;
        refs.cableJoint.anchor = Vector3.zero;
        refs.cableJoint.connectedAnchor = Vector3.zero;
        refs.cableJoint.xMotion = ConfigurableJointMotion.Limited;
        refs.cableJoint.yMotion = ConfigurableJointMotion.Limited;
        refs.cableJoint.zMotion = ConfigurableJointMotion.Limited;
        refs.cableJoint.angularXMotion = ConfigurableJointMotion.Limited;
        refs.cableJoint.angularYMotion = ConfigurableJointMotion.Locked;
        refs.cableJoint.angularZMotion = ConfigurableJointMotion.Limited;

        refs.cableJoint.linearLimit = new SoftJointLimit { limit = largoCableInicial };
        SoftJointLimit angLim = new SoftJointLimit { limit = 15f };
        refs.cableJoint.lowAngularXLimit = new SoftJointLimit { limit = -15f };
        refs.cableJoint.highAngularXLimit = angLim;
        refs.cableJoint.angularZLimit = angLim;

        PhysicsMaterial physGarra = new PhysicsMaterial("GomaGarra_Phys")
        {
            dynamicFriction = 1.0f,
            staticFriction = 1.0f,
            bounciness = 0.0f,
            frictionCombine = PhysicsMaterialCombine.Maximum
        };

        List<Collider> collidersTodosDedos = new List<Collider>();

        for (int i = 0; i < 3; i++)
        {
            float anguloRad = i * 120f * Mathf.Deg2Rad;
            Vector3 dirRadial = new Vector3(Mathf.Cos(anguloRad), 0f, Mathf.Sin(anguloRad));

            GameObject dedoObj = new GameObject($"Dedo_Garra_{i}");
            dedoObj.transform.SetParent(pieza4.transform);
            dedoObj.transform.position = cabezalObj.transform.position + cabezalObj.transform.TransformDirection(dirRadial * 0.09f - Vector3.up * 0.04f);
            dedoObj.transform.rotation = cabezalObj.transform.rotation * Quaternion.Euler(0f, -i * 120f, 0f);

            GameObject falangeSup = MaquinaGarrasConfig.CrearBloque("Falange_Sup", new Vector3(0.065f, -0.10f, 0f), new Vector3(0.028f, 0.20f, 0.044f), matGarra, dedoObj.transform);
            falangeSup.transform.localRotation = Quaternion.Euler(0f, 0f, 24f);
            Collider colSup = falangeSup.GetComponent<Collider>();
            colSup.material = physGarra;

            GameObject falangeInf = MaquinaGarrasConfig.CrearBloque("Falange_Inf", new Vector3(0.038f, -0.25f, 0f), new Vector3(0.028f, 0.19f, 0.046f), matGarra, dedoObj.transform);
            falangeInf.transform.localRotation = Quaternion.Euler(0f, 0f, -30f);
            Collider colInf = falangeInf.GetComponent<Collider>();
            colInf.material = physGarra;

            collidersTodosDedos.Add(colSup);
            collidersTodosDedos.Add(colInf);

            if (colTecho != null)
            {
                Physics.IgnoreCollision(colSup, colTecho, true);
                Physics.IgnoreCollision(colInf, colTecho, true);
            }

            Rigidbody rbDedo = dedoObj.AddComponent<Rigidbody>();
            rbDedo.mass = 0.32f;
            rbDedo.linearDamping = 1.0f;
            rbDedo.angularDamping = 1.5f;
            rbDedo.interpolation = RigidbodyInterpolation.Interpolate;

            HingeJoint hinge = dedoObj.AddComponent<HingeJoint>();
            hinge.connectedBody = refs.rbCabezalGarra;
            hinge.anchor = Vector3.zero;
            hinge.axis = Vector3.forward;
            hinge.useLimits = true;
            hinge.limits = new JointLimits { min = -28f, max = 36f };
            refs.dedosJoints.Add(hinge);
        }

        // Evita que los 3 dedos se traben entre si al cerrarse
        for (int a = 0; a < collidersTodosDedos.Count; a++)
        {
            for (int b = a + 1; b < collidersTodosDedos.Count; b++)
            {
                Physics.IgnoreCollision(collidersTodosDedos[a], collidersTodosDedos[b], true);
            }
        }

        GameObject txtObj = new GameObject("Texto_Marquesina_Garra");
        txtObj.transform.SetParent(pieza4.transform);
        txtObj.transform.localPosition = new Vector3(0f, MaquinaGarrasConfig.ALTO_TECHO + 0.13f, medioZ + 0.04f);
        txtObj.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
        txtObj.transform.localScale = new Vector3(0.026f, 0.026f, 0.026f);

        string etiquetaTickets = costeTickets == 1 ? "1 TICKET" : $"{costeTickets} TICKETS";
        refs.textoDisplay = txtObj.AddComponent<TextMesh>();
        refs.textoDisplay.text = $"PULSA [E] ({etiquetaTickets})";
        refs.textoDisplay.fontSize = 44;
        refs.textoDisplay.fontStyle = FontStyle.Bold;
        refs.textoDisplay.alignment = TextAlignment.Center;
        refs.textoDisplay.anchor = TextAnchor.MiddleCenter;
        refs.textoDisplay.color = new Color(1f, 0.88f, 0.35f);

        GameObject luzObj = new GameObject("Luz_Urna_HDRP");
        luzObj.transform.SetParent(pieza4.transform);
        luzObj.transform.localPosition = new Vector3(0f, 2.50f, 0f);

        Light luzCabina = luzObj.AddComponent<Light>();
        luzCabina.type = LightType.Point;
        luzCabina.intensity = 900f;
        luzCabina.range = 4.8f;
        luzCabina.color = new Color(1f, 0.95f, 0.88f);

        HDAdditionalLightData hdLight = luzObj.AddComponent<HDAdditionalLightData>();
        hdLight.EnableShadows(true);
    }
}