using Player;
using UnityEngine;

namespace Collectibles
{
    public class Sword : Collectible
    {
        [SerializeField] private PlayerConfig _playerConfig;

        protected override void Collect()
        {
            _playerConfig.hasSword = true;
            PlayerSword playerSword = FindObjectOfType<PlayerSword>();
            playerSword.EquipSword();
            Destroy(this.gameObject);
        }
    }
}