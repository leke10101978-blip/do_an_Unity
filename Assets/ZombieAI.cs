using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;
using TMPro;

public class ZombieAI : MonoBehaviour
{
    public float mauToiDa = 30f;
    public float tocDoDiChuyen = 1.6f;
    public float satThuongTanCong = 5f;
    public float thoiGianHoiChieuDanh = 1.8f;
    public GameObject prefabNangLuongRoiRa;

    private Slider thanhMauUI;
    private TextMeshProUGUI txtMauZombie;
    private GameObject canvasMauObj;

    private float mauHienTai;
    private NavMeshAgent agent;
    private Animator anim;
    private Transform mucTieuPlayer;
    private Transform camTransform;
    private PlayerController playerScript;
    private float thoiGianDanhTiepTheo = 0f;
    private bool daChet = false;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();

        mauToiDa = 30f;
        tocDoDiChuyen = 1.6f;
        satThuongTanCong = 5f;

        if (MenuManager.mucDoKho == 2)
        {
            mauToiDa = 40f;
            tocDoDiChuyen = 2.4f;
            satThuongTanCong = 8f;
        }

        mauHienTai = mauToiDa;
        agent.speed = tocDoDiChuyen;

        TaoThanhMauTuDong();
        CapNhatChuMau();

        if (Camera.main != null)
        {
            camTransform = Camera.main.transform;
        }

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            mucTieuPlayer = playerObj.transform;
            playerScript = playerObj.GetComponent<PlayerController>();
        }
    }

    void TaoThanhMauTuDong()
    {
        canvasMauObj = new GameObject("Canvas_HP_Auto");
        canvasMauObj.transform.SetParent(transform);
        canvasMauObj.transform.localPosition = new Vector3(0f, 2.2f, 0f);
        canvasMauObj.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);

        Canvas canvas = canvasMauObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        RectTransform canvasRect = canvasMauObj.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(140f, 25f);

        GameObject bgObj = new GameObject("NenMau");
        bgObj.transform.SetParent(canvasMauObj.transform, false);
        Image bgImg = bgObj.AddComponent<Image>();
        bgImg.color = new Color(0.1f, 0.1f, 0.1f, 0.8f);
        RectTransform bgRect = bgObj.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        GameObject sliderObj = new GameObject("Slider_Auto");
        sliderObj.transform.SetParent(canvasMauObj.transform, false);
        thanhMauUI = sliderObj.AddComponent<Slider>();
        thanhMauUI.interactable = false;
        thanhMauUI.transition = Selectable.Transition.None;
        RectTransform sliderRect = sliderObj.GetComponent<RectTransform>();
        sliderRect.anchorMin = Vector2.zero;
        sliderRect.anchorMax = Vector2.one;
        sliderRect.offsetMin = Vector2.zero;
        sliderRect.offsetMax = Vector2.zero;

        GameObject fillObj = new GameObject("Fill");
        fillObj.transform.SetParent(sliderObj.transform, false);
        Image fillImg = fillObj.AddComponent<Image>();
        fillImg.color = new Color(0.85f, 0.15f, 0.15f, 1f);
        RectTransform fillRect = fillObj.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        thanhMauUI.fillRect = fillRect;
        thanhMauUI.minValue = 0f;
        thanhMauUI.maxValue = mauToiDa;
        thanhMauUI.value = mauHienTai;

        GameObject textObj = new GameObject("Txt_MauAuto");
        textObj.transform.SetParent(canvasMauObj.transform, false);
        txtMauZombie = textObj.AddComponent<TextMeshProUGUI>();
        txtMauZombie.fontSize = 18f;
        txtMauZombie.fontStyle = FontStyles.Bold;
        txtMauZombie.color = Color.white;
        txtMauZombie.alignment = TextAlignmentOptions.Center;
        RectTransform textRect = textObj.GetComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;
    }

    void Update()
    {
        if (canvasMauObj != null && camTransform != null)
        {
            canvasMauObj.transform.LookAt(canvasMauObj.transform.position + camTransform.forward);
        }

        if (daChet || mucTieuPlayer == null) return;

        agent.SetDestination(mucTieuPlayer.position);

        float khoangCach = Vector3.Distance(transform.position, mucTieuPlayer.position);
        if (khoangCach <= 2f && Time.time >= thoiGianDanhTiepTheo)
        {
            thoiGianDanhTiepTheo = Time.time + thoiGianHoiChieuDanh;
            if (playerScript != null)
            {
                playerScript.NhanSatThuong(satThuongTanCong);
            }
        }
    }

    public void NhanSatThuong(float satThuong)
    {
        if (daChet) return;

        mauHienTai -= satThuong;
        if (thanhMauUI != null)
        {
            thanhMauUI.value = Mathf.Max(0, mauHienTai);
        }
        CapNhatChuMau();

        if (mauHienTai <= 0)
        {
            Chet();
        }
    }

    void CapNhatChuMau()
    {
        if (txtMauZombie != null)
        {
            txtMauZombie.text = Mathf.Max(0, Mathf.CeilToInt(mauHienTai)) + "/" + Mathf.CeilToInt(mauToiDa);
        }
    }

    void Chet()
    {
        daChet = true;
        agent.isStopped = true;
        GetComponent<Collider>().enabled = false;

        if (canvasMauObj != null)
        {
            canvasMauObj.SetActive(false);
        }

        if (anim != null) anim.SetTrigger("Chet");
        if (playerScript != null) playerScript.CongDiem(10);

        if (prefabNangLuongRoiRa != null && Random.value <= 0.5f)
        {
            Instantiate(prefabNangLuongRoiRa, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        }

        Destroy(gameObject, 2.5f);
    }
}