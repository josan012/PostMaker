using System.Data.SqlClient;
using DAL.Abstract;
using Dapper;
using Domain;

namespace DAL.Concrete;

public class PostRepository : IPostRepository
{
    public IList<Post> GetPosts()
    {
        List<Post> posts;
        string sql = "SELECT * FROM Post WHERE Created >= DATEADD(day, -1, GETDATE()) ORDER BY Created DESC";
        using (var connection = new SqlConnection(DatabaseOptions.DatabaseConnectionString))
        {
            posts = connection.Query<Post>(sql).ToList();
        }
        
        return posts;
    }

    public void CreatePost(Post post)
    {
        string sql = "INSERT INTO POST (Author, Content) VALUES (@Author, @Content)";
        using (var connection = new SqlConnection(DatabaseOptions.DatabaseConnectionString))
        {
            connection.Execute(sql, new { Author = post.Author, Content = post.Content });
        }
    }
}