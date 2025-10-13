using UnityEngine;

namespace Collectibles
{
    public class Coin : Collectible
    {
        [SerializeField] private CoinConfig _coinConfig;
        protected override void Collect()
        {
            PlayerPoints playerPoints = FindObjectOfType<PlayerPoints>();
            playerPoints.addPoints(_coinConfig.pointsAmount);
            playerPoints.addCollectedCoin();
            Destroy(this.gameObject);
        }
    }
}