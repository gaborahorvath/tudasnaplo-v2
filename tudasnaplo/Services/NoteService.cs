using Microsoft.EntityFrameworkCore;
using tudasnaplo.Data;
using tudasnaplo.Models;

namespace tudasnaplo.Services;

public class NoteService
{
    private readonly AppDbContext _context;

    public NoteService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<StudentNote>> GetNotesAsync()
    {
        return await _context.Notes
                             .OrderByDescending(n => n.CreatedAt)
                             .ToListAsync();
    }

    public async Task AddNoteAsync(string content)
    {
        var newNote = new StudentNote
        {
            Content = content,
            CreatedAt = DateTime.Now
        };

        _context.Notes.Add(newNote);
        await _context.SaveChangesAsync(); 
    }
}