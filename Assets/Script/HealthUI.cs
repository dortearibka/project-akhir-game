using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Sambungan")]
    public PlayerHealth playerTarget;
    
    // Kita ganti variabel tunggal menjadi ARRAY (Daftar)
    // Tanda [] artinya "Banyak"
    public Image[] daftarHati; 

    void Update()
    {
        if (playerTarget != null)
        {
            // PANGGIL FUNGSI UPDATE TAMPILAN
            UpdateHati();
        }
    }

    void UpdateHati()
    {
        // Loop untuk mengecek setiap hati satu per satu
        for (int i = 0; i < daftarHati.Length; i++)
        {
            // LOGIKA MATEMATIKA CERDAS:
            // Misal Nyawa = 2.5
            
            // Hati ke-0 (Hati 1): 2.5 - 0 = 2.5 -> Clamp jadi 1 (Penuh)
            // Hati ke-1 (Hati 2): 2.5 - 1 = 1.5 -> Clamp jadi 1 (Penuh)
            // Hati ke-2 (Hati 3): 2.5 - 2 = 0.5 -> Clamp jadi 0.5 (Setengah)
            
            // Mathf.Clamp01 memaksa angka tidak boleh lebih dari 1 atau kurang dari 0
            daftarHati[i].fillAmount = Mathf.Clamp01(playerTarget.nyawaSekarang - i);
        }
    }
}