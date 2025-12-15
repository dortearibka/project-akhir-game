using UnityEngine;

public class ScriptHadiah : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D other)
    {
        // PENTING: Cek nama objeknya.
        // Sesuai desain, HANYA SANTA yang mengumpulkan hadiah.
        // Ginger tidak bisa ambil (atau bisa, tergantung mau Anda gimana).
        // Di sini saya buat KHUSUS SANTA.
        
        if (other.gameObject.name == "Santa") 
        {
            // 1. Tambah Skor di Game Manager (Kita buat setelah ini)
            GameManager.Instance.TambahHadiah(1);

            // 2. Mainkan suara 'Tring' (Nanti ditambahkan)
            
            // 3. Hancurkan objek hadiah ini
            Destroy(gameObject);
        }
    }
}