using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Cicioc_Daniela_Naomi_Lab2.Data;
using Cicioc_Daniela_Naomi_Lab2.Models;

namespace Cicioc_Daniela_Naomi_Lab2.Pages.Author
{
    public class CreateModel : PageModel
    {
        private readonly Cicioc_Daniela_Naomi_Lab2.Data.Cicioc_Daniela_Naomi_Lab2Context _context;

        public CreateModel(Cicioc_Daniela_Naomi_Lab2.Data.Cicioc_Daniela_Naomi_Lab2Context context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            return Page();
        }

        [BindProperty]
        public Authors Authors { get; set; } = default!;

        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Authors.Add(Authors);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}
