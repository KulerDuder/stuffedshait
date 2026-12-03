using UnityEngine;

public static class TragaperrasAudio
{
    public struct BancoSonidos
    {
        public AudioClip palancaTiro;
        public AudioClip tickRodillo;
        public AudioClip paradaRodillo;
        public AudioClip victoria;
        public AudioClip derrota;
        public AudioClip sinFondos;
        public AudioClip recogerTicket;
    }

    public static BancoSonidos GenerarTodos()
    {
        return new BancoSonidos
        {
            palancaTiro = GenerarSonidoPalanca(),
            tickRodillo = GenerarSonidoTickRodillo(),
            paradaRodillo = GenerarSonidoParadaRodillo(),
            victoria = GenerarSonidoVictoria(),
            derrota = GenerarSonidoDerrota(),
            sinFondos = GenerarSonidoSinFondos(),
            recogerTicket = GenerarSonidoSatisfactorioTicket()
        };
    }

    static AudioClip GenerarSonidoPalanca()
    {
        int sampleRate = 44100;
        float duracion = 0.24f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 10f) * Mathf.Clamp01(t / 0.008f);

            // Trinquete mecanico + deslizamiento metalico
            float carraca = Mathf.Sin(2f * Mathf.PI * 38f * t) > 0f ? 1f : -0.4f;
            float freqResorte = Mathf.Lerp(260f, 540f, t / duracion);
            float resorte = Mathf.Sin(2f * Mathf.PI * freqResorte * t) * 0.45f;
            float ruidoMetal = (Mathf.PerlinNoise(t * 2400f, 1.3f) * 2f - 1f) * 0.35f;

            // Golpe final de tope
            float golpeTope = t > 0.17f ? Mathf.Sin(2f * Mathf.PI * 135f * (t - 0.17f)) * Mathf.Exp(-(t - 0.17f) * 45f) * 1.4f : 0f;

            datos[i] = ((resorte + ruidoMetal) * carraca * 0.45f + golpeTope) * env * 0.48f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Palanca_Tragaperras", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

    static AudioClip GenerarSonidoTickRodillo()
    {
        int sampleRate = 44100;
        float duracion = 0.032f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 140f) * Mathf.Clamp01(t / 0.0015f);
            float clic = Mathf.Sin(2f * Mathf.PI * 1450f * t) + 0.5f * Mathf.Sin(2f * Mathf.PI * 2900f * t);
            datos[i] = clic * env * 0.22f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Tick_Rodillo", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

    static AudioClip GenerarSonidoParadaRodillo()
    {
        int sampleRate = 44100;
        float duracion = 0.14f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 28f) * Mathf.Clamp01(t / 0.003f);

            // Golpe grave contundente + campana metalica corta
            float freqGrave = Mathf.Lerp(175f, 78f, t / duracion);
            float golpe = Mathf.Sin(2f * Mathf.PI * freqGrave * t) * 0.85f;
            float brillo = Mathf.Sin(2f * Mathf.PI * 620f * t) * Mathf.Exp(-t * 45f) * 0.35f;

            datos[i] = (golpe + brillo) * env * 0.58f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Parada_Rodillo", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

    static AudioClip GenerarSonidoVictoria()
    {
        int sampleRate = 44100;
        float duracion = 0.72f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        // Arpegio arcade brillante: Do5 - Mi5 - Sol5 - Do6 - Mi6
        float[] notas = { 523.25f, 659.25f, 783.99f, 1046.50f, 1318.51f };
        float pasoNota = 0.095f;

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            int idx = Mathf.Clamp(Mathf.FloorToInt(t / pasoNota), 0, notas.Length - 1);
            float tLocal = t - idx * pasoNota;

            float decaimiento = (idx == notas.Length - 1) ? 5.5f : 13f;
            float env = Mathf.Exp(-tLocal * decaimiento) * Mathf.Clamp01(tLocal / 0.005f);

            float f = notas[idx];
            float onda = Mathf.Sin(2f * Mathf.PI * f * t)
                       + 0.40f * Mathf.Sin(2f * Mathf.PI * (f * 2f) * t)
                       + 0.18f * Mathf.Sin(2f * Mathf.PI * (f * 3f) * t);

            datos[i] = onda * env * 0.44f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Victoria_Tragaperras", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

    static AudioClip GenerarSonidoDerrota()
    {
        int sampleRate = 44100;
        float duracion = 0.30f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 9f) * Mathf.Clamp01(t / 0.01f);
            float f = t < 0.14f ? 311.13f : 233.08f; // Mib4 -> Sib3
            float onda = Mathf.Sin(2f * Mathf.PI * f * t) + 0.25f * Mathf.Sin(2f * Mathf.PI * (f * 1.5f) * t);
            datos[i] = onda * env * 0.28f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Derrota_Tragaperras", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

    static AudioClip GenerarSonidoSinFondos()
    {
        int sampleRate = 44100;
        float duracion = 0.22f;
        int muestras = Mathf.CeilToInt(sampleRate * duracion);
        float[] datos = new float[muestras];

        for (int i = 0; i < muestras; i++)
        {
            float t = (float)i / sampleRate;
            float env = Mathf.Exp(-t * 12f);
            float pulso = (t < 0.08f || (t > 0.11f && t < 0.20f)) ? 1f : 0f;
            float onda = Mathf.Sign(Mathf.Sin(2f * Mathf.PI * 140f * t)) * 0.35f;
            datos[i] = onda * env * pulso * 0.35f;
        }

        AudioClip clip = AudioClip.Create("Sonido_Sin_Fondos", muestras, 1, sampleRate, false);
        clip.SetData(datos, 0);
        return clip;
    }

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