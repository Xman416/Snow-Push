using Unity.VisualScripting;
using UnityEngine;

public class SnowBlock: AboveTile
{
<<<<<<< Updated upstream
    public int snowDensity;
=======
    int snowDensity;
    AboveTile uNeighbor;
    AboveTile dNeighbor;
    AboveTile lNeighbor;
    AboveTile rNeighbor;
    public override void isPushed(char direction)
    {
       if(direction == 'u')
        {
            if (uNeighbor.tileType() == tileTypes.Snow)
            {
                SnowBlock uSnowNeighbor = uNeighbor as SnowBlock;
                uSnowNeighbor.snowDensity = uSnowNeighbor.snowDensity + snowDensity;
                gameObject.SetActive(false);
            }
            uNeighbor.isPushed('u');

        }
        if (direction == 'd')
        {
            if (dNeighbor.tileType() == tileTypes.Snow)
            {
                SnowBlock dSnowNeighbor = dNeighbor as SnowBlock;
                if (dSnowNeighbor.snowDensity < 3)
                {
                    dSnowNeighbor.snowDensity = dSnowNeighbor.snowDensity + snowDensity;
                    gameObject.SetActive(false);
                    return;
                }
            }
            dNeighbor.isPushed('u');

        }
    }
>>>>>>> Stashed changes
    

}
