using System.Collections;
using UnityEngine;

public enum GiftColour
{
    Red,
    Blue,
    Green,
    Yellow
}

public class PresentsLogic : AboveTile
{
    [SerializeField] private GiftColour presentColour;
    [SerializeField] private Grid grid;
    [SerializeField] private Sprite[] sprites;
    private SpriteRenderer spriteRenderer;

    private bool isMoving;
    private bool oncorrectflag;

    public bool IsMoving => isMoving;
    public bool OnCorrectFlag => oncorrectflag;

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
            Debug.LogError("PresentsLogic requires a Grid in the scene.", this);
            enabled = false;
            return;
        }

        Vector3Int currentCell = grid.WorldToCell(transform.position);
        transform.position = grid.GetCellCenterWorld(currentCell);
    }

    public bool IsOnMatchingFlag(Grid grid)
    {
        if (grid == null)
        {
            oncorrectflag = false;
            return false;
        }

        Vector3Int presentCell = grid.WorldToCell(transform.position);
        FlagLogic[] flags = FindObjectsByType<FlagLogic>();
        foreach (FlagLogic flag in flags)
        {
            if (grid.WorldToCell(flag.transform.position) == presentCell &&
                flag.MatchesColour(presentColour))
            {
                oncorrectflag = true;
                return true;
            }
        }

        oncorrectflag = false;
        return false;
    }

    public override void isPushed(char direction)
    {
        oncorrectflag = false;

        if (isMoving)
        {
            return;
        }

        Vector3Int offset;
        switch (char.ToLowerInvariant(direction))
        {
            case 'u':
                offset = Vector3Int.up;
                break;
            case 'd':
                offset = Vector3Int.down;
                break;
            case 'l':
                offset = Vector3Int.left;
                break;
            case 'r':
                offset = Vector3Int.right;
                break;
            default:
                Debug.LogError($"Invalid present push direction '{direction}'. Use U, D, L, or R.", this);
                return;
        }

        PlayerMovement player = FindAnyObjectByType<PlayerMovement>();
        float moveDuration = player != null ? player.MoveDuration : 0.1f;
        StartCoroutine(Move(offset, moveDuration));
    }

    private IEnumerator Move(Vector3Int offset, float moveDuration)
    {
        isMoving = true;
        Vector3 startPosition = transform.position;
        Vector3Int destinationCell = grid.WorldToCell(startPosition) + offset;
        Vector3 endPosition = grid.GetCellCenterWorld(destinationCell);
        float elapsedTime = 0f;

        while (elapsedTime < moveDuration)
        {
            elapsedTime += Time.deltaTime;
            transform.position = Vector3.Lerp(startPosition, endPosition, elapsedTime / moveDuration);
            yield return null;
        }

        transform.position = endPosition;
        isMoving = false;
    }

    public override AboveTile.tileTypes tileType()
    {
        return tileTypes.Presents;
    }

    public void ChangePresentType(GiftColour colour)
    {
        this.presentColour = colour;
        UpdateSprite();
    }

    public override bool pushable()
    {
        return true;
    }
    private void UpdateSprite()
    {
        if (spriteRenderer == null || sprites == null || sprites.Length == 0)
            return;

        if ((int) presentColour >= 0 && (int) presentColour <= 4)
        {
            spriteRenderer.sprite = sprites[(int) presentColour];
        }
    }
}
