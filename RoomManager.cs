using System;
using System.Text.Json;
using Newtonsoft.Json;
using System.IO;
using System.Security.Cryptography;
using System.Collections.Generic;
using SQLitePCL;

public class RoomManager
{
    private string path = "rooms.json";
    
    public RoomManager()
    {
        if (!File.Exists(path))
        {
            File.WriteAllText(path, "[]");
        }
    }
    public void CreateRoom(int id, float price, int maxRoomCapacity, float rate , bool isfull)
    {
        Room r = new Room();
        r.Id = id;
        r.Price = price;
        if (isfull)
        {
            r.Enter();
        }
        else
        {
            r.Empty();
        }
        r.MaxRoomCapacity = maxRoomCapacity;
        r.Rating = rate;
        List<Room> rooms;
        string Alldata = File.ReadAllText(path);
        rooms = JsonConvert.DeserializeObject<List<Room>>(Alldata) ?? new List<Room>();
        rooms.Add(r);
        string updateJson = JsonConvert.SerializeObject(rooms);
        File.WriteAllText(path, updateJson);
    }
    public void DeleteRoom(int id)
    {
        List<Room> rooms;
        string data = File.ReadAllText(path);
        rooms = JsonConvert.DeserializeObject<List<Room>>(data) ?? new List<Room>();
        int count = rooms.RemoveAll( r => r.Id == id);
        if(count != 0)
        {
            string updateJson = JsonConvert.SerializeObject(rooms);
            File.WriteAllText(path, updateJson);    
        }
    }
    public void UpdateRoomAvaible(int id, bool isfull)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data) ?? new List<Room>();
        bool update = false;
        foreach(Room r in rooms)
        {
            if(r.Id == id)
            {
                if (r.IsFull == isfull)
                {
                    return;
                }
                {
                    
                }
                Room ru = new Room();
                ru.Id = r.Id;
                ru.Price = r.Price;
                ru.Rating = ru.Rating;
                ru.MaxRoomCapacity = r.MaxRoomCapacity;
                
                update = true;
                DeleteRoom(r.Id);
                CreateRoom(ru.Id, ru.Price, ru.MaxRoomCapacity, ru.Rating, isfull);
                
                
            }
            
        }
        if (update)
        {
            Console.WriteLine("Update sccessfully!");
        }
        else
        {
            Console.WriteLine($" Not found room with id : {id}");
        }
    }
    public void UpdateRoomPrice(int id, float price)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data) ?? new List<Room>();
        bool update = false;
        foreach(Room r in rooms)
        {
            if(r.Id == id)
            {
                Room ru = new Room();
                ru.Id = r.Id;
                ru.Price = price;
                ru.Rating = ru.Rating;
                ru.MaxRoomCapacity = r.MaxRoomCapacity;
                
                if (r.IsFull)
                {
                    ru.Enter();
                }
                else
                {
                    ru.Empty();
                }
                update = true;
                DeleteRoom(r.Id);
                CreateRoom(ru.Id, ru.Price, ru.MaxRoomCapacity, ru.Rating, ru.IsFull);
                
                
            }
            
        }
        if (update)
        {
            Console.WriteLine("Update sccessfully!");
        }
        else
        {
            Console.WriteLine($" Not found room with id : {id}");
        }
    }

    public void RoomsInfo()
    {
        string data = File.ReadAllText(path);
        List<Room> rooms;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data) ?? new List<Room>();
        bool found = false;
        foreach(Room r in rooms)
        {
            found = true;
            r.RoomInfo();
        }
        if (!found)
        {
            Console.WriteLine("not found any room!");
        }
    }

    public void rateRoom(int id, float rate)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms = JsonConvert.DeserializeObject<List<Room>>(data) ?? new List<Room>();
        bool found = false;
        foreach(Room r in rooms)
        {
            if(r.Id == id)
            {
                r.Rating = rate;
                Room rm = new Room();
                rm.Id = r.Id;
                rm.IsFull = r.IsFull;
                rm.Price = r.Price;
                rm.Rating = r.Rating;
                rm.MaxRoomCapacity = r.MaxRoomCapacity;
                DeleteRoom(r.Id);
                CreateRoom(rm.Id, rm.Price, rm.MaxRoomCapacity, rm.Rating, rm.IsFull);
                found = true;
            }
        }
        if (found)
        {
            Console.WriteLine("Update successfuly!");
        }
        else
        {
            Console.WriteLine($"not found any id : {id}");
        }
    }

    public void SearchRoomsByAvaible(bool isFull)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data) ?? new List<Room>();
        foreach (Room r in rooms)
        {
            if(r.IsFull == isFull)
            {
                r.RoomInfo();
            }  
        }
    }
    public void SearchRoomsByMRC(int person)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms ;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data)?? new List<Room>();
        foreach(Room r in rooms)
        {
            if(r.MaxRoomCapacity > person)
            {
                r.RoomInfo();
            }
        }
    }
    public void SearchRoomsLessThanValue(float price)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms ;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data)?? new List<Room>();
        foreach(Room r in rooms)
        {
            if(r.Price <= price)
            {
                r.RoomInfo();
            }
        }
    }
    public void SearchRoomsMoreThanValue(float price)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms ;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data)?? new List<Room>();
        foreach(Room r in rooms)
        {
            if(r.Price >= price)
            {
                r.RoomInfo();
            }
        }
    }
    public void SearchRoomById(int id)
    {
        string data = File.ReadAllText(path);
        List<Room> rooms;
        rooms = JsonConvert.DeserializeObject<List<Room>>(data)?? new List<Room>();
        foreach (Room r in rooms)
        {
            if(r.Id == id)
            {
                r.RoomInfo();
            }
        }
    }
   
    
}