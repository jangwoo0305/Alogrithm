using System;
using System.Collections.Generic;

public class Carpet
{
    public static void Main(string[] args)
    {
        int brown = 10;
        int yellow = 2;

        Carpet carpet = new Carpet();
        int[] result = carpet.solution(brown, yellow);

        int width = result[0];
        int height = result[1];

        Console.WriteLine("[" + width + ", " + height + "]");
    }

    public int[] solution(int brown, int yellow) 
    {
        List<int> answer = new List<int>();

        for (int i = 1; i * i <= yellow; i++)
        {
            if (yellow % i == 0)
            {
                int ver = i;
                int hor = yellow / i;

                int ans_Ver = ver + 2;
                int ans_Hor = hor + 2;

                if (ans_Hor * ans_Ver == brown + yellow)
                {
                    answer.Add(ans_Hor);
                    answer.Add(ans_Ver);
                    break;
                }
            }
        }
        
        return answer.ToArray();
    }

}
