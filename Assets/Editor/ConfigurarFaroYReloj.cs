using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Herramienta de editor (menú Eiffel > Agregar faro giratorio y reloj).
/// Deja la escena lista con un solo clic:
///   - crea el objeto "FaroGiratorio" en la cima de la torre,
///   - crea el material aditivo del rayo (Assets/Materials/HazFaro.mat),
///   - crea el objeto "RelojDelDia" y lo conecta con el sol, la luna, las luces de la torre y el faro.
/// Se puede ejecutar más de una vez sin duplicar objetos.
/// </summary>
public static class ConfigurarFaroYReloj
{
    private const string RutaMaterial = "Assets/Materials/HazFaro.mat";

    [MenuItem("Eiffel/Agregar faro giratorio y reloj")]
    public static void Configurar()
    {
        Material materialHaz = ObtenerMaterialHaz();

        // ---- Faro ----
        FaroGiratorio faro = Object.FindFirstObjectByType<FaroGiratorio>();
        if (faro == null)
        {
            GameObject objetoFaro = new GameObject("FaroGiratorio");
            Undo.RegisterCreatedObjectUndo(objetoFaro, "Crear faro giratorio");
            faro = Undo.AddComponent<FaroGiratorio>(objetoFaro);
            objetoFaro.transform.position = CalcularPosicionCima();
        }
        faro.materialHaz = materialHaz;
        EditorUtility.SetDirty(faro);

        // ---- Reloj ----
        RelojDelDia reloj = Object.FindFirstObjectByType<RelojDelDia>();
        if (reloj == null)
        {
            GameObject objetoReloj = new GameObject("RelojDelDia");
            Undo.RegisterCreatedObjectUndo(objetoReloj, "Crear reloj del día");
            reloj = Undo.AddComponent<RelojDelDia>(objetoReloj);
        }

        LucesTorre luces = Object.FindFirstObjectByType<LucesTorre>();
        reloj.luces = luces;
        if (luces != null)
        {
            reloj.sol = luces.luzDia;
            reloj.luna = luces.luzNoche;
        }
        reloj.faro = faro;
        EditorUtility.SetDirty(reloj);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Selection.activeObject = faro.gameObject;

        string aviso = "Listo. Se agregaron 'FaroGiratorio' y 'RelojDelDia' a la escena.\n\n" +
                       "Guarda la escena con Ctrl+S y pulsa Play.\n" +
                       "En el juego, la tecla T abre el panel de la hora.";
        if (luces == null)
        {
            aviso += "\n\nOjo: no se encontró el script de luces (LucesTorre) en la escena; asigna el sol y la luna a mano en 'RelojDelDia'.";
        }
        EditorUtility.DisplayDialog("Faro y reloj", aviso, "OK");
    }

    /// <summary>Busca la torre y devuelve un punto en su parte alta, centrado.</summary>
    private static Vector3 CalcularPosicionCima()
    {
        GameObject torre = GameObject.Find("Torre Eiffel Low");
        if (torre != null)
        {
            Renderer[] renderers = torre.GetComponentsInChildren<Renderer>();
            if (renderers.Length > 0)
            {
                Bounds caja = renderers[0].bounds;
                for (int i = 1; i < renderers.Length; i++)
                {
                    caja.Encapsulate(renderers[i].bounds);
                }
                // Un poco por debajo de la punta de la antena.
                return new Vector3(caja.center.x, caja.max.y - 0.08f * caja.size.y, caja.center.z);
            }
            return torre.transform.position + Vector3.up * 22f;
        }
        return new Vector3(0f, 22f, 0f);
    }

    /// <summary>Crea (o reutiliza) el material URP Unlit, transparente y aditivo, del rayo del faro.</summary>
    private static Material ObtenerMaterialHaz()
    {
        Material material = AssetDatabase.LoadAssetAtPath<Material>(RutaMaterial);
        if (material == null)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null)
            {
                Debug.LogError("No se encontró el shader 'Universal Render Pipeline/Unlit'. El faro tendrá luz, pero sin rayo visible.");
                return null;
            }
            material = new Material(shader);
            material.name = "HazFaro";
            AssetDatabase.CreateAsset(material, RutaMaterial);
        }

        material.SetFloat("_Surface", 1f);     // transparente
        material.SetFloat("_Blend", 2f);       // aditivo
        material.SetFloat("_SrcBlend", 5f);    // SrcAlpha
        material.SetFloat("_DstBlend", 1f);    // One
        material.SetFloat("_ZWrite", 0f);
        material.SetFloat("_Cull", 0f);        // visible por ambos lados
        material.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        material.SetOverrideTag("RenderType", "Transparent");
        material.renderQueue = 3000;
        EditorUtility.SetDirty(material);
        AssetDatabase.SaveAssets();
        return material;
    }
}
