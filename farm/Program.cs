using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using farm.BusinessLogic;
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
namespace farm
{
    internal class Program
    {
        
        public static int IntOrError()
        {
            int n;
        here:
            try
            {
                n = int.Parse(Console.ReadLine());
            }
            catch
            {
                Console.Write("pleas Enter just number :");
                goto here;

            }
            return n;
        }
        public static DateTime DateEnter(string x)
        {
            DateTime data;
        InvalidDate:
            Console.Write(x);
            string input = Console.ReadLine();
            if (DateTime.TryParseExact(input, "yyyy-mm-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out data))
                return data;
            else
            {
                Console.WriteLine("invalid valie...!");
                goto InvalidDate;
            }


        }
        static void Main(string[] args)
        {
            Crops crop0 = new Crops();
            int ID;
            string name;
            DateTime PlantingDate;
            int FieldNumber;
            DateTime ExpectedHarvestDate;
            Console.WriteLine("wellcom to my program....^_^\n");





            while (true)
            {


                Console.Write("1-Add new agricultural crop\n" +
                    "2-Crops display\n" +
                    "3-Search about one crop\n" +
                    "4-Modify a crop\n" +
                    "5-Delete a crop\n" +
                    "Enter process number :");

                int ProcessNumber = IntOrError();
                switch (ProcessNumber)
                {
                    case 1:// Add new agricultural crop
                        Console.Write("Enter name of corp :");
                        name = Console.ReadLine();

                        //to provide the option of crop type

                        int i = 0;
                        foreach (string item in Enum.GetNames(typeof(Types)))
                        {
                            Console.WriteLine(i + "- " + item);
                            i++;
                        }


                        //Enter the number here
                        Console.Write("Enter number of type crop : ");
                    RangeError1:
                        int EnumNumber = IntOrError();

                        //to check if the option is available or not

                        if (!Enum.IsDefined(typeof(Types), EnumNumber))
                        {
                            Console.Write("pleas Enter number from range : ");
                            goto RangeError1;
                        }


                        //Date enter
                        PlantingDate = DateEnter("Enter planting date in yyyy-mm-dd form : ");
                        ExpectedHarvestDate = DateEnter("Enter expected harvest date in yyyy-mm-dd form : ");
                        
                        
                        
                        Console.Write("Enter field number : ");
                        FieldNumber = IntOrError();


                        //to provide the option of IrrigationMethod 

                        i = 0;
                        foreach (string item in Enum.GetNames(typeof(Method)))
                        {
                            Console.WriteLine(i + "- " + item);
                            i++;
                        }



                        Console.Write("Enter number of type irrigation method  :");
                    RangeError2:
                        int EnumNumber1 = IntOrError();

                        //to check if the option is available or not

                        if (!Enum.IsDefined(typeof(Method), EnumNumber))
                        {
                            
                            Console.Write("pleas Enter number from range :");
                            goto RangeError2;
                        }
                        if(crop0.checker(name, EnumNumber, FieldNumber, EnumNumber1, ExpectedHarvestDate, PlantingDate))
                            Console.WriteLine("Added successfuly...!");
                        ;
                        break;
                    case 2:
                        crop0.get_all_object();
                        break;
                    case 3:
                        Console.Write("Enter crop ID :");
                        int id = IntOrError();
                        string str = crop0.get_boject_by_id(id);
                        Console.WriteLine(crop0.get_boject_by_id(id));


                        break;
                    case 4:
                        Console.Write("Enter crop ID :");
                        ID = IntOrError();
                        if (crop0.modify_founder(ID))
                            {
                            Console.Write("Enter name of corp :");
                            name = Console.ReadLine();

                            //to provide the option of crop type

                            i = 0;
                            foreach (string item in Enum.GetNames(typeof(Types)))
                            {
                                Console.WriteLine(i + "- " + item);
                                i++;
                            }


                            //Enter the number here
                            Console.Write("Enter number of type crop : ");
                        RangeError3:
                            EnumNumber = IntOrError();

                            //to check if the option is available or not

                            if (!Enum.IsDefined(typeof(Types), EnumNumber))
                            {
                                Console.Write("pleas Enter number from range : ");
                                goto RangeError3;
                            }


                            //Date enter
                            PlantingDate = DateEnter("Enter planting date in yyyy-mm-dd form : ");
                            ExpectedHarvestDate = DateEnter("Enter expected harvest date in yyyy-mm-dd form : ");



                            Console.Write("Enter field number : ");
                            FieldNumber = IntOrError();


                            //to provide the option of IrrigationMethod 

                            i = 0; 
                            foreach (string item in Enum.GetNames(typeof(Method)))
                            {
                                Console.WriteLine(i + "- " + item);
                                i++;
                            }



                            Console.Write("Enter number of type irrigation method  :");
                        RangeError4:
                            EnumNumber1 = IntOrError();

                            //to check if the option is available or not

                            if (!Enum.IsDefined(typeof(Method), EnumNumber))
                            {

                                Console.Write("pleas Enter number from range :");
                                goto RangeError4;
                            }
                            if(crop0.checker(ID, name, EnumNumber, FieldNumber, EnumNumber1, ExpectedHarvestDate, PlantingDate))
                                Console.WriteLine("modify is done...!");
                        }
                        break;
                    case 5:
                        Console.Write("Enter crop ID :");
                        ID = IntOrError();
                        crop0.deleter(ID);
                        break;
                    default:
                        break;

                }

            }

        }
    }
    }
