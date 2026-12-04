using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public static class MaquinaGarrasConfig
{
    public enum ParedDestino
    {
        AutomaticaSegunPosicion,
        ParedEste_MasX,
        ParedOeste_MenosX,
        ParedNorte_MasZ,
        ParedSur_MenosZ
    }

    public struct DefinicionPeluche
    {
        public string id;
        public string nombre;
        public string categoria;
        public string descripcion;
        public Color colorTela;
        public Color colorOjos;
        public string tipoAccesorio;

        public DefinicionPeluche(string id, string nombre, string categoria, string descripcion, Color colorTela, Color colorOjos, string tipoAccesorio)
        {
            this.id = id;
            this.nombre = nombre;
            this.categoria = categoria;
            this.descripcion = descripcion;
            this.colorTela = colorTela;
            this.colorOjos = colorOjos;
            this.tipoAccesorio = tipoAccesorio;
        }
    }

    // Dimensiones modulares de la cabina (Anchura ampliada a 3.45m en total)
    public const float ANCHO_AREA_MUNECOS = 2.60f;
    public const float ANCHO_AREA_DESNIVEL = 0.85f;
    public const float FONDO_MAQUINA = 1.60f;
    public const float ALTO_AREA_MUNECOS = 1.05f;
    public const float ALTO_AREA_DESNIVEL = 0.42f;
    public const float ALTO_TECHO = 2.75f;
    public const float ALTURA_BORDE_RETENCION = 0.22f;

    public static readonly Vector2 LIMITE_X = new Vector2(-1.34f, 1.34f);
    public static readonly Vector2 LIMITE_Z = new Vector2(-0.44f, 0.44f);
    public static readonly Vector2 POS_ENTREGA_DESNIVEL = new Vector2(-1.28f, 0.05f);

    public static readonly DefinicionPeluche[] CATALOGO_PELUCHES = new DefinicionPeluche[]
    {
        // 3 originales
        new DefinicionPeluche("sack_clasico", "Sackboy Clásico", "Clásicos",
            "Tejido de arpillera artesanal con cremallera plateada y ojos de botón.",
            new Color(0.56f, 0.39f, 0.25f), new Color(0.06f, 0.06f, 0.07f), "Ninguno"),

        new DefinicionPeluche("sack_realeza", "Sack-Realeza Rosa", "Clásicos",
            "Lana merina rosada con corona de latón cosida a mano.",
            new Color(0.86f, 0.48f, 0.62f), new Color(0.15f, 0.45f, 0.88f), "Corona"),

        new DefinicionPeluche("sack_conejo", "Conejo de Punto Azul", "Clásicos",
            "Tejido índigo de punto grueso con orejas de fieltro blanco y botones ámbar.",
            new Color(0.28f, 0.46f, 0.68f), new Color(0.95f, 0.72f, 0.12f), "Orejas"),

        // 5 animales y criaturas adorables
        new DefinicionPeluche("squishmallow", "Squishmallow", "Animales y criaturas",
            "Peluche ultra esponjoso con forma redondeada y textura similar al malvavisco.",
            new Color(0.72f, 0.86f, 0.96f), new Color(0.08f, 0.08f, 0.10f), "Squishmallow"),

        new DefinicionPeluche("jellycat_amuseables", "Jellycat Amuseables", "Animales y criaturas",
            "Aguacate de peluche con carita sonriente, hueso mullido y patitas de pana.",
            new Color(0.32f, 0.56f, 0.24f), new Color(0.08f, 0.08f, 0.08f), "Jellycat"),

        new DefinicionPeluche("peluche_ajolote", "Peluche de Ajolote", "Animales y criaturas",
            "Muy popular por sus branquias rosadas esponjosas, colores pastel y expresión inocente.",
            new Color(0.98f, 0.74f, 0.82f), new Color(0.10f, 0.08f, 0.12f), "Ajolote"),

        new DefinicionPeluche("capibara_tortuga", "Capibara Mochila Tortuga", "Animales y criaturas",
            "Diseño viral con expresión relajada y divertido caparazón de tortuga en su espalda.",
            new Color(0.62f, 0.44f, 0.28f), new Color(0.12f, 0.09f, 0.07f), "Capibara"),

        new DefinicionPeluche("palm_pals_aurora", "Palm Pals de Aurora", "Animales y criaturas",
            "Mini peluche relleno de bolitas que cabe en la palma de la mano, compacto y tierno.",
            new Color(0.94f, 0.68f, 0.42f), new Color(0.07f, 0.07f, 0.08f), "PalmPal"),

        // 5 kawaii y personajes
        new DefinicionPeluche("cinnamoroll", "Cinnamoroll (Sanrio)", "Kawaii y personajes",
            "El perrito blanco de orejas largas y mejillas rosadas, clásico de la estética tierna.",
            new Color(0.96f, 0.97f, 0.99f), new Color(0.22f, 0.58f, 0.95f), "Cinnamoroll"),

        new DefinicionPeluche("pulpo_reversible", "Pulpo Reversible", "Kawaii y personajes",
            "Famoso por cambiar su expresión y combinar colores pastel en cada cara.",
            new Color(0.45f, 0.84f, 0.88f), new Color(0.08f, 0.08f, 0.10f), "Pulpo"),

        new DefinicionPeluche("mewaii_long_cat", "Mewaii Gato Largo", "Kawaii y personajes",
            "Cojín alargado y muy suave con forma de gatito, ideal para abrazar al dormir.",
            new Color(0.88f, 0.84f, 0.78f), new Color(0.14f, 0.12f, 0.12f), "GatoLargo"),

        new DefinicionPeluche("peluche_boba", "Peluche de Boba", "Kawaii y personajes",
            "Vaso de té de burbujas con carita bordada, pajita de tela y perlas de tapioca.",
            new Color(0.84f, 0.68f, 0.50f), new Color(0.08f, 0.06f, 0.06f), "Boba"),

        new DefinicionPeluche("abeja_gordita", "Abeja Gordita (Chubby Bee)", "Kawaii y personajes",
            "Diseño redondo con alas pequeñas, rayas suaves y tacto muy mullido.",
            new Color(0.98f, 0.82f, 0.18f), new Color(0.08f, 0.07f, 0.06f), "Abeja"),

        // 10 de cultura pop, anime y videojuegos
        new DefinicionPeluche("totoro", "Totoro (Mi Vecino Totoro)", "Cultura pop y anime",
            "Espíritu del bosque gris, gordito y muy esponjoso, ideal para abrazar.",
            new Color(0.52f, 0.54f, 0.58f), new Color(0.08f, 0.08f, 0.09f), "Totoro"),

        new DefinicionPeluche("pikachu", "Pikachu (Pokémon)", "Cultura pop y anime",
            "El clásico ratón eléctrico amarillo con mejillas rojas y expresión alegre.",
            new Color(0.98f, 0.84f, 0.14f), new Color(0.07f, 0.07f, 0.08f), "Pikachu"),

        new DefinicionPeluche("hello_kitty", "Hello Kitty (Sanrio)", "Cultura pop y anime",
            "La icónica gatita blanca con su famoso lazo rojo y estilo minimalista.",
            new Color(0.98f, 0.98f, 0.99f), new Color(0.08f, 0.08f, 0.09f), "HelloKitty"),

        new DefinicionPeluche("pochita", "Pochita (Chainsaw Man)", "Cultura pop y anime",
            "Pequeño demonio motosierra con forma de perrito naranja y asa en el lomo.",
            new Color(0.96f, 0.46f, 0.14f), new Color(0.08f, 0.07f, 0.07f), "Pochita"),

        new DefinicionPeluche("chopper", "Chopper (One Piece)", "Cultura pop y anime",
            "Reno médico de nariz azul y gorro rosa con proporciones diminutas y tiernas.",
            new Color(0.68f, 0.48f, 0.30f), new Color(0.08f, 0.07f, 0.07f), "Chopper"),

        new DefinicionPeluche("kirby", "Kirby (Nintendo)", "Cultura pop y anime",
            "Esfera rosada, redonda y suave con zapatitos rojos que parece un malvavisco.",
            new Color(0.98f, 0.64f, 0.78f), new Color(0.10f, 0.18f, 0.45f), "Kirby"),

        new DefinicionPeluche("stitch", "Stitch (Disney)", "Cultura pop y anime",
            "Extraterrestre azul de orejas grandes y mirada traviesa pero adorable.",
            new Color(0.24f, 0.48f, 0.86f), new Color(0.06f, 0.06f, 0.08f), "Stitch"),

        new DefinicionPeluche("snoopy", "Snoopy (Peanuts)", "Cultura pop y anime",
            "El clásico perrito blanco de orejas negras con un diseño suave y atemporal.",
            new Color(0.97f, 0.97f, 0.98f), new Color(0.07f, 0.07f, 0.08f), "Snoopy"),

        new DefinicionPeluche("bmo", "BMO (Hora de Aventuras)", "Cultura pop y anime",
            "Pequeña consola de videojuegos retro de color turquesa con carita feliz.",
            new Color(0.32f, 0.78f, 0.72f), new Color(0.06f, 0.14f, 0.12f), "BMO"),

        new DefinicionPeluche("grogu", "Grogu / Baby Yoda (Star Wars)", "Cultura pop y anime",
            "Criatura verde de ojos grandes, orejas puntiagudas y túnica beige.",
            new Color(0.56f, 0.74f, 0.44f), new Color(0.06f, 0.06f, 0.07f), "Grogu"),

        // 5 nuevos especiales (personajes históricos y mariquita)
        new DefinicionPeluche("lincoln", "Abraham Lincoln", "Historia",
            "Con su inseparable sombrero de copa alto, levita negra y barba clásica.",
            new Color(0.14f, 0.14f, 0.16f), new Color(0.06f, 0.06f, 0.07f), "Lincoln"),

        new DefinicionPeluche("mozart", "W. A. Mozart", "Historia",
            "Genio de Salzburgo con casaca burdeos, chorreras y peluca empolvada con rizos.",
            new Color(0.68f, 0.14f, 0.24f), new Color(0.06f, 0.06f, 0.07f), "Mozart"),

        new DefinicionPeluche("einstein", "Albert Einstein", "Ciencia",
            "Físico genial con su suéter cómodo, bigote espeso y melena blanca alborotada.",
            new Color(0.46f, 0.45f, 0.48f), new Color(0.06f, 0.06f, 0.07f), "Einstein"),

        new DefinicionPeluche("napoleon", "Napoleón Bonaparte", "Historia",
            "Emperador en miniatura con casaca azul, charreteras doradas y bicornio tricolor.",
            new Color(0.14f, 0.22f, 0.46f), new Color(0.06f, 0.06f, 0.07f), "Napoleon"),

        new DefinicionPeluche("mariquita", "Mariquita de la Suerte", "Naturaleza",
            "Bichito gordito y adorable con lunares negros, mejillas rosas y antenitas suaves.",
            new Color(0.92f, 0.16f, 0.22f), new Color(0.06f, 0.06f, 0.07f), "Mariquita")
    };

    public static GameObject CrearBloque(string nombre, Vector3 posLocal, Vector3 escala, Material mat, Transform padre)
    {
        GameObject b = GameObject.CreatePrimitive(PrimitiveType.Cube);
        b.name = nombre;
        b.transform.SetParent(padre);
        b.transform.localPosition = posLocal;
        b.transform.localScale = escala;
        b.GetComponent<MeshRenderer>().sharedMaterial = mat;
        return b;
    }

    public static void AñadirParedCollider(GameObject obj, Vector3 centro, Vector3 tamano)
    {
        BoxCollider bc = obj.AddComponent<BoxCollider>();
        bc.center = centro;
        bc.size = tamano;
    }

    public static void AñadirQuad(List<Vector3> verts, List<Vector2> uvs, List<int> tris, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        int baseIdx = verts.Count;
        verts.Add(p0);
        verts.Add(p1);
        verts.Add(p2);
        verts.Add(p3);
        uvs.Add(new Vector2(0f, 0f));
        uvs.Add(new Vector2(1f, 0f));
        uvs.Add(new Vector2(1f, 1f));
        uvs.Add(new Vector2(0f, 1f));

        tris.Add(baseIdx); tris.Add(baseIdx + 2); tris.Add(baseIdx + 1);
        tris.Add(baseIdx); tris.Add(baseIdx + 3); tris.Add(baseIdx + 2);
        tris.Add(baseIdx); tris.Add(baseIdx + 1); tris.Add(baseIdx + 2);
        tris.Add(baseIdx); tris.Add(baseIdx + 2); tris.Add(baseIdx + 3);
    }

    public static Material CrearMaterialHDRP(Color color, float suavidad, float metalico)
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);
        mat.SetColor("_BaseColor", color);
        mat.SetFloat("_Smoothness", suavidad);
        mat.SetFloat("_Metallic", metalico);
        return mat;
    }

    public static Material CrearMaterialCristalHDRP()
    {
        Shader shader = Shader.Find("HDRP/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        Material mat = new Material(shader);

        mat.SetFloat("_SurfaceType", 1f);
        mat.SetFloat("_BlendMode", 0f);
        mat.SetFloat("_TransparentWritingMotionVec", 0f);
        mat.SetFloat("_TransparentZWrite", 0f);
        mat.SetFloat("_TransparentCullMode", (float)CullMode.Back);
        mat.SetFloat("_AlphaCutoffEnable", 0f);
        mat.SetFloat("_DoubleSidedEnable", 0f);

        mat.SetColor("_BaseColor", new Color(0.85f, 0.95f, 1.0f, 0.06f));
        mat.SetFloat("_Smoothness", 0.96f);
        mat.SetFloat("_Metallic", 0.0f);
        mat.SetFloat("_IOR", 1.5f);

        mat.renderQueue = (int)RenderQueue.Transparent;
        HDMaterial.ValidateMaterial(mat);
        return mat;
    }
}