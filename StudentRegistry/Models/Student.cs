using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRegistry.Models
{
    public class Student
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public string School { get; set; }
        public bool IsActive { get; set; }
    }
}
