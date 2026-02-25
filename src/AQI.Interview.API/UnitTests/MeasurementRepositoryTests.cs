using AQI.Interview.API.Repositories;
using AQI.Interview.Models;
using System;
using Xunit;

namespace AQI.Interview.API.UnitTests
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

        // ...existing code...
    }
}
