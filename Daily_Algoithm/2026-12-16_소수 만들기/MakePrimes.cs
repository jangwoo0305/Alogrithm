using System;

public class MakePrimes
{
    public static void Main(string[] args)
    {
        MakePrimes sol = new MakePrimes();

        int[] nums = { 1, 2, 3, 4 };

        Console.WriteLine(sol.solution(nums));
    }

    public int solution(int[] nums)
    {
        int answer = 0;

        for (int i = 0; i < nums.Length - 2; i++)
        {
            for (int j = i + 1; j < nums.Length - 1; j++)
            {
                for (int k = j + 1; k < nums.Length; k++)
                {
                    int numSum = nums[i] + nums[j] + nums[k];

                    if (IsPrime(numSum))
                    {
                        answer++;
                    }
                }
            }
        }

        return answer;
    }

    public bool IsPrime(int n)
    {
        if (n <= 1)
        {
            return false;
        }

        for (int i = 2; i < n - 1; i++)
        {
            if (n % i == 0)
                return false;
        }

        return true;
    }
}