using UnityEngine;
using UnityEditor;
using JetBrains.Annotations;

public class AssetMenu : EditorWindow
{
    [MenuItem("Assets/NewExampleMenu")]
    public static void showWindow()
    {
        GetWindow<AssetMenu>("Example");
    }


    private int sumNum = 0;

    private void OnGUI()
    {
        GUILayout.Label("Example Label");
        GUILayout.BeginHorizontal();
        if(GUILayout.Button("Clik to Add +1"))
        {
            sumNum++;
        }

        GUILayout.TextField(sumNum.ToString());
        GUILayout.EndHorizontal();    
    }
}
