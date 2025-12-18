
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace SPMS
{
    public static class ParkingManager
    {
        static string db="parking_data.json";

        public static Dictionary<string,(string Type,DateTime In)> Active=new();
        public static List<Record> History=new();

        public class Record
        {
            public string Vehicle{get;set;}
            public string Type{get;set;}
            public DateTime In{get;set;}
            public DateTime Out{get;set;}
            public decimal Amount{get;set;}
        }

        public static decimal Rate(string t)=> t=="Bike"?50:t=="Car"?80:100;

        public static void Entry(string v,string t)
        {
            if(!Active.ContainsKey(v))
                Active[v]=(t,DateTime.Now);
            Save();
        }

        public static decimal Exit(string v)
        {
            if(!Active.ContainsKey(v)) return 0;
            var d=Active[v]; Active.Remove(v);
            var hrs=Math.Ceiling((DateTime.Now-d.In).TotalHours);
            var amt=(decimal)hrs*Rate(d.Type);
            History.Add(new Record{Vehicle=v,Type=d.Type,In=d.In,Out=DateTime.Now,Amount=amt});
            Save();
            return amt;
        }

        public static void Save()
        {
            File.WriteAllText(db,JsonSerializer.Serialize(History));
        }

        public static void Load()
        {
            if(File.Exists(db))
                History=JsonSerializer.Deserialize<List<Record>>(File.ReadAllText(db));
        }
    }
}
