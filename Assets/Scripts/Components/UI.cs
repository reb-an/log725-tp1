using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public List<TextMeshProUGUI> bulletCountsTexts;

    public GameObject gameWonBanner;

    [SerializeField]
    public Sprite soundOnSprite;

    [SerializeField]
    public Sprite soundOffSprite;

    [SerializeField]
    public Image buttonIcon;
}
