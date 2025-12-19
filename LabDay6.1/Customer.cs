using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LabDay6._1
{
    internal class Customer
    {
        public Customer(string name,string soyad,int? yas)
        {
            Name = name;
            Soyad = soyad ;
            Yas = yas;


        }
        public string Name { get; set; }
        public string Soyad { get; set; }
        public int? Yas { get; set; }
    }
}
