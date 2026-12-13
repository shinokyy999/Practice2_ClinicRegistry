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
    public class IndexModel : PageModel
    {
        private readonly ClinicRegistry.Data.AppDbContext _context;

        public IndexModel(ClinicRegistry.Data.AppDbContext context)
        {
            _context = context;
        }

        public IList<Doctor> Doctor { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Doctor = await _context.Doctors.ToListAsync();
        }
    }
}
