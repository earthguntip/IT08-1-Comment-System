using CommentApi.Data;
using CommentApi.Models;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/comments")]
public class CommentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public CommentsController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet("{pageCode}")]
    public IActionResult Get(string pageCode)
    {
        var comments = _db.Comments
            .Where(x => x.PageCode == pageCode)
            .OrderBy(x => x.CreatedAt)
            .ToList();

        return Ok(comments);
    }

    [HttpPost]
    public IActionResult Post(Comment comment)
    {
        _db.Comments.Add(comment);
        _db.SaveChanges();
        return Ok(comment);
    }
}
