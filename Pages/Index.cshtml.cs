using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using CadastroPessoas.Data;
using CadastroPessoas.Models;

namespace CadastroPessoas.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AppDbContext _context;

        public IndexModel(AppDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Pessoa NovaPessoa { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? TermoBusca { get; set; }

        public List<Pessoa> ListaPessoas { get; set; } = new();

        public async Task OnGetAsync()
        {
            var query = _context.Pessoas.AsQueryable();

            if (!string.IsNullOrWhiteSpace(TermoBusca))
            {
                var termo = TermoBusca.Trim().ToLower();
                query = query.Where(p =>
                    p.Nome.ToLower().Contains(termo) ||
                    p.Email.ToLower().Contains(termo) ||
                    p.Telefone.ToLower().Contains(termo));
            }

            ListaPessoas = await query.OrderByDescending(p => p.Id).ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ListaPessoas = await _context.Pessoas.OrderByDescending(p => p.Id).ToListAsync();
                return Page();
            }

            _context.Pessoas.Add(NovaPessoa);
            await _context.SaveChangesAsync();

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var pessoa = await _context.Pessoas.FindAsync(id);
            if (pessoa != null)
            {
                _context.Pessoas.Remove(pessoa);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { TermoBusca });
        }
    }
}
