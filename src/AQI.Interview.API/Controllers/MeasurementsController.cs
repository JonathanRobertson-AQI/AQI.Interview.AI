using Microsoft.AspNetCore.Mvc;
using AQI.Interview.Models;
using System.Collections.Generic;
using AQI.Interview.API.Repositories;
using System;

namespace AQI.Interview.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MeasurementsController : ControllerBase
    {
        private readonly IMeasurementRepository _repository;

        public MeasurementsController(IMeasurementRepository repository)
        {
            _repository = repository;
        }

        // GET: api/measurements
        [HttpGet]
        public ActionResult<IEnumerable<Measurement>> GetMeasurements()
        {
            return Ok(_repository.GetAll());
        }

        // GET: api/measurements/{id}
        [HttpGet("{id}")]
        public ActionResult<Measurement> GetMeasurement(long id)
        {
            var measurement = _repository.GetById(id);
            if (measurement == null)
                return NotFound();
            return Ok(measurement);
        }

        // POST: api/measurements
        [HttpPost]
        public ActionResult<Measurement> PostMeasurement([FromBody] Measurement measurement)
        {
            if (measurement == null)
            {
                return BadRequest("Measurement cannot be null.");
            }
            var created = _repository.Add(measurement);
            return CreatedAtAction(nameof(GetMeasurement), new { id = created.MeasurementId }, created);
        }

        // PUT: api/measurements/{id}
        [HttpPut("{id}")]
        public ActionResult<Measurement> PutMeasurement(long id, [FromBody] Measurement updatedMeasurement)
        {
            var updated = _repository.Update(id, updatedMeasurement);
            if (updated == null)
                return NotFound();
            return Ok(updated);
        }

        // DELETE: api/measurements/{id}
        [HttpDelete("{id}")]
        public IActionResult DeleteMeasurement(long id)
        {
            var deleted = _repository.Delete(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
