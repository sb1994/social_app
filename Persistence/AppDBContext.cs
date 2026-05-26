using System;
using Microsoft.EntityFrameworkCore;
using Domain;
namespace Persistence;

public class AppDBContext(DbContextOptions options) : DbContext(options)
{
    public required DbSet<Activity> Activities { get; set; }

}
