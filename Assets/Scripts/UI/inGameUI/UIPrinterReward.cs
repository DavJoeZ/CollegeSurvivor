//using UnityEngine.UI;
//using System.Collections;
//using TMPro;
//using UnityEngine;

//public class UIPrinterReward : MonoBehaviour
//{
//    public Image itemIcon;
//    public TextMeshProUGUI itemNameText;
//    public TextMeshProUGUI itemDescriptionText;
//    public Button continueButton;
//    public GameObject panel;

//    private void Awake()
//    {
//        continueButton.onClick.AddListener(Close);
//    }

//    public void ShowReward(Sprite icon, string itemName, string itemDesc, float autoCloseDelay = 0f)
//    {
//        itemIcon.sprite = icon;
//        itemNameText.text = itemName;
//        itemDescriptionText.text = itemDesc;
//        gameObject.SetActive(true);
//        panel.transform.localScale = Vector3.zero;
//        StartCoroutine(ScaleIn());

//        if (autoCloseDelay > 0f)
//            StartCoroutine(AutoClose(autoCloseDelay));
//    }

//    IEnumerator ScaleIn()
//    {
//        float t = 0f;
//        while (t < 1f)
//        {
//            t += Time.deltaTime * 4f;
//            panel.transform.localScale = Vector3.Lerp(Vector3.zero, Vector3.one, t);
//            yield return null;
//        }
//    }

//    IEnumerator AutoClose(float delay)
//    {
//        yield return new WaitForSeconds(delay);
//        Close();
//    }

//    public void Close()
//    {
//        gameObject.SetActive(false);
//        GameManager.instance.RewardGetOut();
//    }
//}
