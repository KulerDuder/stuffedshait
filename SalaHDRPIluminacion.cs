using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class SalaHDRPIluminacion
{
    public static void ApagarLucesDireccionalesExternas()
    {
        foreach (Light l in Object.FindObjectsByType<Light>())
        {
            if (l.type == LightType.Directional)
            {
                l.gameObject.SetActive(false);
            }
        }
    }

    public static void ConfigurarIluminacion(
        Transform padre,
        float alto,
        float intensidadLuz,
        Color colorLuz,
        float exposicionFijaInterior)
    {
        foreach (Volume vExistente in Object.FindObjectsByType<Volume>())
        {
            vExistente.gameObject.SetActive(false);
        }

        Vector3[] posicionesLuces = new Vector3[]
        {
            new Vector3(0f, alto - 0.35f, 0f),
            new Vector3(3.2f, alto - 0.35f, 3.2f),
            new Vector3(-3.2f, alto - 0.35f, 3.2f),
            new Vector3(3.2f, alto - 0.35f, -3.2f),
            new Vector3(-3.2f, alto - 0.35f, -3.2f)
        };

        for (int i = 0; i < posicionesLuces.Length; i++)
        {
            GameObject luzObj = new GameObject($"Luz_Techo_HDRP_{i}");
            luzObj.transform.SetParent(padre);
            luzObj.transform.position = posicionesLuces[i];

            Light luz = luzObj.AddComponent<Light>();
            luz.type = LightType.Point;
            luz.color = colorLuz;
            luz.intensity = i == 0 ? intensidadLuz : intensidadLuz * 0.65f;
            luz.range = 10f;
            luz.shadows = i == 0 ? LightShadows.Soft : LightShadows.None;

            HDAdditionalLightData hdLight = luzObj.AddComponent<HDAdditionalLightData>();
            hdLight.EnableShadows(i == 0);
        }

        GameObject volumeObj = new GameObject("Volume_Exposicion_Sala");
        volumeObj.transform.SetParent(padre);
        Volume volume = volumeObj.AddComponent<Volume>();
        volume.isGlobal = true;
        volume.priority = 100;

        VolumeProfile profile = ScriptableObject.CreateInstance<VolumeProfile>();
        Exposure exposure = profile.Add<Exposure>(true);
        exposure.mode.Override(ExposureMode.Fixed);
        exposure.fixedExposure.Override(exposicionFijaInterior);

        VisualEnvironment visEnv = profile.Add<VisualEnvironment>(true);
        visEnv.skyType.Override((int)SkyType.Gradient);
        visEnv.skyAmbientMode.Override(SkyAmbientMode.Dynamic);

        GradientSky gradSky = profile.Add<GradientSky>(true);
        gradSky.top.Override(new Color(0.28f, 0.30f, 0.36f));
        gradSky.middle.Override(new Color(0.24f, 0.23f, 0.22f));
        gradSky.bottom.Override(new Color(0.16f, 0.15f, 0.14f));
        gradSky.desiredLuxValue.Override(35f);

        volume.profile = profile;
    }
}