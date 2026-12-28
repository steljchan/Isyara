using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Isyara.UI;

namespace Isyara.Scan
{
    /// <summary>
    /// UI layar Scan (UI Toolkit) di atas kamera AR. Tampilan: UI/Uxml/Scan.uxml + UI/Uss/Scan.uss.
    /// Script lain (CardTargetHandler, AvatarPresenter) cukup memanggil TampilkanKartu / SembunyikanKartu
    /// dan mendengarkan event di bawah.
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ScanUIController : MonoBehaviour
    {
        [SerializeField] string sceneKembali = "Home";

        [Tooltip("[S] SRS: petunjuk scan muncul jika tidak ada kartu selama 5 detik. Pindahkan ke GameConfig nanti.")]
        [SerializeField] float detikPetunjuk = 5f;

        public event Action Kembali;
        public event Action Ulangi;
        public event Action Putar;
        public event Action CobaTirukan;
        public event Action<bool> PelanBerubah;   // true = kecepatan 0,5x
        public event Action<bool> MuteBerubah;    // true = suara mati
        public event Action<int> AvatarBerubah;   // 0 = laki-laki, 1 = perempuan

        VisualElement _chip, _hint;
        Label _lblHuruf, _lblKata, _lblMute;
        Button _btnUlangi, _btnPelan, _btnPutar, _btnMute, _btnCoba, _btnLaki, _btnPerempuan;

        bool _adaKartu, _pelan, _mute;
        float _detikTanpaKartu;

        public bool Pelan => _pelan;
        public bool Mute => _mute;
        public int Avatar { get; private set; } = 1;

        void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;

            _chip = root.Q("chip");
            _hint = root.Q("hint");
            _lblHuruf = root.Q<Label>("lbl-huruf");
            _lblKata = root.Q<Label>("lbl-kata");
            _lblMute = root.Q<Label>("lbl-mute");

            _btnUlangi = root.Q<Button>("btn-ulangi");
            _btnPelan = root.Q<Button>("btn-pelan");
            _btnPutar = root.Q<Button>("btn-putar");
            _btnMute = root.Q<Button>("btn-mute");
            _btnCoba = root.Q<Button>("btn-coba");
            _btnLaki = root.Q<Button>("btn-avatar-laki");
            _btnPerempuan = root.Q<Button>("btn-avatar-perempuan");

            root.Q<Button>("btn-kembali").clicked += OnKembali;
            _btnUlangi.clicked += () => Ulangi?.Invoke();
            _btnPutar.clicked += () => Putar?.Invoke();
            _btnCoba.clicked += () => CobaTirukan?.Invoke();
            _btnPelan.clicked += () => SetPelan(!_pelan, true);
            _btnMute.clicked += () => SetMute(!_mute, true);
            _btnLaki.clicked += () => SetAvatar(0, true);
            _btnPerempuan.clicked += () => SetAvatar(1, true);

            SafeArea.PasangPadding(root.Q("safe-top"), atas: true, bawah: false, samping: true);
            SafeArea.PasangSpacerBawah(root.Q("safe-bottom"));

            SembunyikanKartu();
        }

        void Update()
        {
            if (_adaKartu) return;
            _detikTanpaKartu += Time.deltaTime;
            _hint.EnableInClassList("is-hidden", _detikTanpaKartu < detikPetunjuk);
        }

        /// <summary>Dipanggil saat Vuforia mengenali kartu. Contoh: TampilkanKartu("B", "BOLA").</summary>
        public void TampilkanKartu(string hurufAtauAngka, string kata)
        {
            _adaKartu = true;
            _lblHuruf.text = hurufAtauAngka;
            _lblKata.text = string.IsNullOrEmpty(kata) ? "" : kata.ToUpperInvariant();
            _lblKata.EnableInClassList("is-hidden", string.IsNullOrEmpty(kata));
            _chip.RemoveFromClassList("is-hidden");
            _hint.AddToClassList("is-hidden");
            SetKontrolAktif(true);
        }

        /// <summary>Dipanggil saat kartu hilang dari kamera.</summary>
        public void SembunyikanKartu()
        {
            _adaKartu = false;
            _detikTanpaKartu = 0f;
            _chip.AddToClassList("is-hidden");
            SetKontrolAktif(false);
        }

        public void SetPelan(bool nilai, bool kirimEvent = false)
        {
            _pelan = nilai;
            _btnPelan.EnableInClassList("is-on", nilai);
            if (kirimEvent) PelanBerubah?.Invoke(nilai);
        }

        public void SetMute(bool nilai, bool kirimEvent = false)
        {
            _mute = nilai;
            // Mengikuti desain: tombol menunjukkan aksi. Suara nyala -> "Mute", suara mati -> "Suara".
            _btnMute.EnableInClassList("is-muted", nilai);
            _lblMute.text = nilai ? "Suara" : "Mute";
            if (kirimEvent) MuteBerubah?.Invoke(nilai);
        }

        public void SetAvatar(int indeks, bool kirimEvent = false)
        {
            Avatar = indeks;
            _btnLaki.EnableInClassList("is-selected", indeks == 0);
            _btnPerempuan.EnableInClassList("is-selected", indeks == 1);
            if (kirimEvent) AvatarBerubah?.Invoke(indeks);
        }

        void SetKontrolAktif(bool aktif)
        {
            _btnUlangi.SetEnabled(aktif);
            _btnPelan.SetEnabled(aktif);
            _btnPutar.SetEnabled(aktif);
            _btnCoba.SetEnabled(aktif);
            // Mute dan pilihan avatar tetap bisa dipakai walau belum ada kartu.
        }

        void OnKembali()
        {
            Kembali?.Invoke();
            // TODO: ganti ke SceneLoader.Kembali() setelah SceneLoader dibuat.
            if (Application.CanStreamedLevelBeLoaded(sceneKembali))
                SceneManager.LoadScene(sceneKembali, LoadSceneMode.Single);
        }

#if UNITY_EDITOR
        [ContextMenu("Uji: kartu B terdeteksi")]
        void UjiTampil() => TampilkanKartu("B", "Bola");

        [ContextMenu("Uji: kartu hilang")]
        void UjiHilang() => SembunyikanKartu();
#endif
    }
}
