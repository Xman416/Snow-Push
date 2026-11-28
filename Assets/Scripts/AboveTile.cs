using System;
using UnityEngine;

public abstract class AboveTile : MonoBehaviour
{
    public abstract void isPushed(char direction);
    public abstract AboveTile.tileTypes tileType();
    public abstract bool pushable();

    public enum tileTypes
    {
        Snow,
        Player,
        Presents,
        Flag,
        Hole,
    }
}
