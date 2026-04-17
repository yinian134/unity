using UnityEngine;
using UnityEditor;

public class CreateCubeEditor
{
    [MenuItem("GameObject/3D Object/My Cube")]
    public static void CreateCube()
    {
        // 创建一个正方体
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.name = "MyCube";
        cube.transform.position = Vector3.zero;
        cube.transform.rotation = Quaternion.identity;
        cube.transform.localScale = Vector3.one;

        // 确保它在当前场景中可见
        Selection.activeGameObject = cube;

        // 注册撤销操作
        Undo.RegisterCreatedObjectUndo(cube, "Create My Cube");

        Debug.Log("正方体已创建！");
    }
}
