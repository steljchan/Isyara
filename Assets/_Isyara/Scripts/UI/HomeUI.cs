using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace Isyara.UI
{
    /// <summary>
    /// Layar Home (UI Toolkit). Tampilan ada di UI/Uxml/Home.uxml dan UI/Uss/Home.uss.
    /// Script ini hanya menghubungkan tombol dan mengisi teks.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class HomeUI : MonoBehaviour
    {
        [Header("Nama scene tujuan (harus ada di Build Profiles)")]
        [SerializeField] string sceneScan = "Scan";
        [SerializeField] string sceneLatihan = "PetaLevel";
        [SerializeField] string sceneProgres = "Progres";

        [Tooltip("Jumlah level total. Acuan: 36 level (PROMPT_TAHAPAN, tabel level).")]
        [SerializeField] int jumlahLevel = 36;

        public event Action ScanDitekan;
        public event Action LatihanDitekan;
        public event Action ProgresDitekan;

        Label _lblSapaan, _lblProgres;
        VisualElement _progressFill;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            _lblSapaan = root.Q<Label>("lbl-sapaan");
            _lblProgres = root.Q<Label>("lbl-progres");
            _progressFill = root.Q<VisualElement>("progress-fill");

            root.Q<Button>("btn-scan").clicked += () => Buka(sceneScan, ScanDitekan);
            root.Q<Button>("btn-latihan").clicked += () => Buka(sceneLatihan, LatihanDitekan);
            root.Q<Button>("btn-progres").clicked += () => Buka(sceneProgres, ProgresDitekan);

            SafeArea.PasangPadding(root.Q<VisualElement>("safe-area"));

            SetProgres(0); // TODO Tahap 2: ambil dari SaveSystem (jumlah level yang sudah selesai)
        }

        /// <summary>Sapaan "Halo!" atau "Halo, Nama!" (nama dari Profil jika ada).</summary>
        public void SetNama(string nama)
        {
            _lblSapaan.text = string.IsNullOrWhiteSpace(nama) ? "Halo!" : $"Halo, {nama}!";
        }

        /// <summary>Isi kartu progres, contoh 5/36, dan panjang bar.</summary>
        public void SetProgres(int levelSelesai)
        {
            levelSelesai = Mathf.Clamp(levelSelesai, 0, jumlahLevel);
            _lblProgres.text = $"{levelSelesai}/{jumlahLevel}";
            _progressFill.style.width = Length.Percent(100f * levelSelesai / jumlahLevel);
        }

        void Buka(string scene, Action ev)
        {
            ev?.Invoke();
            // TODO: ganti ke SceneLoader.Load(scene) setelah SceneLoader dibuat (CLAUDE.md bagian 6).
            if (!string.IsNullOrEmpty(scene) && Application.CanStreamedLevelBeLoaded(scene))
                SceneManager.LoadScene(scene, LoadSceneMode.Single);
            else
                Debug.Log($"[HomeUI] Scene '{scene}' belum ada / belum masuk Build Profiles.");
        }
    }
}
