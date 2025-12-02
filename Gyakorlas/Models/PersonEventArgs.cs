using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gyakorlas.Models
{
    public class PersonEventArgs
    {
        public Cars Cars { get; set; }
        public PersonEventArgs (Cars cars)
        {
            Cars = cars;
        }
    }
}
