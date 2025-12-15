using UnityEngine;

public class ScriptPeluru : MonoBehaviour
{
    public float kecepatan = 15f;
    private float arahGerak = 0f;

    void Start()
    {
        Destroy(gameObject, 3f); // Hancur otomatis kalau gak kena apa-apa
    }

    public void SetArah(float arahBaru)
    {
        arahGerak = arahBaru;
        if (arahGerak < 0)
        {
            Vector3 s = transform.localScale;
            s.x = -Mathf.Abs(s.x);
            transform.localScale = s;
        }
    }

    void Update()
    {
        if (arahGerak == 0) return;
        transform.Translate(Vector3.right * arahGerak * kecepatan * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Cek jika yang ditabrak adalah Lantai
        if (other.CompareTag("Lantai"))
        {
            Destroy(gameObject);
        }
        // Cek jika yang ditabrak adalah Player (Musuh)
        else if (other.CompareTag("Player"))
        {
            // Panggil script Health milik korban
            PlayerHealth darahKorban = other.GetComponent<PlayerHealth>();

            if (darahKorban != null)
            {
                darahKorban.KenaDamage(1); // Kurangi 1 nyawa
            }

            Destroy(gameObject); // Hancurkan peluru setelah kena
        }
    }
}