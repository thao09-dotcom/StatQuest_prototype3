using UnityEngine;

public class DiceRoller : MonoBehaviour
{
    public int RollDice()
    {
        return Random.Range(1, 7);
    }

    public int[] RollMultiple(int count)
    {
        int[] results = new int[count];
        for (int i = 0; i < count; i++)
            results[i] = RollDice();

        return results;
    }

    public int RandomRange(int min, int max)
    {
        return Random.Range(min, max + 1);
    }
}