using System;

public class PaperCutting 
{
    public static void Main(string[] args)
    {
        PaperCutting paperCutting = new PaperCutting();

        int result = paperCutting.solution(2, 5);

        Console.WriteLine(result);
    }
    public int solution(int M, int N) 
    {
        int answer = M * N - 1;
        
        return answer;
    }
}