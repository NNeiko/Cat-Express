using UnityEngine;

public class FloatingObject : MonoBehaviour
{
    public float kecepatan = 1f;
    public float jarak = 2f;

    private Vector3 posisiAwal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        posisiAwal = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float posisiBaru = posisiAwal.y + Mathf.Sin(Time.time * kecepatan) * jarak;
        transform.position = new Vector3(posisiAwal.x, posisiBaru, posisiAwal.z);
    }
}
