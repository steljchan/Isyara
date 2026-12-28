namespace Isyara.Data
{
    /// <summary>Data satu kartu fisik.</summary>
    public class Kartu
    {
        public readonly string id;     // nama Image Target di Vuforia, contoh "kartu_a"
        public readonly string label;  // yang tampil di chip, contoh "A"
        public readonly string kata;   // kata di kartu, contoh "AYAM"

        public Kartu(string label, string kata)
        {
            this.label = label;
            this.kata = kata;
            id = "kartu_" + label.ToLower();
        }
    }

    /// <summary>
    /// Daftar 36 kartu ISYARA (A–Z, 1–10).
    /// Kata harus sama dengan tulisan di kartu cetak.
    /// </summary>
    public static class DaftarKartu
    {
        public static readonly Kartu[] Semua =
        {
            new Kartu("A", "AYAM"),    new Kartu("B", "BOLA"),    new Kartu("C", "CICAK"),
            new Kartu("D", "DOMBA"),   new Kartu("E", "ELANG"),   new Kartu("F", "FLAMINGO"),
            new Kartu("G", "GAJAH"),   new Kartu("H", "HARIMAU"), new Kartu("I", "IKAN"),
            new Kartu("J", "JERAPAH"), new Kartu("K", "KUCING"),  new Kartu("L", "LEBAH"),
            new Kartu("M", "MOBIL"),   new Kartu("N", "NANAS"),   new Kartu("O", "ORANGUTAN"),
            new Kartu("P", "PISANG"),  new Kartu("Q", "QUEEN"),   new Kartu("R", "RUSA"),
            new Kartu("S", "SAPI"),    new Kartu("T", "TOPI"),    new Kartu("U", "ULAR"),
            new Kartu("V", "VAS"),     new Kartu("W", "WORTEL"),  new Kartu("X", "XILOFON"),
            new Kartu("Y", "YOYO"),    new Kartu("Z", "ZEBRA"),

            new Kartu("1", "SATU"),   new Kartu("2", "DUA"),    new Kartu("3", "TIGA"),
            new Kartu("4", "EMPAT"),  new Kartu("5", "LIMA"),   new Kartu("6", "ENAM"),
            new Kartu("7", "TUJUH"),  new Kartu("8", "DELAPAN"), new Kartu("9", "SEMBILAN"),
            new Kartu("10", "SEPULUH"),
        };
    }
}
