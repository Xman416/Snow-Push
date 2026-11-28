using System.Collections;
using UnityEngine;

public class SnowBlock : AboveTile
{
    private const float DarkeningPerDensity = 0.08f;

    [Range(1, 3)] public int snowDensity = 1;
    [SerializeField] private Grid grid;

    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private bool isMoving;

    public bool IsMoving => isMoving;

    private void Awake()
    {
        snowDensity = Mathf.Clamp(snowDensity, 1, 3);
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
            UpdateAppearance();
        }
        else
        {
            Debug.LogWarning("SnowBlock has no SpriteRenderer to show its density.", this);
        }

        if (grid == null)
        {
            grid = FindAnyObjectByType<Grid>();
        }

        if (grid == null)
        {
            Debug.LogError("SnowBlock requires a Grid in the scene.", this);
            enabled = false;
            return;
        }

        Vector3Int currentCell = grid.WorldToCell(transform.position);
        transform.position = grid.GetCellCenterWorld(currentCell);
    }

    public override void isPushed(char direction)
    {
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
                Debug.LogError($"Invalid snow block push direction '{direction}'. Use U, D, L, or R.", this);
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

    public bool CanMergeWith(SnowBlock other)
    {
        return other != null && other != this && snowDensity + other.snowDensity <= 3;
    }

    public bool MergeFrom(SnowBlock other)
    {
        if (!CanMergeWith(other))
        {
            return false;
        }

        snowDensity = Mathf.Min(3, snowDensity + other.snowDensity);
        UpdateAppearance();
        other.gameObject.SetActive(false);
        return true;
    }

    public void RestoreDensity(int density)
    {
        snowDensity = Mathf.Clamp(density, 1, 3);
        UpdateAppearance();
    }

    private void UpdateAppearance()
    {
        if (spriteRenderer == null)
        {
            return;
        }

        float shade = 1f - (Mathf.Clamp(snowDensity, 1, 3) - 1) * DarkeningPerDensity;
        Color color = originalColor;
        color.r *= shade;
        color.g *= shade;
        color.b *= shade;
        spriteRenderer.color = color;
    }

    public override bool pushable()
    {
        return true;
    }

    public override AboveTile.tileTypes tileType()
    {
        return tileTypes.Snow;
    }
}
