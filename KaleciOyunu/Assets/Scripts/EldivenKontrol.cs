using UnityEngine;
using UnityEngine.InputSystem;

public class EldivenKontrol : MonoBehaviour
{
    public float hareketHizi = 10f;
    public float xSinir = 2.8f;
    public float ySinir = 2.8f;

    private Camera mainCam;
    private Vector3 hedefPozisyon;

    void Start()
    {
        mainCam = Camera.main;
        hedefPozisyon = transform.position;
    }

    void Update()
    {
        if (Mouse.current.leftButton.isPressed)
            MousePozisyonuAl();
    }

    void FixedUpdate()
    {
        transform.position = Vector3.Lerp(
            transform.position,
            hedefPozisyon,
            hareketHizi * Time.deltaTime
        );
    }

    void MousePozisyonuAl()
    {
        Vector2 mousePos2D = Mouse.current.position.ReadValue();
        Vector3 mousePos = new Vector3(mousePos2D.x, mousePos2D.y,
            Mathf.Abs(mainCam.transform.position.z - transform.position.z));
        Vector3 dunyaPos = mainCam.ScreenToWorldPoint(mousePos);
        dunyaPos.x = Mathf.Clamp(dunyaPos.x, -xSinir, xSinir);
        dunyaPos.y = Mathf.Clamp(dunyaPos.y, 0.2f, ySinir);
        dunyaPos.z = transform.position.z;
        hedefPozisyon = dunyaPos;
    }
}