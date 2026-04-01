// See https://aka.ms/new-console-template for more information
using Modul5_103022400088;

public class main 
{
    public static void Main(string[] args) 
    {
        SimpleDataBase<int> T1 = new SimpleDataBase<int>();
        T1.AddNewData(10);
        T1.AddNewData(30);
        T1.AddNewData(22);

        T1.PrintAllData();
    }
}