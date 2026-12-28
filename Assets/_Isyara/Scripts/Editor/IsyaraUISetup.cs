using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Isyara.EditorTools
{
    /// <summary>
    /// Menu ISYARA > UI. Cukup dijalankan SEKALI oleh satu orang, lalu hasilnya (asset, scene, .meta) di-commit.
    /// Teman yang pull tidak perlu menjalankan menu ini lagi.
    /// </summary>
    public static class IsyaraUISetup
    {
        const string UiDir = "Assets/_Isyara/UI";
        const string PanelPath = UiDir + "/IsyaraPanelSettings.asset";
        const string ThemePath = UiDir + "/IsyaraRuntimeTheme.tss";
        const string SceneDir = "Assets/_Isyara/Scenes";

        // Frame Figma iPhone 14/15 Pro = 393 x 852, jadi ukuran px di USS sama dengan di Figma.
        static readonly Vector2Int ReferenceResolution = new Vector2Int(393, 852);

        [MenuItem("ISYARA/UI/1. Siapkan Panel Settings", priority = 1)]
        public static PanelSettings SiapkanPanelSettings()
        {
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelPath);
            if (ps != null) return ps;

            Directory.CreateDirectory(UiDir);
            if (!File.Exists(ThemePath))
            {
                File.WriteAllText(ThemePath, "@import url(\"unity-theme://default\");\n");
                AssetDatabase.ImportAsset(ThemePath);
            }

            ps = ScriptableObject.CreateInstance<PanelSettings>();
            ps.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = ReferenceResolution;
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0f; // ikut lebar layar (aplikasi portrait)

            AssetDatabase.CreateAsset(ps, PanelPath);
            AssetDatabase.SaveAssets();
            Debug.Log($"[ISYARA] Panel Settings dibuat: {PanelPath}");
            return ps;
        }

        [MenuItem("ISYARA/UI/2. Pasang UI Home di scene yang terbuka", priority = 20)]
        static void PasangHome() => Pasang<Isyara.UI.HomeUI>("UI Home", "Home");

        [MenuItem("ISYARA/UI/2. Pasang UI Scan di scene yang terbuka", priority = 21)]
        static void PasangScan() => Pasang<Isyara.Scan.ScanUIController>("UI Scan", "Scan");

        [MenuItem("ISYARA/UI/3. Buat scene Home dan Scan (jika belum ada)", priority = 40)]
        static void BuatScene()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            BuatSatu("Home", ar: false);
            BuatSatu("Scan", ar: true);
        }

        static GameObject Pasang<T>(string namaObjek, string namaUxml) where T : Component
        {
            var uxmlPath = $"{UiDir}/Uxml/{namaUxml}.uxml";
            var vta = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(uxmlPath);
            if (vta == null)
            {
                Debug.LogError($"[ISYARA] UXML tidak ditemukan: {uxmlPath}");
                return null;
            }

            var go = GameObject.Find(namaObjek);
            if (go == null)
            {
                go = new GameObject(namaObjek);
                Undo.RegisterCreatedObjectUndo(go, "Pasang " + namaObjek);
            }

            var doc = go.GetComponent<UIDocument>();
            if (doc == null) doc = go.AddComponent<UIDocument>();
            doc.panelSettings = SiapkanPanelSettings();
            doc.visualTreeAsset = vta;

            if (go.GetComponent<T>() == null) go.AddComponent<T>();

            EditorSceneManager.MarkSceneDirty(go.scene);
            Selection.activeGameObject = go;
            return go;
        }

        static void BuatSatu(string nama, bool ar)
        {
            var path = $"{SceneDir}/{nama}.unity";
            if (File.Exists(path))
            {
                Debug.Log($"[ISYARA] {path} sudah ada, dilewati. Buka scene itu lalu pakai menu 2 untuk memasang UI.");
                return;
            }
            Directory.CreateDirectory(SceneDir);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            var cam = Camera.main;
            if (cam != null && !ar)
            {
                cam.clearFlags = CameraClearFlags.SolidColor;
                cam.backgroundColor = new Color32(0xFF, 0xF7, 0xEC, 0xFF); // krem #FFF7EC
            }

            if (ar) Pasang<Isyara.Scan.ScanUIController>("UI Scan", "Scan");
            else Pasang<Isyara.UI.HomeUI>("UI Home", "Home");

            EditorSceneManager.SaveScene(scene, path);
            TambahKeBuild(path);

            if (ar)
                Debug.Log("[ISYARA] Scene Scan dibuat. Ganti 'Main Camera' dengan Vuforia ARCamera " +
                          "(GameObject > Vuforia Engine > AR Camera), lalu tambahkan Image Target kartu.");
        }

        static void TambahKeBuild(string path)
        {
            var list = EditorBuildSettings.scenes.ToList();
            if (list.Any(s => s.path == path)) return;
            list.Add(new EditorBuildSettingsScene(path, true));
            EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
