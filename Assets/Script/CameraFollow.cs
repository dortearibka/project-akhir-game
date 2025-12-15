using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target Pemain")]
    public Transform player1; // Masukkan Santa
    public Transform player2; // Masukkan Gingerbread

    [Header("Pengaturan Gerak")]
    public float kecepatanKamera = 5f; // Semakin besar semakin responsif
    public Vector3 offset; // Jarak kamera (Wajib Z = -10)

    void LateUpdate()
    {
        // PENCEGAHAN ERROR:
        // Jika salah satu pemain mati (Destroyed), script ini stop biar gak error
        if (player1 == null || player2 == null) return;

        // 1. HITUNG TITIK TENGAH (Rata-rata posisi Santa & Ginger)
        // Rumus: (Posisi1 + Posisi2) dibagi 2
        Vector3 titikTengah = (player1.position + player2.position) / 2;

        // 2. TENTUKAN POSISI TUJUAN
        // Kita ambil X dari titik tengah
        // Kita kunci Y (agar kamera tidak naik turun kalau pemain lompat) -> Opsional, bisa dihapus kalau mau ikut naik
        // Kita paksa Z tetap -10 dari Offset
        Vector3 posisiTujuan = new Vector3(titikTengah.x, transform.position.y, -10f) + offset;

        // Jika Anda mau kamera IKUT NAIK TURUN juga, pakai baris ini (hapus tanda // di depannya):
        // Vector3 posisiTujuan = titikTengah + offset;

        // 3. GERAKKAN KAMERA (Smooth Lerp)
        // Lerp membuat gerakan kamera tidak kaku/patah-patah
        transform.position = Vector3.Lerp(transform.position, posisiTujuan, kecepatanKamera * Time.deltaTime);
    }
}