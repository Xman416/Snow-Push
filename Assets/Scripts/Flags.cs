using UnityEngine;
using UnityEngine.WSA;

public class Flags : AboveTile
{
    bool winState = false;
    [SerializeField] public int correctGift;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void isPushed(char direction)
    {
        if (winState) { 
            winState = false;
        }
    }
    public override bool pushable()
    {
        return true;
    }
    public override tileTypes tileType()
    {
        return tileTypes.Flag;
    }
}
