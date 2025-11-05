using Player;
using UnityEngine;

namespace Collectibles
{
    public class HealthPotion : Collectible
    {
        [SerializeField] private HealthPotionConfig _healthPotionConfig;
        [SerializeField] private PlayerConfig _playerConfig;
        protected override void Collect()
        {
            _playerConfig.healthPotionPossessed++;
            Destroy(this.gameObject.transform.parent.gameObject);
        }
    }
}