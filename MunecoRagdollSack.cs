using UnityEngine;

public class MunecoRagdollSack : MonoBehaviour
{
    public string idMuneco;
    public string nombreMuneco;

    private Rigidbody torsoRb;
    private bool capturado = false;

    public Rigidbody TorsoRb => torsoRb;
    public bool Capturado => capturado;

    public void AsignarTorso(Rigidbody rb)
    {
        torsoRb = rb;
    }

    public void MarcarCapturado()
    {
        capturado = true;
    }

    public static MunecoRagdollSack CrearMunecoSack(
        string id,
        string nombre,
        Vector3 posicionMundo,
        Color colorTela,
        Color colorOjos,
        string tipoAccesorio,
        Transform padre,
        bool modoExhibicion = false)
    {
        GameObject raiz = new GameObject($"Muneco_Ragdoll_{id}");
        raiz.transform.SetParent(padre);
        raiz.transform.position = posicionMundo;

        MunecoRagdollSack componente = raiz.AddComponent<MunecoRagdollSack>();
        componente.idMuneco = id;
        componente.nombreMuneco = nombre;

        Material matTelaPBR = MunecoRagdollMateriales.CrearMaterialTelaSackPBR(colorTela);
        Material matCosturaPBR = MunecoRagdollMateriales.CrearMaterialCosturaPBR();
        Material matBotonPBR = MunecoRagdollMateriales.CrearMaterialBotonPBR(colorOjos);
        Material matMetalCremallera = MunecoRagdollMateriales.CrearMaterialMetalPBR(new Color(0.78f, 0.78f, 0.82f));

        PhysicsMaterial physTela = new PhysicsMaterial("TelaSack_Phys");
        physTela.dynamicFriction = 0.95f;
        physTela.staticFriction = 1.0f;
        physTela.bounciness = 0.0f;
        physTela.frictionCombine = PhysicsMaterialCombine.Maximum;

        MunecoRagdollModelos.ConstruirPorTipo(
            tipoAccesorio,
            raiz.transform,
            componente,
            matTelaPBR,
            matCosturaPBR,
            matBotonPBR,
            matMetalCremallera,
            physTela
        );

        if (modoExhibicion)
        {
            foreach (Joint j in raiz.GetComponentsInChildren<Joint>())
                Destroy(j);
            foreach (Rigidbody rb in raiz.GetComponentsInChildren<Rigidbody>())
                Destroy(rb);
            foreach (Collider col in raiz.GetComponentsInChildren<Collider>())
                Destroy(col);

            raiz.transform.localRotation = Quaternion.identity;
        }
        else
        {
            raiz.transform.rotation = Quaternion.Euler(
                Random.Range(-25f, 25f),
                Random.Range(0f, 360f),
                Random.Range(-25f, 25f)
            );
        }

        return componente;
    }
}