using Microsoft.EntityFrameworkCore;

namespace mosaic_simulation3.Contexts
{
    public class AppDbContext :DbContext
    {

        public AppDbContext(DbContextOptions options):base(options)    
        {
            
        }
    }
}
