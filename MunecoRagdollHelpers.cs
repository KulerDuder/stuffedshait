using UnityEngine;

public static class MunecoRagdollHelpers
{
    public static void AñadirCaraBasica(
        Transform padre,
        Material matOjo,
        Material matBoca,
        float zCara,
        float tamOjo,
        float offsetY = 0.06f)
    {
        GameObject ojoI = CrearDetalleVisual("Ojo_Izq", padre, new Vector3(-0.22f, offsetY, zCara), new Vector3(tamOjo, tamOjo, 0.08f), matOjo, PrimitiveType.Sphere);
        ojoI.transform.localRotation = Quaternion.Euler(0f, -15f, 0f);
        GameObject ojoD = CrearDetalleVisual("Ojo_Der", padre, new Vector3(0.22f, offsetY, zCara), new Vector3(tamOjo, tamOjo, 0.08f), matOjo, PrimitiveType.Sphere);
        ojoD.transform.localRotation = Quaternion.Euler(0f, 15f, 0f);

        CrearDetalleVisual("Boca_Sonrisa", padre, new Vector3(0f, offsetY - 0.22f, zCara + 0.01f), new Vector3(0.30f, 0.07f, 0.06f), matBoca);
    }

    public static void AñadirExtremidadesEstandar(
        Transform raiz,
        Rigidbody torsoRb,
        Material matTela,
        PhysicsMaterial phys)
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

    public static GameObject CrearParteFisica(
        string nombre,
        Transform padre,
        Vector3 posLocal,
        Vector3 escala,
        float masa,
        Material mat,
        PhysicsMaterial physMat,
        PrimitiveType forma = PrimitiveType.Capsule)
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

    public static void UnirConJoint(
        GameObject hijo,
        Rigidbody cuerpoConectado,
        Vector3 anchorLocal,
        float limiteAngular)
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

    public static GameObject CrearDetalleVisual(
        string nombre,
        Transform padre,
        Vector3 posLocal,
        Vector3 escalaLocal,
        Material mat,
        PrimitiveType forma = PrimitiveType.Cube)
    {
        GameObject obj = GameObject.CreatePrimitive(forma);
        obj.name = nombre;
        obj.transform.SetParent(padre);
        obj.transform.localPosition = posLocal;
        obj.transform.localScale = escalaLocal;
        Object.Destroy(obj.GetComponent<Collider>());
        obj.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return obj;
    }
}