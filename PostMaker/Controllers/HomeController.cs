using System.Diagnostics;
using BLL.Abstract;
using DataContract;
using Microsoft.AspNetCore.Mvc;
using PostMaker.Models;

namespace PostMaker.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly IPostService _postService;

    public HomeController(IPostService postService)
    {
        _postService = postService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var dtos = _postService.GetPosts();
        var posts = dtos.Select(x => new PostViewModel()
        {
            Author = x.Author,
            Content = x.Content,
            Created = x.Created.ToString("dd/MM/yyyy HH:mm")
        }).ToList();
        
        return View(posts);
    }

    [HttpPost]
    public IActionResult CreatePost(CreatePostViewModel model)
    {
        if (ModelState.IsValid)
        {
            var dto = new PostDto()
            {
                Author = model.Author,
                Content = model.Content
            };
            
            _postService.CreatePost(dto);
            return RedirectToAction("Index");
        }
        
        return View();
    }

    public IActionResult CreatePost()
    {
        return View();
    }
    
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}