using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
public enum Types : int
{
    Vegetables,
    Fruits,
    Grain,
    MedicinalHerbs,
}
public enum Method
{
    Drip,
    Immersion,
    Spray,
}
namespace farm.DataAccess.crops
{
    public class Crop
    {
        internal int Id;
        internal string Name;
        internal Types CropType;
        internal DateTime PlantingDate;
        internal int FieldNumber;
        internal Method IrrigationMethod;
        internal DateTime ExpectedHarvestDate;
        internal static int counter = 0;

        public Crop(string name, Types cropType,
            DateTime plantingDate,
            int fieldNumber,
            Method irrigationMethod,
            DateTime expectedHarvestDate)
        {
            Id = counter++;
            Name = name;
            CropType = cropType;
            PlantingDate = plantingDate;
            FieldNumber = fieldNumber;
            IrrigationMethod = irrigationMethod;
            ExpectedHarvestDate = expectedHarvestDate;
        }
    }
}
