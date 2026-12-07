using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using PCLExt.FileStorage.Folders;

namespace AppLocadora.Services
{
    public class DataBaseService
    {
        public SQLiteConnection GetConnection()
        {
            var pasta = new LocalRootFolder();
            var arquivo = pasta.CreateFile("banco_locadora.db", PCLExt.FileStorage.CreationCollisionOption.OpenIfExists);
            return new SQLiteConnection(arquivo.Path);
        }
    }
}
