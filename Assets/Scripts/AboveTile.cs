using System;
using UnityEngine;

public abstract class AboveTile : MonoBehaviour
{
<<<<<<< Updated upstream
    public abstract void isPushed();
    public abstract Enum tileType();
=======
    public abstract void isPushed(char direction);
    public abstract AboveTile.tileTypes tileType();
>>>>>>> Stashed changes
    public abstract bool pushable();
    public abstract bool adjacent();

    public enum tileTypes
    {
        Snow,
        Player,
        Presents,
        Flag,
        Hole,
    }
}
