using UnityEngine;

public class FlagLogic : MonoBehaviour
{
    [SerializeField] private GiftColour flagColour;
    [SerializeField] private Grid grid;
    [SerializeField] private Sprite[] sprites;
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        UpdateSprite();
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
    private void UpdateSprite()
    {
        if (spriteRenderer == null || sprites == null || sprites.Length == 0)
            return;

        if ((int) flagColour >= 0 && (int) flagColour <= 4)
        {
            spriteRenderer.sprite = sprites[(int) flagColour];
        }
    }
}
