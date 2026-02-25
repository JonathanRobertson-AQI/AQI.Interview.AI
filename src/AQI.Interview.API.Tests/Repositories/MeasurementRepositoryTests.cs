using AQI.Interview.API.Repositories;
using AQI.Interview.Models;
using System;
using Xunit;

namespace AQI.Interview.API.Tests.Repositories
{
    public class MeasurementRepositoryTests
    {
        private readonly MeasurementRepository _repo = new();

        [Fact]
        public void Add_ShouldStoreMeasurement()
        {
            var measurement = new Measurement { StringValue = "Test", Precision = 2, UTCCapturedTimestamp = DateTime.UtcNow };
            var result = _repo.Add(measurement);
            Assert.NotNull(result);
            Assert.Equal("Test", result.StringValue);
            Assert.True(result.MeasurementId > 0);
        }

        [Fact]
        public void GetById_ShouldReturnMeasurement()
        {
            var measurement = new Measurement { StringValue = "Test", Precision = 2, UTCCapturedTimestamp = DateTime.UtcNow };
            var added = _repo.Add(measurement);
            var result = _repo.GetById(added.MeasurementId);
            Assert.NotNull(result);
            Assert.Equal(added.MeasurementId, result.MeasurementId);
        }

        [Fact]
        public void Update_ShouldModifyMeasurement()
        {
            var measurement = new Measurement { StringValue = "Test", Precision = 2, UTCCapturedTimestamp = DateTime.UtcNow };
            var added = _repo.Add(measurement);
            added.StringValue = "Updated";
            var updated = _repo.Update(added.MeasurementId, added);
            Assert.NotNull(updated);
            Assert.Equal("Updated", updated.StringValue);
        }

        [Fact]
        public void Delete_ShouldRemoveMeasurement()
        {
            var measurement = new Measurement { StringValue = "Test", Precision = 2, UTCCapturedTimestamp = DateTime.UtcNow };
            var added = _repo.Add(measurement);
            var deleted = _repo.Delete(added.MeasurementId);
            Assert.True(deleted);
            Assert.Null(_repo.GetById(added.MeasurementId));
        }

        [Fact]
        public void GetAll_ShouldReturnAllMeasurements()
        {
            _repo.Add(new Measurement { StringValue = "A", Precision = 1, UTCCapturedTimestamp = DateTime.UtcNow });
            _repo.Add(new Measurement { StringValue = "B", Precision = 2, UTCCapturedTimestamp = DateTime.UtcNow });
            var all = _repo.GetAll();
            Assert.True(all.Count() >= 2);
        }
    }
}
