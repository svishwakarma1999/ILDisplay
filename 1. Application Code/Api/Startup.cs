using System;
using System.Threading.Tasks;
using Microsoft.Owin;
using Owin;
using System.Net.Http.Formatting;
using System.Web.Http;
using System.Configuration;
using Microsoft.Owin.Security.Jwt;
using Newtonsoft.Json.Serialization;
using Microsoft.Owin.Security;
using Microsoft.Owin.Security.OAuth;
using DisplayTrackingSystem.Providers;
using System.Linq;

[assembly: OwinStartup(typeof(DisplayTrackingSystem.Startup))]

namespace DisplayTrackingSystem
{
  public class Startup
  {
    public static OAuthBearerAuthenticationOptions OAuthBearerOptions { get; private set; }
    public void Configuration(IAppBuilder app)
    {
      HttpConfiguration httpConfig = new HttpConfiguration();
      app.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);
      ConfigureOAuthTokenGeneration(app);
      ConfigureOAuthTokenConsumption(app);
      ConfigureWebApi(httpConfig);
      WebApiConfig.Register(httpConfig);
      app.UseCors(Microsoft.Owin.Cors.CorsOptions.AllowAll);
      // For more information on how to configure your application, visit https://go.microsoft.com/fwlink/?LinkID=316888
    }
    private void ConfigureOAuthTokenGeneration(IAppBuilder app)
    {
      // Configure the db context and user manager to use a single instance per request
      app.UseExternalSignInCookie(Microsoft.AspNet.Identity.DefaultAuthenticationTypes.ExternalCookie);
      OAuthBearerOptions = new OAuthBearerAuthenticationOptions();
      OAuthAuthorizationServerOptions OAuthServerOptions = new OAuthAuthorizationServerOptions()
      {
        //For Dev enviroment only (on production should be AllowInsecureHttp = false)
        AllowInsecureHttp = true,
        TokenEndpointPath = new PathString("/oauth/token"),
        AccessTokenExpireTimeSpan = TimeSpan.FromDays(365),
        Provider = new OAuthProvider(),
        AccessTokenFormat = new CustomJwtFormat("PASystem")
      };

      // OAuth 2.0 Bearer Access Token Generation
      app.UseOAuthAuthorizationServer(OAuthServerOptions);
      app.UseOAuthBearerAuthentication(OAuthBearerOptions);

      //Configure Google External Login

      ////Configure Facebook External Login
      //facebookAuthOptions = new FacebookAuthenticationOptions()
      //{
      //    AppId = "xxxxxx",
      //    AppSecret = "xxxxxx",
      //    Provider = new FacebookAuthProvider()
      //};
      //app.UseFacebookAuthentication(facebookAuthOptions);
    }



    private void ConfigureWebApi(HttpConfiguration config)
    {
      config.MapHttpAttributeRoutes();
      config.EnableCors();

      var jsonFormatter = config.Formatters.OfType<JsonMediaTypeFormatter>().First();
      jsonFormatter.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
    }

    private void ConfigureOAuthTokenConsumption(IAppBuilder app)
    {
      var issuer = "PASystem";
      string audienceId = ConfigurationManager.AppSettings["as:AudienceId"];
      byte[] audienceSecret = Microsoft.Owin.Security.DataHandler.Encoder.TextEncodings.Base64Url.Decode(ConfigurationManager.AppSettings["as:AudienceSecret"]);

      // Api controllers with an [Authorize] attribute will be validated with JWT
      app.UseJwtBearerAuthentication(
          new JwtBearerAuthenticationOptions
          {
            AuthenticationMode = AuthenticationMode.Active,
            AllowedAudiences = new[] { audienceId },
            IssuerSecurityTokenProviders = new IIssuerSecurityTokenProvider[]
            {
                new SymmetricKeyIssuerSecurityTokenProvider(issuer, audienceSecret)
            }
          });
    }

  }
}
