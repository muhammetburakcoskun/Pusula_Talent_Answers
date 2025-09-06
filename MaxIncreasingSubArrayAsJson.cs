using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Pusula_Talent_Answers
{
    public class Class1
    {
        public static string MaxIncreasingSubarrayAsJson(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
            {
                return "[]";
            }

            var result = FindMaxIncreasingSubarray(numbers);
            return ToJsonArray(result);
        }

        public static List<int> FindMaxIncreasingSubarray(List<int> numbers)
        {
            if (numbers == null || numbers.Count == 0)
                return new List<int>();

            List<int> maxSubarray = new List<int>();
            int maxSum = int.MinValue;

            for (int i = 0; i < numbers.Count; i++)
            {
                var currentResult = GetIncreasingSubarrayFromIndex(numbers, i);
                
                if (currentResult.Sum > maxSum)
                {
                    maxSum = currentResult.Sum;
                    maxSubarray = currentResult.Subarray;
                }
            }

            return maxSubarray;
        }

        private static (List<int> Subarray, int Sum) GetIncreasingSubarrayFromIndex(List<int> numbers, int startIndex)
        {
            List<int> currentSubarray = new List<int> { numbers[startIndex] };
            int currentSum = numbers[startIndex];

            for (int j = startIndex + 1; j < numbers.Count; j++)
            {
                if (numbers[j] > numbers[j - 1])
                {
                    currentSubarray.Add(numbers[j]);
                    currentSum += numbers[j];
                }
                else
                {
                    break;
                }
            }

            return (currentSubarray, currentSum);
        }

        private static string ToJsonArray(List<int> list)
        {
            if (list == null || list.Count == 0)
                return "[]";

            StringBuilder sb = new StringBuilder();
            sb.Append("[");

            for (int i = 0; i < list.Count; i++)
            {
                if (i > 0)
                    sb.Append(",");
                sb.Append(list[i]);
            }

            sb.Append("]");
            return sb.ToString();
        }
    }
}
