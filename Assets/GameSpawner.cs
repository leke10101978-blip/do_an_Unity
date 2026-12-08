using UnityEngine;
using UnityEngine.AI;

public class GameSpawner : MonoBehaviour
{
    public GameObject prefabZombie;
    public GameObject prefabNangLuong;
    public float thoiGianSinhZombie = 5f;
    public float thoiGianSinhNangLuong = 9f;
    public float banKinhSinhVatThe = 10f;

    void Start()
    {
        if (MenuManager.mucDoKho == 2)
        {
            thoiGianSinhZombie = 3.5f;
        }

        InvokeRepeating(nameof(SinhZombie), 2f, thoiGianSinhZombie);
        InvokeRepeating(nameof(SinhNangLuong), 5f, thoiGianSinhNangLuong);
    }

    void SinhZombie()
    {
        Vector3 viTri = LayViTriNgauNhienTrenNavMesh();
        if (viTri != Vector3.zero && prefabZombie != null)
        {
            Instantiate(prefabZombie, viTri, Quaternion.identity);
        }
    }

    void SinhNangLuong()
    {
        Vector3 viTri = LayViTriNgauNhienTrenNavMesh();
        if (viTri != Vector3.zero && prefabNangLuong != null)
        {
            Instantiate(prefabNangLuong, viTri + Vector3.up * 0.5f, Quaternion.identity);
        }
    }

    Vector3 LayViTriNgauNhienTrenNavMesh()
    {
        Vector3 huongNgauNhien = Random.insideUnitSphere * banKinhSinhVatThe;
        huongNgauNhien.y = 0;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(huongNgauNhien, out hit, banKinhSinhVatThe, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return Vector3.zero;
    }
}