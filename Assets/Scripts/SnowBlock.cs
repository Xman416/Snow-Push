using Unity.VisualScripting;
using UnityEngine;

public class SnowBlock: AboveTile
{
    public int snowDensity;
    [SerializeField] private Grid grid;

    AboveTile uNeighbor;
    AboveTile dNeighbor;
    AboveTile lNeighbor;
    AboveTile rNeighbor;

    private void Awake()
    {
        if (grid == null)
        {
            grid = FindAnyObjectByType<Grid>();
        }

        if (grid == null)
        {
            Debug.LogError("SnowBlock requires a Grid in the scene.", this);
            return;
        }

        Vector3Int currentCell = grid.WorldToCell(transform.position);
        transform.position = grid.GetCellCenterWorld(currentCell);
    }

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

    public override bool pushable()
    {
        return true;
    }

    public override AboveTile.tileTypes tileType()
    {
        return tileTypes.Snow;
    }

    public bool adjacent()
    {
        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        Grid grid = FindAnyObjectByType<Grid>();
        if (player == null || grid == null)
        {
            return false;
        }

        Vector3Int playerCell = grid.WorldToCell(player.transform.position);
        Vector3Int snowCell = grid.WorldToCell(transform.position);
        Vector3Int difference = playerCell - snowCell;
        return Mathf.Abs(difference.x) + Mathf.Abs(difference.y) == 1 && difference.z == 0;
    }
}
