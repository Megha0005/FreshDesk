// FILE: Controllers/ArticlesController.cs
// WHAT: Help articles: search and read (everyone logged in), write (staff).
// WHY:  A READ-HEAVY service: most calls are searches. The Angular app calls it while a
//       customer types a ticket subject ("Suggested articles"), so many problems never become tickets.
//
//   GET    /api/articles?search=password&category=Account  -> search / filter
//   GET    /api/articles/categories                        -> the list of categories
//   GET    /api/articles/3                                 -> read one (adds 1 to Views)
//   POST   /api/articles                                   -> Agent, Admin
//   PUT    /api/articles/3                                 -> Agent, Admin
//   DELETE /api/articles/3                                 -> Admin only

using Knowledge.Api.Data;
using Knowledge.Api.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Knowledge.Api.Controllers;

[ApiController]
[Route("api/articles")]
[Authorize]   // no valid token → 401
public class ArticlesController(KnowledgeDb db) : ControllerBase
{
    // GET /api/articles?search=...&category=...
    [HttpGet]
    public async Task<List<Article>> GetAll(string? search, string? category)
    {
        var query = db.Articles.AsQueryable();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(a => a.Category == category);

        // No search words: everything, most read first.
        if (string.IsNullOrWhiteSpace(search))
            return await query.OrderByDescending(a => a.Views).ThenBy(a => a.Title).ToListAsync();

        // Search words: "I forgot my password" -> forgot, password (words under 3 letters are ignored).
        // The table is small, so we score the articles in memory:
        //   1 point for every search word found in the title, summary or body. Best score first.
        var words = search.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                          .Where(w => w.Length >= 3).ToList();
        if (words.Count == 0) words = [search.Trim()];

        var articles = await query.ToListAsync();

        return articles
            .Select(a => (article: a, score: words.Count(w =>
                a.Title.Contains(w, StringComparison.OrdinalIgnoreCase) ||
                a.Summary.Contains(w, StringComparison.OrdinalIgnoreCase) ||
                a.Body.Contains(w, StringComparison.OrdinalIgnoreCase))))
            .Where(x => x.score > 0)
            .OrderByDescending(x => x.score).ThenByDescending(x => x.article.Views)
            .Select(x => x.article).ToList();
    }

    // GET /api/articles/categories
    [HttpGet("categories")]
    public async Task<List<string>> GetCategories()
        => await db.Articles.Select(a => a.Category).Distinct().OrderBy(c => c).ToListAsync();

    // GET /api/articles/3
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Article>> GetOne(int id)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is null) return NotFound();

        article.Views++;                       // somebody read it
        await db.SaveChangesAsync();

        return article;
    }

    // POST /api/articles
    [HttpPost]
    [Authorize(Roles = "Agent,Admin")]
    public async Task<ActionResult<Article>> Create(Article input)
    {
        if (string.IsNullOrWhiteSpace(input.Title) || string.IsNullOrWhiteSpace(input.Body))
            return BadRequest("Title and body are required.");

        input.Id = 0;
        input.Views = 0;
        input.CreatedBy = User.Identity?.Name ?? "";       // from the token
        input.CreatedAt = input.UpdatedAt = DateTime.UtcNow;

        db.Articles.Add(input);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetOne), new { id = input.Id }, input);
    }

    // PUT /api/articles/3
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Agent,Admin")]
    public async Task<IActionResult> Update(int id, Article input)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is null) return NotFound();

        article.Title = input.Title;
        article.Category = input.Category;
        article.Summary = input.Summary;
        article.Body = input.Body;
        article.UpdatedAt = DateTime.UtcNow;

        await db.SaveChangesAsync();
        return NoContent();
    }

    // DELETE /api/articles/3
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var article = await db.Articles.FindAsync(id);
        if (article is null) return NotFound();

        db.Articles.Remove(article);
        await db.SaveChangesAsync();
        return NoContent();
    }
}