using ApiPc.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiPc.Data;

public class ComponentsContext(DbContextOptions<ComponentsContext> options) : DbContext(options)
{
    public DbSet<Component> Components { get; set; }
}