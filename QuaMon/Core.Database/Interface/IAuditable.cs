using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Database.Interface
{
    public interface IAuditable
    {
        public Guid? CreatedBy { get; set; }
        public DateTime? CreatedBy { get; set; }
        public Guid? ModifiedBy { get; set; }
        public DateTime? ModifiedBy { get; set; }
    }
}
