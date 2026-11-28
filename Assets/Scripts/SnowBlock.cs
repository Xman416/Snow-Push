using Unity.VisualScripting;
using UnityEngine;

public class SnowBlock: AboveTile
{
    public int snowDensity;
    AboveTile uNeighbor;
    AboveTile dNeighbor;
    AboveTile lNeighbor;
    AboveTile rNeighbor;
    public override void isPushed(char direction)
    {
        if (direction == 'u')
        {
            if (uNeighbor == null)
            {
                //mOVE
            }
            if (uNeighbor.tileType() == tileTypes.Snow)
            {
                SnowBlock uSnowNeighbor = uNeighbor as SnowBlock;
                if (uSnowNeighbor.snowDensity < 3)
                {
                    uSnowNeighbor.snowDensity = uSnowNeighbor.snowDensity + snowDensity;
                    gameObject.SetActive(false);
                    return;
                }
            }
            uNeighbor.isPushed('u');

        }
        if (direction == 'd')
        {
            if (dNeighbor == null)
            {
                //mOVE
            }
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
            dNeighbor.isPushed('d');

        }
        if (direction == 'l')
        {
            if (lNeighbor == null)
            {
                //mOVE
            }
            if (lNeighbor.tileType() == tileTypes.Snow)
            {
                SnowBlock lSnowNeighbor = lNeighbor as SnowBlock;
                if (lSnowNeighbor.snowDensity < 3)
                {
                    lSnowNeighbor.snowDensity = lSnowNeighbor.snowDensity + snowDensity;
                    gameObject.SetActive(false);
                    return;
                }
            }
            lNeighbor.isPushed('l');

        }
        if (direction == 'r')
        {
            if (rNeighbor == null)
            {
                //mOVE
            }
            if (rNeighbor.tileType() == tileTypes.Snow)
            {
                SnowBlock rSnowNeighbor = rNeighbor as SnowBlock;
                if (rSnowNeighbor.snowDensity < 3)
                {
                    rSnowNeighbor.snowDensity = rSnowNeighbor.snowDensity + snowDensity;
                    gameObject.SetActive(false);
                    return;
                }
            }
            rNeighbor.isPushed('r');

        }
    }

}
