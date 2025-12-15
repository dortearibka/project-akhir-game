using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    [Header("Pengaturan")]
    public Transform posisiTembak;
    public GameObject prefabPeluru;
    public KeyCode tombolTembak;
    public float jedaTembak = 0.5f;

    [Header("Audio")]
    public AudioSource sumberSuara; // Speaker
    public AudioClip suaraTembak;   // Kasetnya

    [Header("Arah Tembakan Manual")]
    public bool mulaiHadapKiri = false; 
    private float arahTerakhir = 1f;
    private float waktuBolehTembak = 0f;
    private Collider2D colliderPenembak;

    void Start()
    {
        colliderPenembak = GetComponent<Collider2D>();
        
        // Cek apakah AudioSource sudah ada? Kalau belum, pasang otomatis
        if (sumberSuara == null)
            sumberSuara = GetComponent<AudioSource>();

        if (mulaiHadapKiri) arahTerakhir = -1f;
        else arahTerakhir = 1f;
    }

    void Update()
    {
        if (gameObject.name == "Santa")
        {
            if (Input.GetKey(KeyCode.D)) arahTerakhir = 1f;
            if (Input.GetKey(KeyCode.A)) arahTerakhir = -1f;
        }
        else
        {
            if (Input.GetKey(KeyCode.RightArrow)) arahTerakhir = 1f;
            if (Input.GetKey(KeyCode.LeftArrow)) arahTerakhir = -1f;
        }

        if (Input.GetKeyDown(tombolTembak) && Time.time > waktuBolehTembak)
        {
            Tembak();
            waktuBolehTembak = Time.time + jedaTembak;
        }
    }

    void Tembak()
    {
        GameObject peluru = Instantiate(prefabPeluru, posisiTembak.position, Quaternion.identity);
        
        Collider2D colliderPeluru = peluru.GetComponent<Collider2D>();
        if (colliderPeluru != null && colliderPenembak != null)
        {
            Physics2D.IgnoreCollision(colliderPeluru, colliderPenembak);
        }

        ScriptPeluru logikaPeluru = peluru.GetComponent<ScriptPeluru>();
        if (logikaPeluru != null)
        {
            logikaPeluru.SetArah(arahTerakhir);
        }

        // --- MAINKAN SUARA ---
        if (sumberSuara != null && suaraTembak != null)
        {
            // PlayOneShot cocok untuk SFX pendek yang sering diulang
            sumberSuara.PlayOneShot(suaraTembak);
        }
    }
}