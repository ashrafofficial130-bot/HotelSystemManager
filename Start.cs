using System;

public class Start
{
    public void StartPrint()
    {
        Input input = new Input();
        Console.Clear();
        Console.WriteLine("hotel manager system v0.1");
        Console.WriteLine(" 1  - Create Room");
        Console.WriteLine(" 2  - Delete Room");
        Console.WriteLine(" 3  - Room change AvaibleType");
        Console.WriteLine(" 4  - Room change price");
        Console.WriteLine(" 5  - Rooms info");
        Console.WriteLine(" 6  - Search Rooms By Id");
        Console.WriteLine(" 7  - Search Rooms Avaibles");
        Console.WriteLine(" 8  - Search Rooms Not Avaibles");
        Console.WriteLine(" 9  - Search Rooms Less Than Value");
        Console.WriteLine(" 10 - Search Rooms More Than Value");
        Console.WriteLine(" 11 - Rate Room");
        Console.WriteLine(" x - to Exit()");

        string inpu_t = Console.ReadLine();
        if(inpu_t == "1")
        {
            input.CR();
        }
        else if(inpu_t == "2")
        {
            input.DR();
        }
        else if(inpu_t == "3")
        {
            input.CA();
        }
        else if(inpu_t == "4")
        {
            input.CP();
        }
        else if(inpu_t == "5")
        {
            input.RI();
        }
       
        else if( inpu_t == "6")
        {
            input.SI();
        }
        else if (inpu_t == "7")
        {
            input.SA();
        }
        else if (inpu_t == "8")
        {
            input.SNA();
        }
        else if(inpu_t == "9")
        {
            input.SPLTV();
        }
        else if (inpu_t == "10")
        {
            input.SPMTV();
        }
        else if(inpu_t == "11")
        {
            input.Rate();
        }
        else
        {
            Environment.Exit(0);
        }
    }




}