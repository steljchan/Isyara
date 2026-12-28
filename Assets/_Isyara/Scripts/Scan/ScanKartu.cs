using UnityEngine;
using Vuforia;
using Isyara.Avatar;
using Isyara.Data;

namespace Isyara.Scan
{
    /// <summary>
    /// Membuat Image Target untuk semua kartu di DaftarKartu dari database Vuforia,
    /// lalu memberi tahu UI dan avatar saat kartu terlihat atau hilang.
    /// </summary>
    public class ScanKartu : MonoBehaviour
    {
        [Tooltip("Database Vuforia di StreamingAssets")]
        [SerializeField] string database = "Vuforia/Isyara.xml";

        [SerializeField] ScanUIController ui;
        [SerializeField] AvatarIsyara avatar;

        [Tooltip("[S] SRS: kartu hilang >= 3 detik lalu muncul lagi -> animasi diulang")]
        [SerializeField] float detikUlang = 3f;

        Kartu _kartuAktif;        // kartu yang sedang tampil
        Kartu _kartuTerakhir;
        float _waktuHilang = -100f;

        void Start()
        {
            VuforiaApplication.Instance.OnVuforiaStarted += BuatSemuaTarget;
            if (VuforiaApplication.Instance.IsRunning) BuatSemuaTarget();

            ui.Ulangi += avatar.Ulangi;
            ui.Putar += avatar.Putar;
            ui.PelanBerubah += avatar.SetPelan;
            ui.AvatarBerubah += avatar.GantiJenis;
            avatar.GantiJenis(ui.Avatar);
        }

        bool _sudahDibuat;

        void BuatSemuaTarget()
        {
            if (_sudahDibuat) return;
            _sudahDibuat = true;

            foreach (Kartu kartu in DaftarKartu.Semua)
            {
                var target = VuforiaBehaviour.Instance.ObserverFactory.CreateImageTarget(database, kartu.id);
                if (target == null)
                {
                    Debug.LogWarning("[ScanKartu] Target tidak ada di database: " + kartu.id);
                    continue;
                }
                target.name = "Target " + kartu.id;

                Kartu k = kartu; // salinan untuk lambda
                target.OnTargetStatusChanged += (observer, status) => StatusBerubah(k, observer, status);
            }
        }

        void StatusBerubah(Kartu kartu, ObserverBehaviour observer, TargetStatus status)
        {
            bool terlihat = status.Status == Status.TRACKED || status.Status == Status.EXTENDED_TRACKED;

            if (terlihat && _kartuAktif == null)
            {
                _kartuAktif = kartu;
                bool dariAwal = kartu != _kartuTerakhir || Time.time - _waktuHilang >= detikUlang;
                ui.TampilkanKartu(kartu.label, kartu.kata);
                avatar.Tampilkan(kartu, observer.transform, dariAwal);
            }
            else if (!terlihat && _kartuAktif == kartu)
            {
                _kartuAktif = null;
                _kartuTerakhir = kartu;
                _waktuHilang = Time.time;
                ui.SembunyikanKartu();
                avatar.Sembunyikan();
            }
        }

        void OnDestroy()
        {
            if (VuforiaApplication.Instance != null)
                VuforiaApplication.Instance.OnVuforiaStarted -= BuatSemuaTarget;
        }
    }
}
