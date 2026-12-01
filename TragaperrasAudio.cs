using UnityEngine;

public static class TragaperrasAudio
{
    public static AudioClip GenerarSonidoSatisfactorioTicket()
    {
        int sampleRate = 44100;
        float duracion = 0.26f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        float freq1 = 987.77f;  // Si5
        float freq2 = 1318.51f; // Mi6

        for (int i = 0; i < muestras; i++)
        {
            float tiempo = (float)i / sampleRate;
            float env = Mathf.Exp(-tiempo * 14f);
            float ataque = Mathf.Clamp01(tiempo / 0.006f);

            float freqActual = tiempo < 0.075f ? freq1 : freq2;
            float fundamental = Mathf.Sin(2f * Mathf.PI * freqActual * tiempo);
            float armonico = 0.35f * Mathf.Sin(2f * Mathf.PI * (freqActual * 2f) * tiempo);
            float brillo = 0.15f * Mathf.Sin(2f * Mathf.PI * (freqActual * 3f) * tiempo);

            datos[i] = (fundamental + armonico + brillo) * env * ataque * 0.5f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Ticket_Satisfactorio", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }
}