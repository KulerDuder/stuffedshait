using UnityEngine;

public static class MaquinaGarrasAudio
{
    public static AudioClip GenerarSonidoCapturaMuneco()
    {
        int sampleRate = 44100;
        float duracion = 0.55f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        float[] notas = new float[] { 523.25f, 659.25f, 783.99f, 1046.50f };

        for (int i = 0; i < muestras; i++)
        {
            float tiempo = (float)i / sampleRate;
            int idxNota = Mathf.Clamp(Mathf.FloorToInt(tiempo / 0.11f), 0, notas.Length - 1);
            float tiempoLocalNota = tiempo - (idxNota * 0.11f);

            float env = Mathf.Exp(-tiempoLocalNota * 11f) * Mathf.Clamp01(tiempoLocalNota / 0.006f);
            float freq = notas[idxNota];

            float onda = Mathf.Sin(2f * Mathf.PI * freq * tiempo)
                       + 0.35f * Mathf.Sin(2f * Mathf.PI * (freq * 2f) * tiempo);

            datos[i] = onda * env * 0.42f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Muneco_Conseguido", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }
}