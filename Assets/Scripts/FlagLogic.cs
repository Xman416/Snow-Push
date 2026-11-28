using UnityEngine;

public class FlagLogic : MonoBehaviour
{
    [SerializeField] private GiftColour flagColour;
    [SerializeField] private Grid grid;

    private void Awake()
    {
        if (grid == null)
        {
            grid = FindAnyObjectByType<Grid>();
        }

        if (grid == null)
        {
            Debug.LogError("FlagLogic requires a Grid in the scene.", this);
            return;
        }

        Vector3Int currentCell = grid.WorldToCell(transform.position);
        transform.position = grid.GetCellCenterWorld(currentCell);
    }

    public bool MatchesColour(GiftColour presentColour)
    {
        return flagColour == presentColour;
    }
}
