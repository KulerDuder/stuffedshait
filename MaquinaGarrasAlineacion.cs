using System.Collections;
using UnityEngine;

public static class MaquinaGarrasAlineacion
{
    public static void ColocarEspaldaContraPared(
        Transform raizMaquina,
        MaquinaGarrasConfig.ParedDestino paredObjetivo,
        float desplazamientoLateralEnPared)
    {
        if (raizMaquina == null) return;

        SalaHDRPGenerator sala = Object.FindAnyObjectByType<SalaHDRPGenerator>();
        Vector3 centroSala = sala != null ? sala.transform.position : Vector3.zero;
        float mitadAnchoSala = sala != null ? sala.ancho * 0.5f : 6.0f;
        float mitadLargoSala = sala != null ? sala.largo * 0.5f : 6.0f;

        float medioX = (MaquinaGarrasConfig.ANCHO_AREA_MUNECOS + MaquinaGarrasConfig.ANCHO_AREA_DESNIVEL) * 0.5f;
        float medioZ = MaquinaGarrasConfig.FONDO_MAQUINA * 0.5f;

        float maxDesplazamientoZ = Mathf.Max(0f, mitadLargoSala - 0.70f - medioX);
        float maxDesplazamientoX = Mathf.Max(0f, mitadAnchoSala - 0.70f - medioX);

        MaquinaGarrasConfig.ParedDestino paredFinal = paredObjetivo;
        if (paredFinal == MaquinaGarrasConfig.ParedDestino.AutomaticaSegunPosicion)
        {
            paredFinal = MaquinaGarrasConfig.ParedDestino.ParedEste_MasX;
        }

        Vector3 dirHaciaPared = Vector3.right;
        Vector3 posBase = centroSala;
        float rotY = -90f;

        switch (paredFinal)
        {
            case MaquinaGarrasConfig.ParedDestino.ParedEste_MasX:
                dirHaciaPared = Vector3.right;
                rotY = -90f;
                float lateralE = Mathf.Clamp(desplazamientoLateralEnPared, -maxDesplazamientoZ, maxDesplazamientoZ);
                posBase = new Vector3(centroSala.x + mitadAnchoSala - medioZ - 0.002f, 0f, centroSala.z + lateralE);
                break;

            case MaquinaGarrasConfig.ParedDestino.ParedOeste_MenosX:
                dirHaciaPared = Vector3.left;
                rotY = 90f;
                float lateralO = Mathf.Clamp(desplazamientoLateralEnPared, -maxDesplazamientoZ, maxDesplazamientoZ);
                posBase = new Vector3(centroSala.x - mitadAnchoSala + medioZ + 0.002f, 0f, centroSala.z + lateralO);
                break;

            case MaquinaGarrasConfig.ParedDestino.ParedNorte_MasZ:
                dirHaciaPared = Vector3.forward;
                rotY = 180f;
                float lateralN = Mathf.Clamp(desplazamientoLateralEnPared, -maxDesplazamientoX, maxDesplazamientoX);
                posBase = new Vector3(centroSala.x + lateralN, 0f, centroSala.z + mitadLargoSala - medioZ - 0.002f);
                break;

            case MaquinaGarrasConfig.ParedDestino.ParedSur_MenosZ:
                dirHaciaPared = Vector3.back;
                rotY = 0f;
                float lateralS = Mathf.Clamp(desplazamientoLateralEnPared, -maxDesplazamientoX, maxDesplazamientoX);
                posBase = new Vector3(centroSala.x + lateralS, 0f, centroSala.z - mitadLargoSala + medioZ + 0.002f);
                break;
        }

        Vector3 origenRayo = new Vector3(
            paredFinal == MaquinaGarrasConfig.ParedDestino.ParedNorte_MasZ || paredFinal == MaquinaGarrasConfig.ParedDestino.ParedSur_MenosZ ? posBase.x : centroSala.x,
            1.5f,
            paredFinal == MaquinaGarrasConfig.ParedDestino.ParedEste_MasX || paredFinal == MaquinaGarrasConfig.ParedDestino.ParedOeste_MenosX ? posBase.z : centroSala.z
        );

        RaycastHit[] hits = Physics.RaycastAll(
            origenRayo,
            dirHaciaPared,
            100f,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore
        );

        float menorDist = float.MaxValue;
        float coordParedDetectada = float.NaN;

        foreach (RaycastHit h in hits)
        {
            if (h.collider == null) continue;
            if (h.collider.transform.IsChildOf(raizMaquina)) continue;
            if (h.collider.GetComponentInParent<CharacterController>() != null) continue;
            if (h.collider.GetComponentInParent<JugadorFPSProcedural>() != null) continue;
            if (h.collider.gameObject.name.Contains("Jugador")) continue;

            if (h.distance < menorDist)
            {
                menorDist = h.distance;
                coordParedDetectada = (paredFinal == MaquinaGarrasConfig.ParedDestino.ParedEste_MasX || paredFinal == MaquinaGarrasConfig.ParedDestino.ParedOeste_MenosX)
                    ? h.point.x
                    : h.point.z;
            }
        }

        if (!float.IsNaN(coordParedDetectada))
        {
            if (paredFinal == MaquinaGarrasConfig.ParedDestino.ParedEste_MasX)
                posBase.x = coordParedDetectada - medioZ - 0.002f;
            else if (paredFinal == MaquinaGarrasConfig.ParedDestino.ParedOeste_MenosX)
                posBase.x = coordParedDetectada + medioZ + 0.002f;
            else if (paredFinal == MaquinaGarrasConfig.ParedDestino.ParedNorte_MasZ)
                posBase.z = coordParedDetectada - medioZ - 0.002f;
            else if (paredFinal == MaquinaGarrasConfig.ParedDestino.ParedSur_MenosZ)
                posBase.z = coordParedDetectada + medioZ + 0.002f;
        }

        raizMaquina.position = posBase;
        raizMaquina.rotation = Quaternion.Euler(0f, rotY, 0f);
    }

    public static IEnumerator ReajustarTrasCargaSala(
        Transform raizMaquina,
        MaquinaGarrasConfig.ParedDestino paredObjetivo,
        float desplazamientoLateralEnPared)
    {
        float[] esperas = new float[] { 0f, 0.05f, 0.20f };
        foreach (float t in esperas)
        {
            if (t > 0f) yield return new WaitForSeconds(t);
            else yield return new WaitForFixedUpdate();

            Physics.SyncTransforms();
            Vector3 posAntes = raizMaquina.position;
            Quaternion rotAntes = raizMaquina.rotation;

            ColocarEspaldaContraPared(raizMaquina, paredObjetivo, desplazamientoLateralEnPared);

            Vector3 deltaPos = raizMaquina.position - posAntes;
            if (deltaPos.sqrMagnitude > 0.0001f || Quaternion.Angle(rotAntes, raizMaquina.rotation) > 0.1f)
            {
                foreach (MunecoRagdollSack m in raizMaquina.GetComponentsInChildren<MunecoRagdollSack>())
                {
                    m.transform.position += deltaPos;
                }
                Physics.SyncTransforms();
            }
        }
    }
}