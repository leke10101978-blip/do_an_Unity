using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    [Header("Di chuyển & Góc nhìn")]
    public float tocDoDiChuyen = 6f;
    public float tocDoChayNhanh = 10f;
    public float doNhayChuot = 2f;
    public Transform cameraNguoiChoi;

    [Header("Chiến đấu & Súng")]
    public float satThuongSung = 10f;
    public float tamBan = 50f;
    public float tocDoBan = 0.15f;
    public ParticleSystem hieuUngBan;
    public AudioSource nguonAmThanhSung;
    public AudioClip tiengSungBan;

    [Header("Chỉ số Sinh tồn")]
    public float mauToiDa = 100f;
    public float nangLuongToiDa = 100f;
    private float mauHienTai;
    private float nangLuongHienTai;
    private int diemSo = 0;

    [Header("Giao diện UI")]
    public Slider sliderHP;
    public Slider sliderNangLuong;
    public TextMeshProUGUI txtDiem;
    public GameObject panelGameOver;
    public TextMeshProUGUI txtTongDiem;

    private TextMeshProUGUI txtHPAuto;
    private TextMeshProUGUI txtNangLuongAuto;
    private GameObject panelTamDungAuto;
    private TextMeshProUGUI txtTop3GameOver;
    private ParticleSystem hieuUngToeLuaAuto;
    private Light denChopSungAuto;
    private Material vatLieuHatAuto;

    private CharacterController controller;
    private float gocXoayDoc = 0f;
    private float thoiGianBanTiepTheo = 0f;
    private bool daChet = false;
    private bool dangTamDung = false;
    private Vector3 vanTocRoi;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        satThuongSung = 10f;
        mauToiDa = 100f;
        nangLuongToiDa = 100f;
        mauHienTai = mauToiDa;
        nangLuongHienTai = nangLuongToiDa;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;
        dangTamDung = false;

        if (panelGameOver != null) panelGameOver.SetActive(false);

        TaoSoBenCanhThanhMau();
        TaoGiaoDienTamDungVaTop3();
        TaoHieuUngToeLuaSung();
        CapNhatUI();
    }

    void TaoHieuUngToeLuaSung()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
        if (shader == null) shader = Shader.Find("Sprites/Default");

        vatLieuHatAuto = new Material(shader);
        vatLieuHatAuto.color = Color.white;

        if (cameraNguoiChoi == null) return;

        GameObject luaObj = new GameObject("HieuUngToeLua_Auto");
        luaObj.transform.SetParent(cameraNguoiChoi, false);
        luaObj.transform.localPosition = new Vector3(0.18f, -0.14f, 0.65f);

        hieuUngToeLuaAuto = luaObj.AddComponent<ParticleSystem>();
        var main = hieuUngToeLuaAuto.main;
        main.duration = 0.08f;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = 0.06f;
        main.startSpeed = new ParticleSystem.MinMaxCurve(4f, 9f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.05f, 0.14f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(1f, 0.9f, 0.3f), new Color(1f, 0.45f, 0.05f));
        main.maxParticles = 30;

        var emission = hieuUngToeLuaAuto.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 14) });

        var shape = hieuUngToeLuaAuto.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 22f;
        shape.radius = 0.02f;

        var renderer = luaObj.GetComponent<ParticleSystemRenderer>();
        renderer.material = vatLieuHatAuto;

        denChopSungAuto = luaObj.AddComponent<Light>();
        denChopSungAuto.type = LightType.Point;
        denChopSungAuto.color = new Color(1f, 0.65f, 0.2f);
        denChopSungAuto.intensity = 3f;
        denChopSungAuto.range = 4f;
        denChopSungAuto.enabled = false;
    }

    void TaoHieuUngMauXanhZombie(Vector3 viTriTrung, Vector3 huongBatRa)
    {
        GameObject mauObj = new GameObject("HieuUngMauXanh_Auto");
        mauObj.transform.position = viTriTrung;
        mauObj.transform.rotation = Quaternion.LookRotation(huongBatRa);

        ParticleSystem ps = mauObj.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.duration = 0.25f;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.25f, 0.45f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(2.5f, 6f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.14f);
        main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.15f, 0.95f, 0.25f), new Color(0.05f, 0.55f, 0.12f));
        main.gravityModifier = 1.2f;
        main.maxParticles = 40;

        var emission = ps.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, 22) });

        var shape = ps.shape;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 35f;
        shape.radius = 0.05f;

        var renderer = mauObj.GetComponent<ParticleSystemRenderer>();
        renderer.material = vatLieuHatAuto;

        ps.Play();
        Destroy(mauObj, 0.8f);
    }

    void TatDenChopSung()
    {
        if (denChopSungAuto != null) denChopSungAuto.enabled = false;
    }

    void TaoSoBenCanhThanhMau()
    {
        if (sliderHP != null)
        {
            GameObject hpTextObj = new GameObject("Txt_HP_Auto");
            hpTextObj.transform.SetParent(sliderHP.transform, false);
            txtHPAuto = hpTextObj.AddComponent<TextMeshProUGUI>();
            txtHPAuto.fontSize = 18f;
            txtHPAuto.fontStyle = FontStyles.Bold;
            txtHPAuto.color = Color.white;
            txtHPAuto.alignment = TextAlignmentOptions.MidlineLeft;
            txtHPAuto.textWrappingMode = TextWrappingModes.NoWrap;

            RectTransform rectHP = hpTextObj.GetComponent<RectTransform>();
            rectHP.anchorMin = new Vector2(1f, 0.5f);
            rectHP.anchorMax = new Vector2(1f, 0.5f);
            rectHP.pivot = new Vector2(0f, 0.5f);
            rectHP.anchoredPosition = new Vector2(12f, 0f);
            rectHP.sizeDelta = new Vector2(120f, 30f);
        }

        if (sliderNangLuong != null)
        {
            GameObject nlTextObj = new GameObject("Txt_NangLuong_Auto");
            nlTextObj.transform.SetParent(sliderNangLuong.transform, false);
            txtNangLuongAuto = nlTextObj.AddComponent<TextMeshProUGUI>();
            txtNangLuongAuto.fontSize = 18f;
            txtNangLuongAuto.fontStyle = FontStyles.Bold;
            txtNangLuongAuto.color = Color.white;
            txtNangLuongAuto.alignment = TextAlignmentOptions.MidlineLeft;
            txtNangLuongAuto.textWrappingMode = TextWrappingModes.NoWrap;

            RectTransform rectNL = nlTextObj.GetComponent<RectTransform>();
            rectNL.anchorMin = new Vector2(1f, 0.5f);
            rectNL.anchorMax = new Vector2(1f, 0.5f);
            rectNL.pivot = new Vector2(0f, 0.5f);
            rectNL.anchoredPosition = new Vector2(12f, 0f);
            rectNL.sizeDelta = new Vector2(120f, 30f);
        }
    }

    void TaoGiaoDienTamDungVaTop3()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject btnPauseObj = new GameObject("Btn_TamDung_Auto");
        btnPauseObj.transform.SetParent(canvas.transform, false);
        Image btnImg = btnPauseObj.AddComponent<Image>();
        btnImg.color = new Color(0.1f, 0.1f, 0.1f, 0.75f);
        Button btnPause = btnPauseObj.AddComponent<Button>();
        btnPause.onClick.AddListener(BatTatTamDung);

        RectTransform btnRect = btnPauseObj.GetComponent<RectTransform>();
        btnRect.anchorMin = new Vector2(0.5f, 1f);
        btnRect.anchorMax = new Vector2(0.5f, 1f);
        btnRect.pivot = new Vector2(0.5f, 1f);
        btnRect.anchoredPosition = new Vector2(0f, -15f);
        btnRect.sizeDelta = new Vector2(115f, 36f);

        GameObject txtBtnObj = new GameObject("Txt_BtnPause");
        txtBtnObj.transform.SetParent(btnPauseObj.transform, false);
        TextMeshProUGUI txtBtn = txtBtnObj.AddComponent<TextMeshProUGUI>();
        txtBtn.text = "|| TẠM DỪNG";
        txtBtn.fontSize = 14f;
        txtBtn.fontStyle = FontStyles.Bold;
        txtBtn.color = Color.white;
        txtBtn.alignment = TextAlignmentOptions.Center;
        RectTransform txtBtnRect = txtBtnObj.GetComponent<RectTransform>();
        txtBtnRect.anchorMin = Vector2.zero;
        txtBtnRect.anchorMax = Vector2.one;
        txtBtnRect.offsetMin = Vector2.zero;
        txtBtnRect.offsetMax = Vector2.zero;

        panelTamDungAuto = new GameObject("Panel_TamDung_Auto");
        panelTamDungAuto.transform.SetParent(canvas.transform, false);
        Image panelImg = panelTamDungAuto.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.8f);
        RectTransform panelRect = panelTamDungAuto.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        GameObject titleObj = new GameObject("Txt_TitlePause");
        titleObj.transform.SetParent(panelTamDungAuto.transform, false);
        TextMeshProUGUI titleTxt = titleObj.AddComponent<TextMeshProUGUI>();
        titleTxt.text = "TẠM DỪNG";
        titleTxt.fontSize = 42f;
        titleTxt.fontStyle = FontStyles.Bold;
        titleTxt.color = new Color(1f, 0.85f, 0.3f);
        titleTxt.alignment = TextAlignmentOptions.Center;
        RectTransform titleRect = titleObj.GetComponent<RectTransform>();
        titleRect.anchoredPosition = new Vector2(0f, 100f);
        titleRect.sizeDelta = new Vector2(400f, 60f);

        TaoNutTrongPanel(panelTamDungAuto.transform, "TIẾP TỤC", new Vector2(0f, 20f), new Color(0.15f, 0.5f, 0.3f), BatTatTamDung);
        TaoNutTrongPanel(panelTamDungAuto.transform, "CHƠI LẠI", new Vector2(0f, -45f), new Color(0.2f, 0.4f, 0.65f), NutChoiLai);
        TaoNutTrongPanel(panelTamDungAuto.transform, "VỀ MENU", new Vector2(0f, -110f), new Color(0.6f, 0.2f, 0.2f), NutVeMenu);

        panelTamDungAuto.SetActive(false);

        if (panelGameOver != null)
        {
            GameObject top3Obj = new GameObject("Txt_Top3_GameOver");
            top3Obj.transform.SetParent(panelGameOver.transform, false);
            txtTop3GameOver = top3Obj.AddComponent<TextMeshProUGUI>();
            txtTop3GameOver.fontSize = 20f;
            txtTop3GameOver.fontStyle = FontStyles.Bold;
            txtTop3GameOver.color = new Color(1f, 0.85f, 0.3f);
            txtTop3GameOver.alignment = TextAlignmentOptions.Center;
            RectTransform top3Rect = top3Obj.GetComponent<RectTransform>();
            top3Rect.anchoredPosition = new Vector2(0f, -135f);
            top3Rect.sizeDelta = new Vector2(420f, 120f);
        }
    }

    void TaoNutTrongPanel(Transform parent, string nhan, Vector2 viTri, Color mauNen, UnityEngine.Events.UnityAction suKien)
    {
        GameObject btnObj = new GameObject("Btn_" + nhan);
        btnObj.transform.SetParent(parent, false);
        Image img = btnObj.AddComponent<Image>();
        img.color = mauNen;
        Button btn = btnObj.AddComponent<Button>();
        btn.onClick.AddListener(suKien);

        RectTransform rect = btnObj.GetComponent<RectTransform>();
        rect.anchoredPosition = viTri;
        rect.sizeDelta = new Vector2(220f, 48f);

        GameObject txtObj = new GameObject("Text");
        txtObj.transform.SetParent(btnObj.transform, false);
        TextMeshProUGUI txt = txtObj.AddComponent<TextMeshProUGUI>();
        txt.text = nhan;
        txt.fontSize = 20f;
        txt.fontStyle = FontStyles.Bold;
        txt.color = Color.white;
        txt.alignment = TextAlignmentOptions.Center;
        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = Vector2.zero;
        txtRect.offsetMax = Vector2.zero;
    }

    public void BatTatTamDung()
    {
        if (daChet) return;

        dangTamDung = !dangTamDung;
        if (dangTamDung)
        {
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (panelTamDungAuto != null) panelTamDungAuto.SetActive(true);
        }
        else
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            if (panelTamDungAuto != null) panelTamDungAuto.SetActive(false);
        }
    }

    void Update()
    {
        if (daChet) return;

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            BatTatTamDung();
        }

        if (dangTamDung) return;

        XuLyGocNhin();
        XuLyDiChuyen();
        XuLyBanSung();
    }

    void XuLyGocNhin()
    {
        float mouseX = Input.GetAxis("Mouse X") * doNhayChuot;
        float mouseY = Input.GetAxis("Mouse Y") * doNhayChuot;

        gocXoayDoc -= mouseY;
        gocXoayDoc = Mathf.Clamp(gocXoayDoc, -80f, 80f);

        cameraNguoiChoi.localRotation = Quaternion.Euler(gocXoayDoc, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }

    void XuLyDiChuyen()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        bool dangChayNhanh = Input.GetKey(KeyCode.LeftShift) && nangLuongHienTai > 5f && (x != 0 || z != 0);
        float tocDo = dangChayNhanh ? tocDoChayNhanh : tocDoDiChuyen;

        if (dangChayNhanh)
        {
            nangLuongHienTai -= 20f * Time.deltaTime;
        }
        else if (nangLuongHienTai < nangLuongToiDa)
        {
            nangLuongHienTai += 8f * Time.deltaTime;
        }

        Vector3 huongDi = transform.right * x + transform.forward * z;
        controller.Move(huongDi * tocDo * Time.deltaTime);

        if (controller.isGrounded && vanTocRoi.y < 0)
        {
            vanTocRoi.y = -2f;
        }
        vanTocRoi.y += -9.81f * Time.deltaTime;
        controller.Move(vanTocRoi * Time.deltaTime);

        CapNhatUI();
    }

    void XuLyBanSung()
    {
        if (Input.GetButton("Fire1") && Time.time >= thoiGianBanTiepTheo)
        {
            thoiGianBanTiepTheo = Time.time + tocDoBan;

            if (hieuUngBan != null) hieuUngBan.Play();
            if (hieuUngToeLuaAuto != null) hieuUngToeLuaAuto.Play();
            if (denChopSungAuto != null)
            {
                denChopSungAuto.enabled = true;
                CancelInvoke(nameof(TatDenChopSung));
                Invoke(nameof(TatDenChopSung), 0.05f);
            }

            if (nguonAmThanhSung != null && tiengSungBan != null)
            {
                nguonAmThanhSung.PlayOneShot(tiengSungBan);
            }

            RaycastHit hit;
            if (Physics.Raycast(cameraNguoiChoi.position, cameraNguoiChoi.forward, out hit, tamBan))
            {
                ZombieAI zombie = hit.transform.GetComponentInParent<ZombieAI>();
                if (zombie != null)
                {
                    zombie.NhanSatThuong(satThuongSung);
                    TaoHieuUngMauXanhZombie(hit.point, hit.normal);
                }
            }
        }
    }

    public void NhanSatThuong(float satThuong)
    {
        if (daChet) return;

        mauHienTai -= satThuong;
        if (mauHienTai <= 0)
        {
            mauHienTai = 0;
            XuLyThuaCuoc();
        }
        CapNhatUI();
    }

    public void CongDiem(int diem)
    {
        diemSo += diem;
        CapNhatUI();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("NangLuong"))
        {
            nangLuongHienTai = Mathf.Min(nangLuongToiDa, nangLuongHienTai + 30f);
            mauHienTai = Mathf.Min(mauToiDa, mauHienTai + 5f);
            CongDiem(5);
            Destroy(other.gameObject);
        }
    }

    void CapNhatUI()
    {
        if (sliderHP != null) sliderHP.value = mauHienTai / mauToiDa;
        if (txtHPAuto != null) txtHPAuto.text = Mathf.CeilToInt(mauHienTai) + " / " + Mathf.CeilToInt(mauToiDa);

        if (sliderNangLuong != null) sliderNangLuong.value = nangLuongHienTai / nangLuongToiDa;
        if (txtNangLuongAuto != null) txtNangLuongAuto.text = Mathf.CeilToInt(nangLuongHienTai) + " / " + Mathf.CeilToInt(nangLuongToiDa);

        if (txtDiem != null) txtDiem.text = "Diem: " + diemSo;
    }

    void LuuVaSapXepTop3(int diemMoi)
    {
        List<int> danhSachDiem = new List<int>
        {
            PlayerPrefs.GetInt("TopDiem_1", 0),
            PlayerPrefs.GetInt("TopDiem_2", 0),
            PlayerPrefs.GetInt("TopDiem_3", 0),
            diemMoi
        };

        danhSachDiem.Sort((a, b) => b.CompareTo(a));

        PlayerPrefs.SetInt("TopDiem_1", danhSachDiem[0]);
        PlayerPrefs.SetInt("TopDiem_2", danhSachDiem[1]);
        PlayerPrefs.SetInt("TopDiem_3", danhSachDiem[2]);
        PlayerPrefs.Save();
    }

    void XuLyThuaCuoc()
    {
        daChet = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;

        LuuVaSapXepTop3(diemSo);

        if (panelGameOver != null) panelGameOver.SetActive(true);
        if (txtTongDiem != null) txtTongDiem.text = "Tong Diem: " + diemSo;

        if (txtTop3GameOver != null)
        {
            txtTop3GameOver.text = "LỊCH SỬ ĐIỂM CAO NHẤT\n" +
                                  "Top 1: " + PlayerPrefs.GetInt("TopDiem_1", 0) + " điểm\n" +
                                  "Top 2: " + PlayerPrefs.GetInt("TopDiem_2", 0) + " điểm\n" +
                                  "Top 3: " + PlayerPrefs.GetInt("TopDiem_3", 0) + " điểm";
        }
    }

    public void NutChoiLai()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void NutVeMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Scene_Menu");
    }
}