using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SecretHitlerGeekTime.Models;
using SecretHitlerGeekTime.Models.JoinTables;
using System;
using System.Collections.Generic;
using System.Text;
using static SecretHitlerGeekTime.SecretHitlerContext;
namespace SecretHitlerGeekTime
{
    public partial class UserContext
        : IdentityDbContext
    {


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            base.OnModelCreating(modelBuilder);


        }
        public UserContext(DbContextOptions<UserContext> options)
        : base(options)
        {
        }


    }
}
