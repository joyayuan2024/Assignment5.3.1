// You have a long flowerbed in which some of the plots are planted, and some are not. However, flowers cannot be planted in adjacent plots.
//Given an integer array flowerbed containing 0's and 1's, where 0 means empty and 1 means not empty, and an integer n,
//return true if n new flowers can be planted in the flowerbed without violating the no-adjacent-flowers rule and false otherwise.

//Example 1:

//Input: flowerbed = [1, 0, 0, 0, 1], n = 1

//Output: true
using System;

class Flowerbed
{
    public static bool CanPlaceFlowers(int[] flowerbed, int n)
    {
        int count = 0;
        for (int i = 0; i < flowerbed.Length; i++)
        {
            //check left and right neighbors
            if (flowerbed[i] == 0 &&
                (i == 0 || flowerbed[i - 1] == 0) &&
                (i == flowerbed.Length - 1 || flowerbed[i + 1] == 0))
            {
                flowerbed[i] = 1; // Plant a flower
                count++;
                if (count >= n)
                {
                    return true;
                }
            }
        }
        return count >= n;
    }
    static void Main(string[] args)
    {
        Console.WriteLine("Enter flowerbed (0s and 1s) separated by spaces:");
        string[] input = Console.ReadLine().Split(' ');
        int[] flowerbed = Array.ConvertAll(input, int.Parse);

        Console.WriteLine("Enter number of flowers to plant:");
        int n = Convert.ToInt32(Console.ReadLine());

        bool result = CanPlaceFlowers(flowerbed, n);
        Console.WriteLine("Can plant? " + result);
    }
}
