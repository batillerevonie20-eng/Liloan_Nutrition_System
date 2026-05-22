using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liloan_Nutrition_System
{
    public interface IDatabaseUserControl
    {
        void SetConnection(OleDbConnection connection);
    }
}
