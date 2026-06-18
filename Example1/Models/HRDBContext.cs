using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace Example1.Models
{
	public class HRDBContext : DbContext
	{
		public HRDBContext() : base("HRDB")
		{

		}
		public DbSet<Subscriber> Subscriber { get; set; } 
		public DbSet<Package> Package { get; set; }

	}
}