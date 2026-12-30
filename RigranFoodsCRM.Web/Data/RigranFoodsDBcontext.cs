using Microsoft.EntityFrameworkCore;
namespace RigranFoodsCRM.Web.Data
{
    public class RigranFoodsDBcontext : DbContext
    {
        public RigranFoodsDBcontext(DbContextOptions<RigranFoodsDBcontext> options) : base(options)
        {
        }
    }
}
