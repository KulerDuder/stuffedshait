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
        int rachaSonido = 0;
        for (int i = 0; i < cantidad; i++)
        {
            int idxActual = rachaSonido++;
            runner.StartCoroutine(AnimarTicketIndividual(
                i, idxActual, texturaTicket, puntoSalidaTickets, fallbackOrigen,
                jugadorTransform, audioSource, sonidoRecogerTicket));
            yield return new WaitForSeconds(0.11f);
        }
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
            matTicket.SetColor("_EmissiveColor", new Color(1.0f, 0.78f, 0.2f) * 1.4f);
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