using Core.Storage;

namespace Core.Controller;

public class AppController
{
    private readonly DataContext _ctx;
    public AppController(DataContext ctx) => _ctx = ctx;

    public void Save() => _ctx.Save();
}
