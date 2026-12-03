using System.Collections;
using UnityEngine;

public static class MaquinaGarrasPeluches
{
    public static void GenerarTodosAmontonados(Transform raizMaquina)
    {
        // Zona de munecos ampliada: X de -0.875 a +1.725 (6 columnas x 4 capas para 23 peluches)
        float[] posicionesX = { -0.58f, -0.15f, 0.28f, 0.71f, 1.14f, 1.46f };
        float[] posicionesZ = { -0.42f, 0.00f, 0.42f };

        var lista = MaquinaGarrasConfig.CATALOGO_PELUCHES;
        for (int i = 0; i < lista.Length; i++)
        {
            var m = lista[i];
            int capa = i / 6;
            int idxEnCapa = i % 6;

            float xLocal = posicionesX[idxEnCapa] + Random.Range(-0.05f, 0.05f);
            float zLocal = posicionesZ[(idxEnCapa + capa) % posicionesZ.Length] + Random.Range(-0.05f, 0.05f);
            float yLocal = 1.24f + (capa * 0.28f);

            MunecoRagdollSack.CrearMunecoSack(
                m.id,
                m.nombre,
                raizMaquina.TransformPoint(new Vector3(xLocal, yLocal, zLocal)),
                m.colorTela,
                m.colorOjos,
                m.tipoAccesorio,
                raizMaquina);

            AlbumMunecos.Instance?.RegistrarEnCatalogo(
                m.id, m.nombre, m.descripcion, m.colorTela, m.colorOjos, m.categoria);
        }
    }

    public static IEnumerator RutinaSalidaYAbsorcion(
        MunecoRagdollSack muneco,
        Transform raizMaquina,
        Transform puntoSalidaPremio,
        Transform jugadorTransform,
        AudioSource audioSource,
        AudioClip sonidoCaptura)
    {
        foreach (Collider col in muneco.GetComponentsInChildren<Collider>())
        {
            col.enabled = false;
        }
        foreach (Rigidbody rb in muneco.GetComponentsInChildren<Rigidbody>())
        {
            rb.isKinematic = true;
            rb.useGravity = false;
        }

        Vector3 inicioSalida = puntoSalidaPremio != null
            ? puntoSalidaPremio.position
            : raizMaquina.TransformPoint(new Vector3(-1.30f, 0.21f, 0.85f));

        Vector3 frenteMaquina = raizMaquina.forward;
        muneco.transform.position = inicioSalida;
        muneco.transform.rotation = Quaternion.LookRotation(frenteMaquina, Vector3.up);

        Vector3 puntoPop = inicioSalida + frenteMaquina * 0.65f + Vector3.up * 0.35f;
        float duracionPop = 0.28f;
        float t = 0f;

        while (t < duracionPop)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracionPop);
            float easeOut = 1f - Mathf.Pow(1f - p, 3f);

            Vector3 pos = Vector3.Lerp(inicioSalida, puntoPop, easeOut);
            pos.y += Mathf.Sin(p * Mathf.PI) * 0.14f;
            muneco.transform.position = pos;
            muneco.transform.Rotate(new Vector3(180f, 360f, 90f) * Time.deltaTime);
            yield return null;
        }

        float duracionVuelo = 0.45f;
        t = 0f;
        Vector3 origenVuelo = muneco.transform.position;
        Vector3 escalaInicial = muneco.transform.localScale;

        while (t < duracionVuelo)
        {
            t += Time.deltaTime;
            float p = Mathf.Clamp01(t / duracionVuelo);
            float easeIn = p * p * (2.2f * p - 1.2f);

            Vector3 destinoJugador = jugadorTransform != null
                ? jugadorTransform.position + Vector3.up * 0.25f
                : (origenVuelo + frenteMaquina * 1.6f);

            Vector3 pos = Vector3.Lerp(origenVuelo, destinoJugador, Mathf.Clamp01(easeIn));
            pos.y += Mathf.Sin(p * Mathf.PI) * 0.30f;
            muneco.transform.position = pos;
            muneco.transform.Rotate(new Vector3(240f, 480f, 120f) * Time.deltaTime);

            if (p > 0.68f)
            {
                float factor = 1f - ((p - 0.68f) / 0.32f);
                muneco.transform.localScale = escalaInicial * Mathf.Max(0.05f, factor);
            }

            yield return null;
        }

        if (audioSource != null && sonidoCaptura != null)
        {
            audioSource.PlayOneShot(sonidoCaptura, 0.9f);
        }

        if (AlbumMunecos.Instance != null)
        {
            AlbumMunecos.Instance.DesbloquearMuneco(muneco.idMuneco);
        }

        Object.Destroy(muneco.gameObject);
    }
}

public class SensorDesnivelPremio : MonoBehaviour
{
    public MaquinaGarras maquinaPadre;

    void OnTriggerEnter(Collider other)
    {
        MunecoRagdollSack muneco = other.GetComponentInParent<MunecoRagdollSack>();
        if (muneco != null && !muneco.Capturado && maquinaPadre != null)
        {
            maquinaPadre.ProcesarMunecoCaidoEnDesnivel(muneco);
        }
    }
}