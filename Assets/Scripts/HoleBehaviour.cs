using UnityEngine;

public class HoleBehaviour : MonoBehaviour
{
    private const int RequiredSnowDensity = 3;

    public bool full = false;

    private SnowBlock filledSnowBlock;
    private bool holeWasActive;
    private bool snowBlockWasActive;

    public bool CanAcceptSnowBlock(SnowBlock snowBlock)
    {
        return !full && snowBlock != null && snowBlock.snowDensity == RequiredSnowDensity;
    }

    public bool FillWithSnow(SnowBlock snowBlock)
    {
        if (snowBlock == null)
        {
            Debug.LogError("Cannot fill a hole without a snow block.", this);
            return false;
        }

        if (!CanAcceptSnowBlock(snowBlock))
        {
            return false;
        }

        holeWasActive = gameObject.activeSelf;
        snowBlockWasActive = snowBlock.gameObject.activeSelf;
        filledSnowBlock = snowBlock;
        full = true;

        gameObject.SetActive(false);
        snowBlock.gameObject.SetActive(false);
        return true;
    }

    public void UndoFill()
    {
        if (!full)
        {
            return;
        }

        gameObject.SetActive(holeWasActive);
        if (filledSnowBlock != null)
        {
            filledSnowBlock.gameObject.SetActive(snowBlockWasActive);
        }

        full = false;
        filledSnowBlock = null;
    }
}
