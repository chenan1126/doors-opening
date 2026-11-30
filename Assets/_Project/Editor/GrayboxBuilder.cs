using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace DoorsOpening.Editor
{
    /// <summary>
    /// 一鍵套用灰盒佈局：電梯尺寸、兩片門板、地面、玩家與攝影機。
    /// 選單：DoorsOpening → Apply Graybox Layout
    /// 要改尺寸時只需修改下面的常數再重新執行。
    /// </summary>
    public static class GrayboxBuilder
    {
        // ===== 可調整的數值（公尺）=====
        private const float Width = 3.5f;          // 電梯寬（X）
        private const float Height = 2.6f;         // 電梯高（Y）
        private const float Depth = 5f;            // 電梯深（Z）
        private const float DoorSide = 1f;         // 開口方向：+1 = +Z，-1 = -Z
        private const float DoorThickness = 0.1f;
        private const float SpawnDistance = 2f;    // 玩家出生點離電梯門的距離

        // 建立時 ProBuilder 方塊的原始邊長
        private const float ProBuilderBaseSize = 2.5f;

        [MenuItem("DoorsOpening/Apply Graybox Layout")]
        public static void Apply()
        {
            GameObject cabin = GameObject.Find("ElevatorCabin");
            if (cabin == null)
            {
                Debug.LogError("找不到 ElevatorCabin，請先建立電梯箱。");
                return;
            }

            // 電梯箱
            Undo.RecordObject(cabin.transform, "Apply Graybox Layout");
            cabin.transform.position = new Vector3(0f, Height / 2f, 0f);
            cabin.transform.rotation = Quaternion.identity;
            cabin.transform.localScale = new Vector3(
                Width / ProBuilderBaseSize,
                Height / ProBuilderBaseSize,
                Depth / ProBuilderBaseSize);

            // 門的父物件與元件
            GameObject doorsRoot = GetOrCreate("ElevatorDoors", () => new GameObject("ElevatorDoors"));
            doorsRoot.transform.position = Vector3.zero;
            doorsRoot.transform.rotation = Quaternion.identity;
            doorsRoot.transform.localScale = Vector3.one;

            GameObject left = GetOrCreate("DoorLeft", () => GameObject.CreatePrimitive(PrimitiveType.Cube));
            GameObject right = GetOrCreate("DoorRight", () => GameObject.CreatePrimitive(PrimitiveType.Cube));
            PlaceDoor(left, doorsRoot.transform, -Width / 4f);
            PlaceDoor(right, doorsRoot.transform, Width / 4f);

            ElevatorDoor door = doorsRoot.GetComponent<ElevatorDoor>();
            if (door == null) door = Undo.AddComponent<ElevatorDoor>(doorsRoot);
            var doorSo = new SerializedObject(door);
            doorSo.FindProperty("_leftDoor").objectReferenceValue = left.transform;
            doorSo.FindProperty("_rightDoor").objectReferenceValue = right.transform;
            doorSo.FindProperty("_slideDistance").floatValue = Width / 2f - 0.05f;
            doorSo.ApplyModifiedProperties();

            // 地面
            GameObject ground = GameObject.Find("Ground");
            if (ground == null) ground = GameObject.Find("Plane");
            if (ground == null)
            {
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                Undo.RegisterCreatedObjectUndo(ground, "Create Ground");
            }
            ground.name = "Ground";
            ground.transform.position = new Vector3(0f, -0.01f, 0f);
            ground.transform.localScale = new Vector3(5f, 1f, 5f);

            // 玩家與攝影機
            GameObject player = GetOrCreate("Player", () => new GameObject("Player"));
            CharacterController cc = player.GetComponent<CharacterController>();
            if (cc == null) cc = Undo.AddComponent<CharacterController>(player);
            cc.height = 1.8f;
            cc.radius = 0.35f;
            cc.center = Vector3.zero;

            PlayerController pc = player.GetComponent<PlayerController>();
            if (pc == null) pc = Undo.AddComponent<PlayerController>(player);

            Undo.RecordObject(player.transform, "Apply Graybox Layout");
            player.transform.position = new Vector3(0f, 0.9f, DoorSide * (Depth / 2f + SpawnDistance));
            player.transform.rotation = Quaternion.Euler(0f, DoorSide > 0f ? 180f : 0f, 0f);

            Camera cam = Camera.main;
            if (cam != null)
            {
                Undo.SetTransformParent(cam.transform, player.transform, "Parent Camera");
                cam.transform.localPosition = new Vector3(0f, 0.7f, 0f);
                cam.transform.localRotation = Quaternion.identity;

                var pcSo = new SerializedObject(pc);
                pcSo.FindProperty("_cameraPivot").objectReferenceValue = cam.transform;
                pcSo.ApplyModifiedProperties();
            }
            else
            {
                Debug.LogWarning("找不到標記為 MainCamera 的攝影機，請手動設定 Player 的 Camera Pivot。");
            }

            EditorSceneManager.MarkSceneDirty(cabin.scene);
            Debug.Log("已套用灰盒佈局（電梯 " + Width + " x " + Height + " x " + Depth + " 公尺）。請按 Ctrl+S 儲存場景。");
        }

        private static void PlaceDoor(GameObject door, Transform parent, float x)
        {
            Undo.RecordObject(door.transform, "Place Door");
            door.transform.SetParent(parent, true);
            door.transform.position = new Vector3(x, Height / 2f, DoorSide * Depth / 2f);
            door.transform.rotation = Quaternion.identity;
            door.transform.localScale = new Vector3(Width / 2f, Height, DoorThickness);
        }

        private static GameObject GetOrCreate(string name, System.Func<GameObject> create)
        {
            GameObject go = GameObject.Find(name);
            if (go != null) return go;

            go = create();
            go.name = name;
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            return go;
        }
    }
}
