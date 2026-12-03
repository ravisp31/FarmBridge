using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace FarmBridge.Models
{
    public class FarmBridgeContext : DbContext
    {
        static FarmBridgeContext()
        {
            Database.SetInitializer(new DropCreateDatabaseIfModelChanges<FarmBridgeContext>());
        }

        public FarmBridgeContext() : base("name=FarmBridgeContext") { }

        public DbSet<Crop> Crops { get; set; }
        public DbSet<BulkOrder> BulkOrders { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
    }
}