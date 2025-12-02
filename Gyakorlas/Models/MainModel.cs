using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlas.Models
{
    public class MainModel
    {
        private Random random = new Random();
        private string[] names = { "JANI", "HOZSI", "BELA","Istvan" };
        public event EventHandler<PersonEventArgs> createdPerson;
        public MainModel() {

            
        }
        public void GeneratePeople()
        {
            string name=names[random.Next(names.Length)];
            Cars cars = new Cars(string.Empty,string.Empty,string.Empty,0);
            createdPerson.Invoke(this, new PersonEventArgs(cars));
        }
    }
}
