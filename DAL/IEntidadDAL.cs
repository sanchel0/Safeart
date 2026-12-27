using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public interface IEntidadDAL<T>
    {
        T GetById(string id);
    }
}
