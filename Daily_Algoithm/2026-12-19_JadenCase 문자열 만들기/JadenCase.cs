using System;
using System.Collections.Generic;
using System.Linq;

public class Solution
{
    public string solution(string s) 
    {
        string answer = "";
        List<string> list = s.Split(" ").ToList();

        for (int i = 0; i < list.Count; i++)
        {
            for (int j = 0; j < list[i].Length; j++)
            {
                if (j == 0)
                {
                    answer += char.ToUpper(list[i][j]);
                }
                else
                {
                    answer += char.ToLower(list[i][j]);
                }
            }

            if (i != list.Count - 1)
            {
                answer += ' ';
            }

        }
        
        return answer;
    }
}

public class Program
{
    public static void Main()
    {
        string s = "3people unFollowed me";
        Solution solution = new Solution();
        Console.WriteLine(solution.solution(s));
    }
}
