using UnityEngine;
using UnityEngine.UI; // PENTING: Tambahan untuk UI

public class PlayerController : MonoBehaviour
{
    [Header("Pengaturan")]
    public float kecepatan = 8f;
    public float kekuatanLompat = 12f;

    [Header("Tombol")]
    public KeyCode tombolKiri;
    public KeyCode tombolKanan;
    public KeyCode tombolLompat;

    [Header("Visual")]
    public bool menghadapKanan = true;

    [Header("UI Game Over")]
    public GameObject panelGameOver; // <--- TARIK PANEL GAME OVER KE SINI DI INSPECTOR

    private Rigidbody2D rb;
    private Animator anim;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (anim == null) 
        {
            Debug.LogError("ERROR: Tidak ada komponen ANIMATOR di objek " + gameObject.name);
        }
    }

    void Update()
    {
        // --- 1. INPUT GERAK ---
        float inputX = 0f;
        if (Input.GetKey(tombolKanan)) inputX = 1f;
        else if (Input.GetKey(tombolKiri)) inputX = -1f;

        // --- 2. FISIKA GERAK ---
        // Menggunakan linearVelocity (Unity 6)
        rb.linearVelocity = new Vector2(inputX * kecepatan, rb.linearVelocity.y);

        // --- 3. FLIP BADAN ---
        if (inputX > 0 && !menghadapKanan) BalikBadan();
        else if (inputX < 0 && menghadapKanan) BalikBadan();

        // --- 4. LOMPAT ---
        if (Input.GetKeyDown(tombolLompat) && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
        {
            rb.AddForce(new Vector2(0, kekuatanLompat), ForceMode2D.Impulse);
        }

        // --- 5. ANIMASI ---
        if (anim != null)
        {
            anim.SetBool("Jalan", inputX != 0);
            
            bool diUdara = Mathf.Abs(rb.linearVelocity.y) > 0.5f;
            anim.SetBool("Lompat", diUdara);
        }
    }

    // FUNGSI DETEKSI TABRAKAN TRIGGER (AIR)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Pastikan objek air kamu Tag-nya sudah diganti jadi "Air"
        if (collision.CompareTag("Air"))
        {
            Die();
        }
    }

    // FUNGSI KEMATIAN
   void Die()
    {
        Debug.Log("Player Mati!");

        // 1. Matikan Script Kontrol (Supaya gak bisa gerak kiri/kanan)
        this.enabled = false; 

        // 2. Mainkan Animasi Mati
        if(anim != null) anim.SetTrigger("Mati");

        // --- BAGIAN YANG DIUBAH ---
        
        // HAPUS ATAU KOMEN BARIS INI (Ini biang keroknya):
        // rb.bodyType = RigidbodyType2D.Static; 
        // rb.linearVelocity = Vector2.zero;

        // GANTI DENGAN INI:
        // Matikan Collider PLAYER (bukan air), supaya dia tembus ke bawah
        Collider2D col = GetComponent<Collider2D>();
        if(col != null) col.enabled = false;

        // (Opsional) Beri sedikit lompatan kecil sebelum tenggelam biar dramatis
        if(rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Reset kecepatan dulu
            rb.AddForce(new Vector2(0, 5f), ForceMode2D.Impulse); // Loncat dikit
        }

        // ---------------------------

        // 4. MUNCULKAN PANEL GAME OVER
        if (panelGameOver != null)
        {
            panelGameOver.SetActive(true);
        }
    }

    void BalikBadan()
    {
        menghadapKanan = !menghadapKanan;
        Vector3 s = transform.localScale;
        s.x *= -1;
        transform.localScale = s;
    }
}