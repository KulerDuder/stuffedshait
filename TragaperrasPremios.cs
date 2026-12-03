using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class TragaperrasPremios
{
    public static IEnumerator ExpulsarTicketsHaciaJugador(
        MonoBehaviour runner,
        int cantidad,
        Texture2D texturaTicket,
        Transform puntoSalidaTickets,
        Transform fallbackOrigen,
        Transform jugadorTransform,
        AudioSource audioSource,
        AudioClip sonidoRecogerTicket)
    {
        Vector3 origenChispas = puntoSalidaTickets != null ? puntoSalidaTickets.position : fallbackOrigen.position;
        Vector3 frenteChispas = puntoSalidaTickets != null ? puntoSalidaTickets.forward : Vector3.back;
        GenerarRafagaChispas(runner, origenChispas, frenteChispas, 16);

        int rachaSonido = 0;
        for (int i = 0; i < cantidad; i++)
        {
            int idxActual = rachaSonido++;
            runner.StartCoroutine(AnimarTicketIndividual(
                i, idxActual, texturaTicket, puntoSalidaTickets, fallbackOrigen,
                jugadorTransform, audioSource, sonidoRecogerTicket));
            yield return new WaitForSeconds(0.10f);
        }
    }

    public static void GenerarRafagaChispas(MonoBehaviour runner, Vector3 origen, Vector3 direccionFrente, int cantidad)
    {
        if (runner == null) return;
        for (int i = 0; i < cantidad; i++)
        {
            runner.StartCoroutine(AnimarChispaIndividual(origen, direccionFrente));
        }
    }

    static IEnumerator AnimarChispaIndividual(Vector3 origen, Vector3 direccionFrente)
    {
        GameObject chispa = GameObject.CreatePrimitive(PrimitiveType.Cube);
        chispa.name = "Chispa_Premio";
        Object.Destroy(chispa.GetComponent<Collider>());

        float tam = Random.Range(0.014f, 0.028f);
        chispa.transform.localScale = Vector3.one * tam;
        chispa.transform.position = origen + Random.insideUnitSphere * 0.05f;

        Material mat = TragaperrasConfig.CrearMaterialHDRP(new Color(1f, 0.88f, 0.25f), 0.9f, 0.1f);
        mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
        mat.SetColor("_EmissiveColor", new Color(1.0f, 0.78f, 0.18f) * 9.5f);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        HDMaterial.ValidateMaterial(mat);
        chispa.GetComponent<MeshRenderer>().material = mat;

        Vector3 vel = (direccionFrente * Random.Range(0.6f, 1.8f))
                    + (Vector3.up * Random.Range(0.8f, 2.2f))
                    + (Random.insideUnitSphere * 1.1f);
        Vector3 rotVel = Random.insideUnitSphere * 540f;

        float duracion = Random.Range(0.32f, 0.55f);
        float t = 0f;
        Vector3 escalaIni = chispa.transform.localScale;

        while (t < duracion)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracion);

            vel.y -= 6.5f * Time.deltaTime;
            chispa.transform.position += vel * Time.deltaTime;
            chispa.transform.Rotate(rotVel * Time.deltaTime);
            chispa.transform.localScale = escalaIni * (1f - p);
            yield return null;
        }

        Object.Destroy(chispa);
    }

    static IEnumerator AnimarTicketIndividual(
        int indice,
        int rachaPitch,
        Texture2D texturaTicket,
        Transform puntoSalidaTickets,
        Transform fallbackOrigen,
        Transform jugadorTransform,
        AudioSource audioSource,
        AudioClip sonidoRecogerTicket)
    {
        GameObject ticketObj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        ticketObj.name = $"Ticket_Premio_{indice}";
        Object.Destroy(ticketObj.GetComponent<Collider>());

        ticketObj.transform.localScale = new Vector3(0.24f, 0.012f, 0.12f);

        Material matTicket = TragaperrasConfig.CrearMaterialHDRP(new Color(1.0f, 0.82f, 0.22f), 0.35f, 0.1f);
        if (texturaTicket != null)
        {
            matTicket.SetTexture("_BaseColorMap", texturaTicket);
            matTicket.SetTexture("_MainTex", texturaTicket);
            matTicket.EnableKeyword("_EMISSIVE_COLOR_MAP");
            matTicket.SetTexture("_EmissiveColorMap", texturaTicket);
            matTicket.SetColor("_EmissiveColor", new Color(1.0f, 0.78f, 0.2f) * 1.6f);
            matTicket.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
            HDMaterial.ValidateMaterial(matTicket);
        }
        ticketObj.GetComponent<MeshRenderer>().material = matTicket;

        Vector3 origen = puntoSalidaTickets != null
            ? puntoSalidaTickets.position
            : (fallbackOrigen.position + Vector3.up * 0.95f);

        Vector3 salidaConDispersion = origen + (puntoSalidaTickets != null ? puntoSalidaTickets.right : Vector3.right) * Random.Range(-0.14f, 0.14f);
        ticketObj.transform.position = salidaConDispersion;

        Vector3 frenteMaquina = puntoSalidaTickets != null ? puntoSalidaTickets.forward : Vector3.back;
        Vector3 puntoPop = salidaConDispersion + frenteMaquina * Random.Range(0.45f, 0.65f) + Vector3.up * Random.Range(0.15f, 0.30f);

        float duracionPop = 0.22f;
        float t = 0f;
        Vector3 velGiro = new Vector3(Random.Range(360f, 620f), Random.Range(240f, 480f), Random.Range(-300f, 300f));

        while (t < duracionPop)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracionPop);
            float easeOut = 1f - Mathf.Pow(1f - p, 3f);

            Vector3 pos = Vector3.Lerp(salidaConDispersion, puntoPop, easeOut);
            pos.y += Mathf.Sin(p * Mathf.PI) * 0.12f;
            ticketObj.transform.position = pos;
            ticketObj.transform.Rotate(velGiro * Time.deltaTime);
            yield return null;
        }

        float duracionVuelo = 0.38f;
        t = 0f;
        Vector3 inicioVuelo = ticketObj.transform.position;
        Vector3 escalaInicial = ticketObj.transform.localScale;

        while (t < duracionVuelo)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracionVuelo);
            float easeIn = p * p * (2.2f * p - 1.2f);

            Vector3 destinoJugador = jugadorTransform != null
                ? jugadorTransform.position + Vector3.up * 0.25f
                : (inicioVuelo + frenteMaquina * 1.5f);

            Vector3 pos = Vector3.Lerp(inicioVuelo, destinoJugador, Mathf.Clamp01(easeIn));
            pos.y += Mathf.Sin(p * Mathf.PI) * 0.25f;

            ticketObj.transform.position = pos;
            ticketObj.transform.Rotate(velGiro * 1.5f * Time.deltaTime);

            if (p > 0.7f)
            {
                float factorEncoger = 1f - ((p - 0.7f) / 0.3f);
                ticketObj.transform.localScale = escalaInicial * Mathf.Max(0.05f, factorEncoger);
            }

            yield return null;
        }

        if (Tickets.Instance != null)
        {
            Tickets.Instance.AgregarTickets(1);
        }

        if (audioSource != null && sonidoRecogerTicket != null)
        {
            audioSource.pitch = 1.0f + (rachaPitch * 0.08f);
            audioSource.PlayOneShot(sonidoRecogerTicket, 0.85f);
        }

        Object.Destroy(ticketObj);
    }
}