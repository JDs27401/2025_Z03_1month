using UnityEngine;

namespace Collectibles
{
    public class Diamond : Collectible
    {
        [SerializeField] private DiamondConfig _diamondConfig;
        protected override void Collect()
        {
            PlayerPoints playerPoints = FindObjectOfType<PlayerPoints>();
            playerPoints.addPoints(_diamondConfig.pointsAmount);
            Destroy(this.gameObject.transform.parent.gameObject);
        }
        
    }
}