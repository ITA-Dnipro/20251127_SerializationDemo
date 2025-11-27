using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace _20251127_SerializationDemo
{
    internal class Program
    {
        const string BIN_FILE_NAME = "data.bin";
        const string BIN_ARRAY_FILE_NAME = "data_arr.bin";
        const string BIN_PERSON_FILE_NAME = "person_arr.bin";

        static void Main(string[] args)
        {
            BinaryFormatter bf = new BinaryFormatter();

            using (FileStream fs = File.OpenWrite(BIN_FILE_NAME))
            {
                uint k = 2863311530;
                //uint k = 0xAAAAAAAA;

                bf.Serialize(fs, k);
            }

            using (FileStream fs = File.OpenRead(BIN_FILE_NAME))
            {
                uint kCopy = (uint)bf.Deserialize(fs);

                Console.WriteLine($"kCopy: {kCopy:X}");
            }

            using (FileStream fs = File.OpenWrite(BIN_ARRAY_FILE_NAME))
            {
                int[] data = new int[] { 0x000000AA, 0x000000BB, 0x000000CC };

                bf.Serialize(fs, data);
            }

            using (FileStream fs = File.OpenRead(BIN_ARRAY_FILE_NAME))
            {
                int[] dataCopy = (int[])bf.Deserialize(fs);

                for (global::System.Int32 i = 0; i < dataCopy.Length; i++)
                {
                    Console.Write("{0:X} ", dataCopy[i]);
                }
                Console.WriteLine();
            }

            using (FileStream fs = File.OpenWrite(BIN_PERSON_FILE_NAME))
            {
                List<Person> people = new List<Person> 
                { 
                    new Person() { Id = 12, Name = "Ivan", AvgMark = 11.2 },
                    new Person() { Id = 15, Name = "Petro", AvgMark = 10.1 },
                    new Person() { Id = 18, Name = "Dima", AvgMark = 9.0 },
                };

                bf.Serialize(fs, people);
            }

            using (FileStream fs = File.OpenRead(BIN_PERSON_FILE_NAME))
            {
                List<Person> peopleCopy = (List<Person>)bf.Deserialize(fs);

                for (global::System.Int32 i = 0; i < peopleCopy.Count; i++)
                {
                    Console.WriteLine("{0} ", peopleCopy[i]);
                }
            }
        }
    }
}
