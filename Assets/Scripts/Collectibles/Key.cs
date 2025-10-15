using UnityEngine;

namespace Collectibles
{
    public class Key : Collectible
    {
        [SerializeField] private KeyConfig _keyConfig;
        protected override void Collect()
        {
            PlayerPoints playerPoints = FindObjectOfType<PlayerPoints>();
            playerPoints.addKey();
            Destroy(this.gameObject);
        }
    }
}