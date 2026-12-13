using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ClinicRegistry.Data;
using ClinicRegistry.Models;

namespace ClinicRegistry.Pages_Doctors
{
    public class DetailsModel : PageModel
    {
        private readonly ClinicRegistry.Data.AppDbContext _context;

        public DetailsModel(ClinicRegistry.Data.AppDbContext context)
        {
            _context = context;
        }

        public Doctor Doctor { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors.FirstOrDefaultAsync(m => m.Id == id);

            if (doctor is not null)
            {
                Doctor = doctor;

                return Page();
            }

            return NotFound();
        }
    }
}
