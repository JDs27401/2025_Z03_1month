using System.Collections;
using System.Collections.Generic;
using Player;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HudController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Slider healthSlider;
    [SerializeField] private TMP_Text coins;
    [SerializeField] private TMP_Text points;
    [SerializeField] private TMP_Text potions;
    [SerializeField] private Image keyIcon;
    [SerializeField] private Image coinIcon;
    [SerializeField] private PlayerConfig playerConfig;
    // Start is called before the first frame update
    void Start()
    {
        UpdateHUD();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateHUD();
    }

    private void UpdateHUD()
    {
        if (ReferenceEquals(playerConfig, null)) return;
        
        healthSlider.value = playerConfig.health;
        coins.text = playerConfig.collectedCoins.ToString();
        points.text = "Pts: " + playerConfig.points.ToString();
        potions.text = playerConfig.healthPotionPossessed.ToString();
        
        keyIcon.enabled = playerConfig.possessesKey;
    }
}
