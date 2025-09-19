using ContactManagerApp.Data;
using ContactManagerApp.Models;
using Microsoft.AspNetCore.Mvc;
using System.Formats.Asn1;
using System.Globalization;
using CsvHelper;
using Microsoft.EntityFrameworkCore;
using ContactManagerApp.Utility;
using CsvHelper.Configuration;
using System.ComponentModel.DataAnnotations;

namespace ContactManagerApp.Controllers
{
    public class ContactsController : Controller
    {
        private readonly AppDbContext _db;

        public ContactsController(AppDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var people = await _db.People.ToListAsync();
            return View(people);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Upload(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Please select a CSV file.");
                var people = await _db.People.ToListAsync();
                return View("Index", people);
            }

            try
            {
                using var reader = new StreamReader(file.OpenReadStream());
                using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture)
                {
                    Delimiter = ",",
                    HeaderValidated = null,   
                    MissingFieldFound = null
                });

                csv.Context.RegisterClassMap<PersonMap>();

                var records = csv.GetRecords<Person>().ToList();

                foreach (var person in records)
                {
                    var context = new ValidationContext(person, null, null);
                    var results = new List<ValidationResult>();
                    if (!Validator.TryValidateObject(person, context, results, true))
                    {
                        var errors = string.Join("; ", results.Select(r => r.ErrorMessage));
                        throw new Exception($"Validation failed for '{person.Name}': {errors}");
                    }
                }

                _db.People.AddRange(records);
                await _db.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error reading CSV file: " + ex.Message);
                var people = await _db.People.ToListAsync();
                return View("Index", people);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var person = await _db.People.FindAsync(id);
            if (person != null)
            {
                _db.People.Remove(person);  
                await _db.SaveChangesAsync();
            }
            return RedirectToAction("Index");
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(Person updatedPerson)
        {
            if (!ModelState.IsValid)
            {
                var firstError = ModelState.Values.SelectMany(v => v.Errors).FirstOrDefault()?.ErrorMessage ?? "Invalid data";
                return BadRequest(firstError);
            }

            var person = await _db.People.FindAsync(updatedPerson.Id);
            if (person == null)
                return NotFound("Person not found");

            person.Name = updatedPerson.Name;
            person.DateOfBirth = updatedPerson.DateOfBirth;
            person.Married = updatedPerson.Married;
            person.Phone = updatedPerson.Phone;
            person.Salary = updatedPerson.Salary;

            await _db.SaveChangesAsync();
            return Ok();
        }
    }
}
