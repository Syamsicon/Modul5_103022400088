using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace Modul5_103022400088
{
    public class PemrosesData
    {
        public T DapatkanNilaiTerbesar<T>(T t1, T t2, T t3) 
        {
            dynamic a = t1;
            
            if (a < t2)
            {
                a = t2;
            }
            if (a < t3) 
            {
                a = t3;
            }

            return a;
        }
    }
}
