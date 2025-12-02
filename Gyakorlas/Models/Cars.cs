using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace Gyakorlas.Models
{
    public class Cars
    {
        public string Model { get; set; }
        public string Type { get; set; }
        public string Brand { get; set; }
        public int Hp { get; set; }
        public RelayCommand DeleteCommand { get; set; }
        public Cars(string model,string type,string brand,int hp)
        {
            Model = model;
            Type = type;
            Brand = brand;
            Hp = hp;
        }
    }

}
