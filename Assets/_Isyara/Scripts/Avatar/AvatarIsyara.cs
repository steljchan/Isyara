using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using Isyara.Data;

namespace Isyara.Avatar
{
    /// <summary>
    /// Satu avatar (perempuan / laki-laki) yang dipakai untuk semua kartu.
    /// Klip isyarat diambil dari folder Resources/Avatars sesuai label kartu.
    /// </summary>
    public class AvatarIsyara : MonoBehaviour
    {
        [Header("Model avatar (seret FBX animasi_melambai)")]
        [SerializeField] GameObject modelPerempuan;
        [SerializeField] GameObject modelLakiLaki;

        [Header("Tampilan di atas kartu")]
        [Tooltip("Tinggi avatar dalam meter. Kartu A6 lebarnya 0,105 m.")]
        [SerializeField] float tinggiAvatar = 0.12f;
        [Tooltip("Ubah ke 0 jika avatar membelakangi kamera")]
        [SerializeField] float rotasiAwalY = 180f;
        [SerializeField] float derajatPutar = 90f;
        [Tooltip("[S] SRS: mode Pelan = 0,5x")]
        [SerializeField] float kecepatanPelan = 0.5f;

        GameObject _avatar;          // model yang sedang dipakai
        int _jenis = 1;              // 0 = laki-laki, 1 = perempuan
        Kartu _kartu;
        Transform _kartuTransform;
        PlayableGraph _graph;
        AnimationClipPlayable _playable;
        bool _pelan;
        float _yaw, _yawTujuan;

        // ---------- dipanggil dari ScanKartu ----------

        public void Tampilkan(Kartu kartu, Transform kartuTransform, bool dariAwal)
        {
            bool kartuBaru = kartu != _kartu;
            _kartu = kartu;
            _kartuTransform = kartuTransform;

            if (_avatar == null) BuatAvatar();
            TaruhDiAtasKartu(kartuBaru);
            _avatar.SetActive(true);

            if (dariAwal || kartuBaru || !_graph.IsValid()) MainkanIsyarat();
            else _graph.Play();      // kartu muncul lagi < 3 detik: lanjutkan
        }

        public void Sembunyikan()
        {
            if (_graph.IsValid()) _graph.Stop();
            if (_avatar != null) _avatar.SetActive(false);
        }

        public void Ulangi()
        {
            if (_kartu != null && _avatar != null && _avatar.activeSelf) MainkanIsyarat();
        }

        public void SetPelan(bool pelan)
        {
            _pelan = pelan;
            if (_playable.IsValid()) _playable.SetSpeed(pelan ? kecepatanPelan : 1f);
        }

        public void Putar() => _yawTujuan += derajatPutar;

        public void GantiJenis(int jenis)
        {
            if (jenis == _jenis) return;
            _jenis = jenis;
            bool sedangTampil = _avatar != null && _avatar.activeSelf;
            if (_graph.IsValid()) _graph.Destroy();
            if (_avatar != null) Destroy(_avatar);
            _avatar = null;
            if (sedangTampil) Tampilkan(_kartu, _kartuTransform, true);
        }

        // ---------- bagian dalam ----------

        void BuatAvatar()
        {
            var model = _jenis == 0 ? modelLakiLaki : modelPerempuan;
            _avatar = Instantiate(model);
            _avatar.name = _jenis == 0 ? "Avatar LakiLaki" : "Avatar Perempuan";
        }

        void TaruhDiAtasKartu(bool kartuBaru)
        {
            var t = _avatar.transform;
            t.SetParent(null);
            t.localScale = Vector3.one;
            float tinggiAsli = HitungTinggi(_avatar);

            t.SetParent(_kartuTransform, false);
            t.localPosition = Vector3.zero;
            float skala = tinggiAvatar / Mathf.Max(tinggiAsli, 0.0001f);
            t.localScale = Vector3.one * skala / _kartuTransform.lossyScale.x;

            if (kartuBaru) _yaw = _yawTujuan = rotasiAwalY;
            t.localRotation = Quaternion.Euler(0f, _yaw, 0f);
        }

        void MainkanIsyarat()
        {
            string akhiran = _jenis == 0 ? "cowok" : "cewek";
            AnimationClip klip = AmbilKlip($"Avatars/{akhiran}/isyarat_{_kartu.label}_{akhiran}");
            if (klip == null)
            {
                Debug.LogWarning($"[AvatarIsyara] Animasi isyarat_{_kartu.label}_{akhiran} tidak ditemukan di Resources/Avatars/{akhiran}");
                return;
            }

            // Armature di setiap FBX Blender diberi nama berbeda (cewek_A, cewek_B, ...).
            // Supaya klip menempel ke model, nama armature model disamakan dulu.
            Transform armature = CariArmature(_avatar.transform);
            if (armature != null) armature.name = $"{akhiran}_{_kartu.label}";
            var animator = _avatar.GetComponent<Animator>();
            animator.Rebind();

            if (_graph.IsValid()) _graph.Destroy();
            _graph = PlayableGraph.Create("Isyarat " + _kartu.label);
            var output = AnimationPlayableOutput.Create(_graph, "Animasi", animator);
            _playable = AnimationClipPlayable.Create(_graph, klip);
            _playable.SetSpeed(_pelan ? kecepatanPelan : 1f);
            output.SetSourcePlayable(_playable);
            _graph.Play();
        }

        static AnimationClip AmbilKlip(string path)
        {
            foreach (var k in Resources.LoadAll<AnimationClip>(path))
                if (!k.name.StartsWith("__preview__")) return k;
            return null;
        }

        // Armature = induk dari tulang bernama "root"
        static Transform CariArmature(Transform t)
        {
            foreach (var anak in t.GetComponentsInChildren<Transform>(true))
                if (anak.name == "root") return anak.parent;
            return null;
        }

        static float HitungTinggi(GameObject go)
        {
            var renderers = go.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return 0f;
            Bounds b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            return b.size.y;
        }

        void Update()
        {
            if (_avatar == null || Mathf.Approximately(_yaw, _yawTujuan)) return;
            _yaw = Mathf.MoveTowards(_yaw, _yawTujuan, 360f * Time.deltaTime);
            _avatar.transform.localRotation = Quaternion.Euler(0f, _yaw, 0f);
        }

        void OnDestroy()
        {
            if (_graph.IsValid()) _graph.Destroy();
        }
    }
}
