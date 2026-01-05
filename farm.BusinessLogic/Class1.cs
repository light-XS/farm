using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using farm.DataAccess;
using farm.DataAccess.crops;

namespace farm.BusinessLogic
{
    public class Crops
    {
        public DataBase db = new DataBase();
        

        public bool checker(string name,int cropTypeNum, int fieldNumber, int irrigationMethodNum, DateTime ExpectedHarvestDate, DateTime PlantingDate)
        {

            if (name != null && Enum.IsDefined(typeof(Types), cropTypeNum) && Enum.IsDefined(typeof(Method), irrigationMethodNum) )
            {
                Types selected1 = (Types)cropTypeNum;
                Method selected2 = (Method)irrigationMethodNum;
                db.Add(name, selected1, fieldNumber, selected2, ExpectedHarvestDate, PlantingDate);
                return true;
            }
            else
            {
                Console.WriteLine("invaled value");
                return false;
                
            }
        }
        public bool checker(int id,string name, int cropTypeNum, int fieldNumber, int irrigationMethodNum, DateTime ExpectedHarvestDate, DateTime PlantingDate)
        {
            if (db.found_or_not(id)&&name != null && Enum.IsDefined(typeof(Types), cropTypeNum) && Enum.IsDefined(typeof(Method), irrigationMethodNum))
            {
                Types selected1 = (Types)cropTypeNum;
                Method selected2 = (Method)irrigationMethodNum;
                db.Modify(id,name, selected1, fieldNumber, selected2, ExpectedHarvestDate, PlantingDate);
                return true;
            }
            else
            {
                Console.WriteLine("invaled value");
                return false;

            }
        }
        public string get_boject_by_id(int id)
        {
            if (db.found_or_not(id))
            {
                
                List<object> list = new List<object>();
                list = db.returner_crop_by_id(id);
                string str;
                str = $"Id = {list[6]}\nName = {list[0]} \nCropType = {list[1]} \nIrrigation method = {list[2]} \nExpected harvest date = {list[3]} \nPlanting date = {list[4]} \nField number = {list[5]} \n";
                return str;
            }
            else
                return null;
        }
        public void get_all_object()
        {

            List<string> str = new List<string>();
            str = db.Reternur_all_object();
            foreach (var item in str)
            {
                Console.WriteLine(item);
            }
        }


        //modify code

        public bool modify_founder(int id)
        {
            if (db.found_or_not(id))
                return true;
            else
                return false;
           
        }
        //Delete
        public void deleter(int id)
        {
            if(db.Delete(id))
                Console.WriteLine("deleted succesfule");
            else
                Console.WriteLine("Error");
        }


    }
    }

