using System;
using System.Collections.Generic;
using System.Text;

namespace BooksProject.Data
{
    public interface IDataHelper<Table>
    {
        //Read
        List<Table> GetAllData();
        List<Table> GetDataById(string id);
        List<Table> SearchByItem(string item);
        List<Table> GetAllWithInclude();
		Table Find(int id);

        //Write

        int AddItem(Table table);
        int EditItem(int id,Table table);
        int DeleteItem(int id); 
    }
}
