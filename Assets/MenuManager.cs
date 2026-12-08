using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public static int mucDoKho = 1;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        HienThiBangTop3TrenMenu();
    }

    void HienThiBangTop3TrenMenu()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null) return;

        GameObject boxObj = new GameObject("Panel_Top3_Menu");
        boxObj.transform.SetParent(canvas.transform, false);
        Image bg = boxObj.AddComponent<Image>();
        bg.color = new Color(0.08f, 0.12f, 0.14f, 0.8f);

        RectTransform boxRect = boxObj.GetComponent<RectTransform>();
        boxRect.anchorMin = new Vector2(0f, 1f);
        boxRect.anchorMax = new Vector2(0f, 1f);
        boxRect.pivot = new Vector2(0f, 1f);
        boxRect.anchoredPosition = new Vector2(15f, -15f);
        boxRect.sizeDelta = new Vector2(175f, 88f);

        GameObject txtObj = new GameObject("Txt_Top3_Menu");
        txtObj.transform.SetParent(boxObj.transform, false);
        TextMeshProUGUI txt = txtObj.AddComponent<TextMeshProUGUI>();
        txt.fontSize = 12.5f;
        txt.fontStyle = FontStyles.Bold;
        txt.color = new Color(1f, 0.85f, 0.3f);
        txt.alignment = TextAlignmentOptions.MidlineLeft;
        txt.lineSpacing = 4f;

        RectTransform txtRect = txtObj.GetComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.offsetMin = new Vector2(10f, 6f);
        txtRect.offsetMax = new Vector2(-10f, -6f);

        int top1 = PlayerPrefs.GetInt("TopDiem_1", 0);
        int top2 = PlayerPrefs.GetInt("TopDiem_2", 0);
        int top3 = PlayerPrefs.GetInt("TopDiem_3", 0);

        txt.text = "TOP 3 ĐIỂM CAO\n" +
                   "1. " + top1 + " điểm\n" +
                   "2. " + top2 + " điểm\n" +
                   "3. " + top3 + " điểm";
    }

    public void ChonMucDoDe()
    {
        mucDoKho = 1;
        SceneManager.LoadScene("Scene_Game");
    }

    public void ChonMucDoKho()
    {
        mucDoKho = 2;
        SceneManager.LoadScene("Scene_Game");
    }
}