using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.AspNetCore.Identity;
namespace SecretHitlerGeekTime
{
    internal class CreateAdmin: IHostedService
    {
        private readonly IConfiguration _configuration;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IHostApplicationLifetime _appLifetime;
        public CreateAdmin(IHostApplicationLifetime appLifetime, IServiceScopeFactory scopeFactory, IConfiguration configuration)
        {
            _configuration = configuration;
            _appLifetime = appLifetime;
            _scopeFactory = scopeFactory;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _appLifetime.ApplicationStarted.Register(OnStarted);


            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        async private void OnStarted()
        {

            using (var scope =_scopeFactory.CreateScope())
            {
                var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
                var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();


                if (await roleManager.FindByNameAsync("Admin")==null) {


                    await roleManager.CreateAsync(new IdentityRole("Admin"));

                }



                if(await userManager.FindByNameAsync(_configuration["AdminUser:Login"]) != null)
                {
                    await userManager.DeleteAsync(await userManager.FindByNameAsync(_configuration["AdminUser:Login"]));
                }


                var role = await roleManager.FindByNameAsync("Admin");
                var new_user = new IdentityUser(_configuration["AdminUser:Login"]);

                await userManager.CreateAsync(new_user, _configuration["AdminUser:Password"]);
                await userManager.AddToRoleAsync(new_user,role.Name);
            
            }


            }




    }
}
