namespace Challenge_Week_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int val = FindDistinctNumber([4, 1, 2, 1, 2]);
            Console.WriteLine($"The distnt number is: {val}");

            int number = FindMissingNumber([9, 6, 4, 2, 3, 5, 7, 0, 1]);
            Console.WriteLine($"The missing number is: {number}");
        }

        static int FindDistinctNumber(int[] myArray)
        {
            Dictionary<int, int> numMap = new();
            foreach (int num in myArray)
            {
                if (numMap.ContainsKey(num))
                {
                    numMap[num] += 1;
                }
                else
                {
                    numMap[num] = 1;
                }
            }

            foreach (var val in numMap)
            {
                if (val.Value == 1)
                {
                    return val.Key;
                }
            }

            return -1;
            
        }

        static int FindMissingNumber(int[] numArray)
        {
            // BF way T:O(nlogn)
            //Array.Sort(numArray);

            // for (int i = 0; i < numArray.Length; i++)
            // {
            //     if (i + 1 <= numArray.Length)
            //     {
            //         if (numArray[i + 1] - numArray[i] != 1)
            //         {
            //             return numArray[i + 1] - 1;
            //         }
            //     }
            // }
            // return -1;

            // More optimal solution T:O(n) S:O(1)
            int n = numArray.Length;
            int expectedSum = n * (n + 1) / 2;
            int actualSum = 0;
            foreach(int num in numArray)
            {
                actualSum += num;
            }
            return expectedSum - actualSum;
        }
    }
}
