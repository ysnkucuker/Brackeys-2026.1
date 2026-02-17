using UnityEngine;
using System.Collections;

public class DungeonMaterialApplier : MonoBehaviour
{
    public Material floorMaterial;
    public Material wallMaterial;

    public void ApplyMaterials()
    {
        MeshRenderer[] renderers = GetComponentsInChildren<MeshRenderer>(true);

        int applied = 0;

        foreach (MeshRenderer renderer in renderers)
        {
            if (renderer.name.Contains("Floor"))
            {
                renderer.material = floorMaterial;
                applied++;
            }
            else if (renderer.name.Contains("Wall"))
            {
                renderer.material = wallMaterial;
                applied++;
            }
        }

        Debug.Log("Materials applied: " + applied);
    }

}
