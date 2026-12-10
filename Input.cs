using System;
using System.Security.AccessControl;

public class Input
{

    public void CR()
    {
        RoomManager RM = new RoomManager();
        int id; 
        float price;
        int maxRoomCapacity;
        float rate ;
        bool isfull;
        string x;
        Console.Write(" Enter id : ");
        x = Console.ReadLine();
        id = int.Parse(x);

        Console.Write(" Enter price : ");
        x = Console.ReadLine();
        price = float.Parse(x);

        Console.Write(" Enter maxRoomCapacity : ");
        x = Console.ReadLine();
        maxRoomCapacity = int.Parse(x);

        Console.Write(" Enter rate : ");
        x = Console.ReadLine();
        rate = float.Parse(x);

        Console.Write(" Enter  avaible  (1- avaible / 2- Not Avaible) : ");
        x = Console.ReadLine();
        int b = int.Parse(x);
        if(b == 1)
        {
            isfull = false;
        }
        else if(b == 2)
        {
            isfull = true;
        }
        else
        {
            isfull = false;
        }
        
        RM.CreateRoom(id, price, maxRoomCapacity ,rate, isfull);
        Console.ReadKey();
    }

    public void DR()
    {
        RoomManager RM = new RoomManager();
        int id;
        string x;
        Console.Write(" Enter id : ");
        x = Console.ReadLine();
        id = int.Parse(x);
        RM.DeleteRoom(id);
        Console.ReadKey();
    }
    public void CA()
    {
        RoomManager RM = new RoomManager();
        int id;
        bool isfull = false;
        string x;
        Console.Write(" Enter id : ");
        x = Console.ReadLine();
        id = int.Parse(x);
        Console.Write(" Enter  avaible  (1- avaible / 2- Not Avaible) : ");
        x = Console.ReadLine();
        int b = int.Parse(x);
        if(b == 1)
        {
            isfull = false;
        }
        else if(b == 2)
        {
            isfull = true;
        }
        RM.UpdateRoomAvaible(id, isfull);
        Console.ReadKey();
    }

    public void CP()
    {
        RoomManager RM = new RoomManager();
        int id;
        float price;
        string x;
        Console.Write(" Enter id : ");
        x = Console.ReadLine();
        id = int.Parse(x);
        Console.Write(" Enter price : ");
        x = Console.ReadLine();
        price = int.Parse(x);
        RM.UpdateRoomPrice(id, price);
        Console.ReadKey();
        
    }

    public void RI()
    {
        RoomManager RM = new RoomManager();
        RM.RoomsInfo();
        Console.ReadKey();
    }

    public void SI()
    {
       RoomManager RM = new RoomManager();
        int id;
        string x;
        Console.Write(" Enter id : ");
        x = Console.ReadLine();
        id = int.Parse(x);
        RM.SearchRoomById(id);
        Console.ReadKey();
    }

    public void SA()
    {
        RoomManager RM = new RoomManager();
       
        RM.SearchRoomsByAvaible(true);
        Console.ReadKey();
    }
    public void SNA()
    {
        RoomManager RM = new RoomManager();
       
        RM.SearchRoomsByAvaible(false);
        Console.ReadKey();
    }
    public void SPLTV()
    {
        RoomManager RM = new RoomManager();
        float price;
        string x;
        Console.Write(" Enter price : ");
        x = Console.ReadLine();
        price = float.Parse(x);
        RM.SearchRoomsLessThanValue(price);
        Console.ReadKey();

    }

    public void SPMTV()
    {
        RoomManager RM = new RoomManager();
        float price;
        string x;
        Console.Write(" Enter price : ");
        x = Console.ReadLine();
        price = float.Parse(x);
        RM.SearchRoomsMoreThanValue(price);
        Console.ReadKey();
    }
    public void Rate()
    {
        RoomManager RM = new RoomManager();
        float rate;
        string x;
        int id;
        Console.Write(" Enter id : ");
        x = Console.ReadLine();
        id  = int.Parse(x);
        Console.Write(" Enter rate : ");
        x = Console.ReadLine();
        rate = float.Parse(x);
        
        RM.rateRoom(id, rate);
        Console.ReadKey();
    }
}