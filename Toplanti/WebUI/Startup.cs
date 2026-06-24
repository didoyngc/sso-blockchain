using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Business.Helpers;
using Core.DependencyResolvers;
using Core.Extensions;
using Core.Utilities.ContractResolvers.Json;
using Core.Utilities.IoC;
using IdentityServer4;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Newtonsoft.Json;
using WebUI.Helpers;
using UseExtensions = Microsoft.AspNetCore.Builder.UseExtensions;

namespace WebUI
{
    public class Startup
    {
        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            Env = env;
        }

        public IConfiguration Configuration { get; }
        public IWebHostEnvironment Env { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddControllersWithViews();
            services.AddSingleton<SessionAccessor>();
            services.AddDependencyResolvers(new ICoreModule[]
            {
                new CoreModule(),
            });
            services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromHours(1);
            });
            if (Env.IsDevelopment())
            {
                services.AddControllersWithViews();
            }


            services.AddAuthentication
    (options =>
    {
        options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = "oidc";
    })
              .AddCookie(options =>
              {
                  options.Cookie.HttpOnly = true;
                  options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
                  options.LoginPath = "/Auth/Login";
                  options.AccessDeniedPath = "/Auth/AccessDenied";
                  options.SlidingExpiration = true;
              })
              .AddOpenIdConnect("oidc", options => {
                  options.Authority = Configuration["ServiceUrls:IdentityServer"];
                  options.RequireHttpsMetadata = false;
                  options.GetClaimsFromUserInfoEndpoint = true;
                  options.ClientId = "toplantimvc.client";
                  options.ClientSecret = "49C1A7E1-0C79-4A89-A3D6-A37998FB86B0";
                  options.ResponseType = "code";
                  options.TokenValidationParameters.NameClaimType = "name";
                  options.TokenValidationParameters.RoleClaimType = "role";
                  options.Scope.Add(IdentityServerConstants.StandardScopes.Email);
                  options.Scope.Add("toplantimvc.update");
                  options.Scope.Add("toplantimvc.delete");
                  options.Scope.Add("toplantimvc.write");
                  options.Scope.Add("toplantimvc.read");

                  options.SaveTokens = true;
                  options.ClaimActions.MapJsonKey("role", "role");
                  //options.Events = new OpenIdConnectEvents
                  //{
                  //    OnRemoteFailure = context =>
                  //    {
                  //        context.Response.Redirect("/");
                  //        context.HandleResponse();
                  //        return Task.FromResult(0);
                  //    }
                  //};
              });
        }

        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }
            app.ConfigureCustomExceptionMiddleware();
            app.UseHttpsRedirection();
            app.UseStaticFiles();
            JsonConvert.DefaultSettings = () => new JsonSerializerSettings { ContractResolver = new SerializeAllContractResolver() };
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseSession();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=Account}/{action=SelectAccount}/{id?}");
            });
            AppDomain.CurrentDomain.SetData("ContentRootPath", env.ContentRootPath);
            AppDomain.CurrentDomain.SetData("WebRootPath", env.WebRootPath);
        }
    }
}
