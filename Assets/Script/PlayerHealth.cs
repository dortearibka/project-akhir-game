using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Status")]
    public float maxNyawa = 3f;
    public float nyawaSekarang; // Public biar bisa dibaca UI
    private bool sudahMati = false;
    
    // Variabel buat nyimpan nama pemenang sementara
    private string pemenangDisimpan = ""; 

    private Animator anim;
    private PlayerController scriptGerak;
    private PlayerAttack scriptTembak;

    void Start()
    {
        nyawaSekarang = maxNyawa;
        anim = GetComponent<Animator>();
        scriptGerak = GetComponent<PlayerController>();
        scriptTembak = GetComponent<PlayerAttack>();
    }

    public void KenaDamage(float damage)
    {
        if (sudahMati) return;

        nyawaSekarang -= damage;

        if (nyawaSekarang <= 0)
        {
            Mati();
        }
    }

    void Mati()
    {
        sudahMati = true;

        // 1. Animasi & Matikan Kontrol
        if (anim != null) anim.SetTrigger("Mati");
        GetComponent<Collider2D>().enabled = false; // Tembus pandang
        if (scriptGerak != null) scriptGerak.enabled = false;
        if (scriptTembak != null) scriptTembak.enabled = false;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

        // 2. TENTUKAN SIAPA PEMENANGNYA
        if (gameObject.name == "Santa") 
        {
            pemenangDisimpan = "GINGERBREAD"; // Kalau Santa mati, Ginger menang
        }
        else 
        {
            pemenangDisimpan = "SANTA"; // Kalau Ginger mati, Santa menang
        }

        // 3. TUNGGU 1.5 DETIK BARU MUNCUL PANEL (PENTING!)
        Invoke("LaporKeManager", 1.5f);
    }

    // Fungsi rahasia yang dipanggil setelah nunggu 1.5 detik
    void LaporKeManager()
    {
        if (GameManager.Instance != null)
        {
             GameManager.Instance.PemicuGameOver(pemenangDisimpan);
        }
    }
}