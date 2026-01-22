using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerBoxUI : MonoBehaviour
{
    public Canvas playerBoxUI;
    public Image circleImage;
    private RectTransform playerBoxTransform;
    private TextMeshProUGUI text;
    private Transform sprintBarTransform;
    private RectTransform sprintBar;
  
    // Start is called before the first frame update
    void Start()
    {
        Transform canvasTransform = playerBoxUI.transform;
        sprintBarTransform = canvasTransform.GetChild(canvasTransform.childCount - 1);
        sprintBar = sprintBarTransform.GetComponent<RectTransform>();
        text = playerBoxUI.transform.GetChild(0).GetChild(0).GetComponent<TextMeshProUGUI>();
        playerBoxTransform = playerBoxUI.GetComponent<RectTransform>();
    }

    public void SetText(string message, string color = "#FFFFFF")
    {
        Color textColor;
        if (UnityEngine.ColorUtility.TryParseHtmlString(color, out textColor)) {
            text.text = message;
            text.color = textColor;
        }
        
    }

    public void setBoxColor(string boxColor, string barColor, float boxOpacity)
    {
        Transform textBox = playerBoxUI.transform.GetChild(0);
        Image boxImage = textBox.GetComponent<Image>();
        Transform canvasTransform = playerBoxUI.transform;
        Image sprintBar = canvasTransform.GetChild(canvasTransform.childCount - 1).gameObject.GetComponent<Image>();
        Color box;

        if(UnityEngine.ColorUtility.TryParseHtmlString(boxColor, out box))
        {
            box.a = boxOpacity;
            boxImage.color = box;
            
        }
        Color bar;
        if(UnityEngine.ColorUtility.TryParseHtmlString(barColor, out bar))
        {
            sprintBar.color = bar;
            circleImage.color = bar;
        }

    }

    public bool PlayerIsHoldingToy()
    {
        return text.text.StartsWith("Holding");
    }

    public void OcillateSprintBar()
    {
        float alpha = Mathf.Lerp(0.6f, 1f, (Mathf.Sin(Time.time * 7.5f) + 1) / 2);
        Image sprintBarImage = sprintBarTransform.GetComponent<Image>();
        sprintBarImage.color = new Color(sprintBarImage.color.r, sprintBarImage.color.g, sprintBarImage.color.b, alpha);
    }

    public void ResetSprintBarOpacity()
    {
        Image sprintBarImage = sprintBarTransform.GetComponent<Image>();
        sprintBarImage.color = new Color(sprintBarImage.color.r, sprintBarImage.color.g, sprintBarImage.color.b, 1f);
    }


   
    public void SetSprintBar(float percent)
    {
        if (playerBoxTransform == null) return;
        float boxWidth = playerBoxTransform.rect.width;
        Vector2 sizeDelta = sprintBar.sizeDelta;
        percent = Mathf.Clamp(percent, 0, 1f);
        sizeDelta.x = boxWidth * percent;
        sprintBar.sizeDelta = sizeDelta;

    }

}
