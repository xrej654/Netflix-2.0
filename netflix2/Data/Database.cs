using System;
using System.Collections.Generic;
using System.Text;
using SQLite;
using netflix2.Models;

namespace netflix2.Data
{
    public class Database
    {
        private SQLiteAsyncConnection database;

        public Database(string path)
        {
            database = new SQLiteAsyncConnection(path);
        }

        public async Task Init()
        {
            await database.CreateTableAsync<User>();
            await database.CreateTableAsync<Movie>();
            await database.CreateTableAsync<Downloads>();
            await database.CreateTableAsync<Genre>();
        }

        public Task<int> Add<T>(T item)
        {
            return database.InsertAsync(item);
        }

        public Task<int> Delete<T>(T item)
        {
            return database.DeleteAsync(item);
        }

        public Task<int> Update<T>(T item)
        {
            return database.UpdateAsync(item);
        }
            
        public  Task<List<T>> GetTableData<T>() where T : new()  
        {
            return database.Table<T>().ToListAsync();
        }
    }
}
