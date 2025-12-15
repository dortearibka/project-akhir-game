using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Status Game")]
    public int totalHadiahTerkumpul = 0;
    public int targetHadiah = 10;
    public bool gameSelesai = false;

    [Header("UI In-Game")]
    public TMP_Text teksSkorHadiah;

    [Header("UI Game Over")]
    public GameObject panelGameOver; 
    public TMP_Text teksPemenang;    

    void Awake()
    {
        // Setup Singleton
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // PENTING: Pastikan waktu berjalan normal saat scene baru dimuat
        Time.timeScale = 1; 
        
        if (teksSkorHadiah != null)
            teksSkorHadiah.text = totalHadiahTerkumpul.ToString();
    }

    // --- LOGIKA HADIAH (Biarkan seperti aslinya) ---
    public void TambahHadiah(int jumlah)
    {
        if (gameSelesai) return;

        totalHadiahTerkumpul += jumlah;

        if (teksSkorHadiah != null)
            teksSkorHadiah.text = totalHadiahTerkumpul.ToString();

        if (totalHadiahTerkumpul >= targetHadiah)
        {
            MunculkanPemenang("SANTA MENANG!");
        }
    }

    // --- LOGIKA GAME OVER & WIN ---
    public void PemicuGameOver(string namaPemenang)
    {
        if (!gameSelesai)
        {
            MunculkanPemenang(namaPemenang + " MENANG!");
        }
    }

    void MunculkanPemenang(string pesan)
    {
        gameSelesai = true;
        
        if (panelGameOver != null) 
        {
            panelGameOver.SetActive(true);
            if (teksPemenang != null) teksPemenang.text = pesan;
        }

        // Pause Game
        Time.timeScale = 0; 
    }

    // ==========================================
    // FUNGSI UNTUK TOMBOL UI (Hubungkan ke Button)
    // ==========================================

    // 1. Fungsi untuk Tombol "Main Lagi"
    public void RestartGame()
    {
        Time.timeScale = 1; // Kembalikan waktu jadi normal
        
        // Load ulang scene yang sedang aktif saat ini
        string sceneSaatIni = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(sceneSaatIni);
    }

    // 2. Fungsi untuk Tombol "Menu Utama" (Opsional)
    public void KeMainMenu()
    {
        Time.timeScale = 1; // Kembalikan waktu jadi normal
        SceneManager.LoadScene("MainMenu"); // Pastikan nama scene menu kamu "MainMenu"
    }
}