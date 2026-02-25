using AQI.Interview.Models;
using System.Collections.Generic;

namespace AQI.Interview.API.Repositories
{
    public interface IMeasurementRepository
    {
        IEnumerable<Measurement> GetAll();
        Measurement GetById(long id);
        Measurement Add(Measurement measurement);
        Measurement Update(long id, Measurement measurement);
        bool Delete(long id);
    }
}
