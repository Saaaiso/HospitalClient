using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HospitalClient.Repositories
{
    public interface IRepositories<T>
    {
        DataTable GetAll();
        void Add(T item);
        void Update(T item);
        void Delete(int id);
    }
}
