using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using farm.DataAccess.crops;

namespace farm.DataAccess
{
    public class DataBase
    {
        public List<Crop> crops = new List<Crop>();
        int counter;


        // Add one item to the list
        public void Add(string name, Types cropType, int fieldNumber, Method irrigationMethod, DateTime ExpectedHarvestDate, DateTime PlantingDate)
        {
            crops.Add(new Crop(name, cropType, PlantingDate, fieldNumber, irrigationMethod, ExpectedHarvestDate));

        }
        public void Modify(int id ,string name ,Types cropType,int fildeNumber,Method irrigationMethod,DateTime ExpectedHarvestDate, DateTime PlantingDate)
        {
            foreach (var item in crops)
            {
                if (item.Id == id)
                {
                    item.Name = name;
                    item.CropType = cropType;
                    item.FieldNumber = fildeNumber;
                    item.IrrigationMethod = irrigationMethod;
                    item.ExpectedHarvestDate = ExpectedHarvestDate;
                    item.PlantingDate = PlantingDate;
                }
            }
        }
        public bool Delete(int id)
        {
            if (found_or_not(id))
            {
                crops.RemoveAt(counter);
                return true;
            }
            else return false;
        }

        // to check if id is Exising or not

        public bool found_or_not(int id)
        {
            int counter1 = 0;
            foreach (Crop item in crops)
            {
                if (item.Id == id)

                    return true;
            }
            Console.WriteLine("the id not found");
            counter++;
            return false;
            
            
        }
        public List<object> returner_crop_by_id(int id)
        {
            List<object> list = new List<object>();
            foreach (Crop items in crops)
            {
                if (items.Id == id)
                    list.Add(items.Name);
                list.Add(items.CropType);
                list.Add(items.IrrigationMethod);
                list.Add(items.ExpectedHarvestDate);
                list.Add(items.PlantingDate);
                list.Add(items.FieldNumber);
                list.Add(items.Id);


            }
            Console.WriteLine();
            return list;
        }
        
        public List<string> Reternur_all_object()
        {
            List<string> ob_list = new List<string>();
            foreach (Crop item in crops)
            {
                
                string str;
                str = $"Id = {item.Id}\nName = {item.Name} \nCropType = {item.CropType} \nIrrigation method = {item.IrrigationMethod} \nExpected harvest date = {item.ExpectedHarvestDate} \nPlanting date = {item.PlantingDate} \nField number = {item.FieldNumber} \n";
                ob_list.Add(str);

            }
            return ob_list;
        }



    }
}
