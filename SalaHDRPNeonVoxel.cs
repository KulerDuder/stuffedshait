using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class SalaHDRPNeonVoxel
{
    public static void GenerarCartelesNeonChinosVoxel(
        Transform padre,
        float ancho,
        float largo,
        float alto,
        float tamanoVoxelNeon,
        float intensidadEmisionNeon,
        float intensidadLuzGlowNeon)
    {
        float yCartel = Mathf.Min(alto * 0.56f, 2.35f);

        // 1. Pared Oeste (-X): "和" (Unidad) en Neon Rosa
        Color neonRosa = new Color(1.0f, 0.14f, 0.62f, 1f);
        CrearCaracterVoxelEnPared(
            nombre: "Neon_Voxel_Unidad_和",
            posPared: new Vector3(-ancho * 0.5f + (tamanoVoxelNeon * 0.5f) + 0.004f, yCartel, 0f),
            rotacion: Quaternion.Euler(0f, -90f, 0f),
            patronAscii: ObtenerMatrizVoxelUnidadHe(),
            colorNeon: neonRosa,
            tamanoVoxelNeon: tamanoVoxelNeon,
            intensidadEmisionNeon: intensidadEmisionNeon,
            intensidadLuzGlowNeon: intensidadLuzGlowNeon,
            padre: padre
        );

        // 2. Pared Sur (-Z): "从" (Obediencia) en Neon Verde
        Color neonVerde = new Color(0.12f, 1.0f, 0.38f, 1f);
        CrearCaracterVoxelEnPared(
            nombre: "Neon_Voxel_Obediencia_从",
            posPared: new Vector3(0f, yCartel, -largo * 0.5f + (tamanoVoxelNeon * 0.5f) + 0.004f),
            rotacion: Quaternion.Euler(0f, 180f, 0f),
            patronAscii: ObtenerMatrizVoxelObedienciaCong(),
            colorNeon: neonVerde,
            tamanoVoxelNeon: tamanoVoxelNeon,
            intensidadEmisionNeon: intensidadEmisionNeon,
            intensidadLuzGlowNeon: intensidadLuzGlowNeon,
            padre: padre
        );
    }

    static void CrearCaracterVoxelEnPared(
        string nombre,
        Vector3 posPared,
        Quaternion rotacion,
        string[] patronAscii,
        Color colorNeon,
        float tamanoVoxelNeon,
        float intensidadEmisionNeon,
        float intensidadLuzGlowNeon,
        Transform padre)
    {
        GameObject contenedor = new GameObject(nombre);
        contenedor.transform.SetParent(padre);
        contenedor.transform.localPosition = posPared;
        contenedor.transform.localRotation = rotacion;

        int filas = patronAscii.Length;
        int columnas = patronAscii[0].Length;

        float paso = tamanoVoxelNeon * 1.04f;
        float offsetX = (columnas - 1) * 0.5f * paso;
        float offsetY = (filas - 1) * 0.5f * paso;

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangulos = new List<int>();
        List<Vector2> uvs = new List<Vector2>();

        for (int f = 0; f < filas; f++)
        {
            string filaStr = patronAscii[f];
            for (int c = 0; c < filaStr.Length; c++)
            {
                if (filaStr[c] != '#') continue;

                float vx = offsetX - (c * paso);
                float vy = offsetY - (f * paso);
                AnadirCuboVoxelAMalla(vertices, triangulos, uvs, new Vector3(vx, vy, 0f), tamanoVoxelNeon);
            }
        }

        Mesh mallaVoxel = new Mesh();
        mallaVoxel.name = $"Malla_{nombre}";
        if (vertices.Count > 65000)
        {
            mallaVoxel.indexFormat = IndexFormat.UInt32;
        }
        mallaVoxel.SetVertices(vertices);
        mallaVoxel.SetTriangles(triangulos, 0);
        mallaVoxel.SetUVs(0, uvs);
        mallaVoxel.RecalculateNormals();
        mallaVoxel.RecalculateBounds();

        MeshFilter mf = contenedor.AddComponent<MeshFilter>();
        mf.sharedMesh = mallaVoxel;

        MeshRenderer mr = contenedor.AddComponent<MeshRenderer>();
        mr.sharedMaterial = CrearMaterialNeonEmisivoHDRP(colorNeon, intensidadEmisionNeon);

        GameObject luzObj = new GameObject("Luz_Glow_Neon_HDRP");
        luzObj.transform.SetParent(contenedor.transform);
        luzObj.transform.localPosition = new Vector3(0f, 0f, -0.35f);

        Light luzNeon = luzObj.AddComponent<Light>();
        luzNeon.type = LightType.Point;
        luzNeon.color = colorNeon;
        luzNeon.intensity = intensidadLuzGlowNeon;
        luzNeon.range = 6.5f;
        luzNeon.shapeRadius = 0.35f;
        luzNeon.shadows = LightShadows.None;

        HDAdditionalLightData hdLight = luzObj.AddComponent<HDAdditionalLightData>();
        hdLight.EnableShadows(false);
    }

    static void AnadirCuboVoxelAMalla(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 centro, float tamano)
    {
        float h = tamano * 0.5f;

        Vector3 p000 = centro + new Vector3(-h, -h, -h);
        Vector3 p100 = centro + new Vector3(h, -h, -h);
        Vector3 p110 = centro + new Vector3(h, h, -h);
        Vector3 p010 = centro + new Vector3(-h, h, -h);

        Vector3 p001 = centro + new Vector3(-h, -h, h);
        Vector3 p101 = centro + new Vector3(h, -h, h);
        Vector3 p111 = centro + new Vector3(h, h, h);
        Vector3 p011 = centro + new Vector3(-h, h, h);

        AnadirCaraVoxel(verts, tris, uvs, p000, p010, p110, p100);
        AnadirCaraVoxel(verts, tris, uvs, p101, p111, p011, p001);
        AnadirCaraVoxel(verts, tris, uvs, p001, p011, p010, p000);
        AnadirCaraVoxel(verts, tris, uvs, p100, p110, p111, p101);
        AnadirCaraVoxel(verts, tris, uvs, p010, p011, p111, p110);
        AnadirCaraVoxel(verts, tris, uvs, p001, p000, p100, p101);
    }

    static void AnadirCaraVoxel(List<Vector3> verts, List<int> tris, List<Vector2> uvs, Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int idx = verts.Count;
        verts.Add(a);
        verts.Add(b);
        verts.Add(c);
        verts.Add(d);

        uvs.Add(new Vector2(0f, 0f));
        uvs.Add(new Vector2(0f, 1f));
        uvs.Add(new Vector2(1f, 1f));
        uvs.Add(new Vector2(1f, 0f));

        tris.Add(idx);
        tris.Add(idx + 1);
        tris.Add(idx + 2);

        tris.Add(idx);
        tris.Add(idx + 2);
        tris.Add(idx + 3);
    }

    static string[] ObtenerMatrizVoxelUnidadHe()
    {
        return new string[]
        {
            "................................",
            "...........###..................",
            "........######..................",
            ".....#######....................",
            "...#####........................",
            ".........###....................",
            ".........###....................",
            ".........###.......###########..",
            ".........###.......###########..",
            "..##############...##.......##..",
            "..##############...##.......##..",
            ".........###.......##.......##..",
            "........#####......##.......##..",
            ".......#######.....##.......##..",
            "......###.###.##...##.......##..",
            ".....###..###..##..##.......##..",
            "....###...###...##.##.......##..",
            "...###....###......##.......##..",
            "..###.....###......##.......##..",
            ".###......###......###########..",
            "..........###......###########..",
            "..........###......##.......##..",
            "..........###...................",
            "..........###...................",
            "..........###...................",
            "..........###...................",
            "..........###...................",
            "..........###...................",
            "................................",
            "................................",
            "................................",
            "................................"
        };
    }

    static string[] ObtenerMatrizVoxelObedienciaCong()
    {
        return new string[]
        {
            "................................",
            ".....................###........",
            "........###..........###........",
            "........###..........###........",
            "........###.........###.........",
            ".......###..........###.........",
            ".......###..........###.........",
            ".......###.........###..........",
            "......###..........###..........",
            "......###..........####.........",
            "......####........#####.........",
            ".....######.......##.###........",
            ".....###.###.....###..###.......",
            "....###...###....###...###......",
            "....###....###..###.....###.....",
            "...###......##..###......###....",
            "...###.........###........###...",
            "..###..........###.........###..",
            "..###.........###...........###.",
            ".###..........###............###",
            ".###.........###..............##",
            "###..........###................",
            "............###.................",
            "...........###..................",
            "..........###...................",
            ".........###....................",
            "................................",
            "................................",
            "................................",
            "................................",
            "................................",
            "................................"
        };
    }

    static Material CrearMaterialNeonEmisivoHDRP(Color colorNeon, float intensidadHDR)
    {
        Shader hdrpLit = Shader.Find("HDRP/Lit");
        if (hdrpLit == null) hdrpLit = Shader.Find("Standard");

        Material mat = new Material(hdrpLit);
        Color nucleoBrillante = Color.Lerp(colorNeon, Color.white, 0.45f);
        mat.SetColor("_BaseColor", nucleoBrillante);
        mat.SetFloat("_Smoothness", 0.92f);
        mat.SetFloat("_Metallic", 0.0f);

        mat.EnableKeyword("_EMISSIVE_COLOR_MAP");
        mat.SetColor("_EmissiveColor", colorNeon * intensidadHDR);
        mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive;
        HDMaterial.ValidateMaterial(mat);
        return mat;
    }
}