using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Liloan_Nutrition_System.Helpers
{
    public static class DBHelper
    {
        public static string ConnString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Evonie Batiller\Downloads\evon\LiloanNutritionSys1.accdb";
        public static OleDbConnection GetConnection()
        {
            return new OleDbConnection(ConnString);
        }
    }
}
