using System;
using System.Collections.Generic;
using System.Text;

namespace Modul5_103022400088
{
    public class SimpleDataBase<T>
    {
        private List<T> storedData = new List<T>();
        private List<DateTime> date = new List<DateTime>();

        public SimpleDataBase() 
        {
            storedData = new List<T>();
            date = new List<DateTime>();

        }

        public void AddNewData(T data) 
        {
            storedData.Add(data);
            date.Add(DateTime.Now);
        }

        public void PrintAllData() 
        {
            for (int i = 0; i < storedData.Count; i++ ) 
            {

               Console.WriteLine("Data " + (i+1) + " berisi: " + storedData[i] + ", yang disimpan pada waktu UTC: " + date[i]);

            }
        }
    }
}
