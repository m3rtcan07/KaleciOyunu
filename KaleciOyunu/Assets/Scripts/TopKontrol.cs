using UnityEngine;
using System.Collections;

public class TopKontrol : MonoBehaviour
{
    public float minHiz = 7f;
    public float maxHiz = 14f;
    public float atisGecikmesi = 2.5f;
    public ParticleSystem golEfekti;
    public ParticleSystem kurtarisEfekti;
    public Animator karakterAnimator;
    public Transform karakter;

    private Vector3[] hedefler = new Vector3[]
    {
        new Vector3(-2.4f, 0.4f, 2f),
        new Vector3( 2.4f, 0.4f, 2f),
        new Vector3(-2.0f, 2.2f, 2f),
        new Vector3( 2.0f, 2.2f, 2f),
        new Vector3( 0.0f, 1.5f, 2f),
        new Vector3(-1.5f, 0.5f, 2f),
        new Vector3( 1.5f, 0.5f, 2f),
    };

    private Rigidbody rb;
    private Vector3 baslangic;
    private bool atildi = false;
    private bool puanVerildi = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        baslangic = transform.position;
        StartCoroutine(AtisBaslat());
    }

    IEnumerator AtisBaslat()
    {
        atildi = false;
        puanVerildi = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = baslangic;

        if (karakter != null)
        {
            karakter.position = new Vector3(0f, 0f, 5.8f);
            karakter.rotation = Quaternion.Euler(0f, 180f, 0f);
        }

        yield return new WaitForSeconds(atisGecikmesi);

        Vector3 hedef = hedefler[Random.Range(0, hedefler.Length)];

        if (karakterAnimator != null)
            karakterAnimator.SetTrigger("Vur");

        yield return new WaitForSeconds(0.6f);

        Vector3 yon = (hedef - transform.position).normalized;
        RaycastHit hit;
        if (Physics.Raycast(transform.position, yon, out hit, 15f))
            Debug.Log("Yolda: " + hit.collider.name);

        rb.linearVelocity = yon * Random.Range(minHiz, maxHiz);
        atildi = true;
    }

    void LateUpdate()
    {
        if (!atildi || puanVerildi) return;
        if (transform.position.z < 1f)
        {
            puanVerildi = true;
            if (golEfekti != null)
                Instantiate(golEfekti, transform.position, Quaternion.identity);
            PuanYonetici.Instance.PuanDegistir(-1, "GOL! -1");
            StartCoroutine(Sifirla());
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!atildi || puanVerildi) return;
        if (other.CompareTag("Eldiven"))
        {
            puanVerildi = true;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            if (kurtarisEfekti != null)
                Instantiate(kurtarisEfekti, transform.position, Quaternion.identity);
            PuanYonetici.Instance.PuanDegistir(+1, "KURTARIŞ! +1");
            StartCoroutine(Sifirla());
        }
    }

    IEnumerator Sifirla()
    {
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(AtisBaslat());
    }
}