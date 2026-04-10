using DomainLayer.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    public class CourseGroup:BaseEntity
    {
        public int Room { get; set; }
        public string Name { get; set; }
        public string Teacher { get; set; }
    }
}
