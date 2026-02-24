using AQI.Interview.Models;
using System.Collections.Generic;
using System;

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

    public class MeasurementRepository : IMeasurementRepository
    {
        private readonly List<Measurement> _measurements = new();

        public IEnumerable<Measurement> GetAll() => _measurements;

        public Measurement GetById(long id) => _measurements.Find(m => m.MeasurementId == id);

        public Measurement Add(Measurement measurement)
        {
            if (measurement.MeasurementId == 0)
                measurement.MeasurementId = _measurements.Count > 0 ? _measurements[^1].MeasurementId + 1 : 1;
            measurement.UTCSavedTimestamp = DateTime.UtcNow;
            _measurements.Add(measurement);
            return measurement;
        }

        public Measurement Update(long id, Measurement measurement)
        {
            var index = _measurements.FindIndex(m => m.MeasurementId == id);
            if (index == -1) return null;
            measurement.MeasurementId = id;
            measurement.UTCSavedTimestamp = DateTime.UtcNow;
            _measurements[index] = measurement;
            return measurement;
        }

        public bool Delete(long id)
        {
            var measurement = GetById(id);
            if (measurement == null) return false;
            _measurements.Remove(measurement);
            return true;
        }
    }
}
