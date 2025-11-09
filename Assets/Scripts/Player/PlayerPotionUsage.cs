using System;
using UnityEngine;

namespace Player
{
    public class PlayerPotionUsage : MonoBehaviour
    {
        [SerializeField] private PlayerConfig playerConfig;
        private float healthPotionCooldown = 5f;
        private float nextUsage;


        private void Update()
        {
            if (playerConfig.healthPotionPossessed >= 1)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1) && Time.time >= nextUsage && playerConfig.health < 500)
                {
                    nextUsage = Time.time + healthPotionCooldown;
                    playerConfig.health += 250;
                    playerConfig.healthPotionPossessed -= 1;
                }
            }
        }
    }
}