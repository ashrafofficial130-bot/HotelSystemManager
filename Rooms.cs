using System;
using System.Dynamic;
using System.Runtime.CompilerServices;

public class Room
{
    
    private int maxRoomCapacity;
    private int id;
    private float stars;
    
    private float rate = 2.5f;
    private bool canEditMRC = true;
    private bool init = true;
    private float price;
    private bool canEditID = true;
    private int NStars;
    private bool isFull = false;

    
    public float Price
    {
        get{return price;}
        set
        {
            if(value > 0)
            {
                price = value;
            }
        }
    }
    public int MaxRoomCapacity
    {
        get{
            if (!canEditMRC)
            {
                return maxRoomCapacity;
            }
            else
            {
                return 0;
            }
            
        }
        set
        {
            if (canEditMRC && value > 0)
            {
                canEditMRC = false;
                
                
                maxRoomCapacity = value;
                
            }
        }
    }
    public int Id
    {
        get
        {
            if (!canEditID)
            {
                return id;
            }
            else
            {
                return 0;
            }
        }
        set
        {
            if (canEditID && value > 0)
            {
                id = value;
                canEditID = false;
            }
        }
    }
    public bool IsFull
    {
        get{return isFull;}
        set
        {
            if (init)
            {
                init = false;
                isFull = value;
            }
        }
    }
    public void Enter()
    {
        isFull = true;
    }
    public float Rating
    {
        set
        {
            if(value > 0 && value <= 5)
            {
                NStars += 1;
                stars += value;
                rate = stars / NStars;
            }
            
        }
        get
        {
            return rate;
        }
            
    }
    public void Leave()
    {
        isFull = false;
    }
    public void Empty()
    {
        isFull = false;
    }
    public void RoomInfo()
    {
        Console.WriteLine("----------------------");
        Console.WriteLine($"Id : {id}");
        Console.WriteLine($"IsFull : {isFull}");
        Console.WriteLine($"Price : {price}");
        Console.WriteLine($"Max Room Capacity : {maxRoomCapacity}");
        Console.WriteLine($"Rate : {rate:F1}");
        Console.WriteLine("----------------");
    }
}


