using Examination.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Examination.Domain.Entities
{
    public class Student: BaseEntity
    {
        public string Name { get; set; }
    }
}
