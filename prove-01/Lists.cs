using System.Collections.Generic;

namespace prove_01;

public class Lists
{
    /// <summary>
    /// This function will produce a list of size 'length' starting with 'number' followed by multiples of 'number'.  
    /// For example, MultiplesOf(7, 5) will result in: {7, 14, 21, 28, 35}.  
    /// Assume that length is a positive integer greater than 0.
    /// </summary>
    /// <returns>array of doubles that are the multiples of the supplied number</returns>
    public static double[] MultiplesOf(double number, int length)
    {
        double[] result = new double[length];

        for (int i = 0; i < length; i++)
        {
            result[i] = number * (i + 1);
        }

        return result;
    }

    /// <summary>
    /// Rotate the 'data' to the right by the 'amount'.  
    /// For example, if the data is {1, 2, 3, 4, 5, 6, 7, 8, 9} and amount is 3,  
    /// the list becomes {7, 8, 9, 1, 2, 3, 4, 5, 6}.  
    /// The value of amount will be in the range of 1 and data.Count.
    /// Because a list is dynamic, this function will modify the existing list.
    /// </summary>
    public static void RotateListRight(List<int> data, int amount)
    {
        int n = data.Count;
        int splitIndex = n - amount;

        List<int> firstPart = data.GetRange(0, splitIndex);
        List<int> lastPart = data.GetRange(splitIndex, amount);

        data.Clear();
        data.AddRange(lastPart);
        data.AddRange(firstPart);
    }
}
